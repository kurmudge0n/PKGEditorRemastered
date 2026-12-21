using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Models;
using System;
using System.Security.Cryptography;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Decrypts Sectors From an Underlying Memory Reader Using AES-XTS
/// </summary>
/// <param name="reader">Underlying Memory Reader</param>
/// <param name="dataKey">16-Byte AES Data Key</param>
/// <param name="tweakKey">16-Byte AES Tweak Key</param>
/// <param name="startSector">First Sector to Decrypt</param>
/// <param name="sectorSize">Sector Size in Bytes</param>
public partial class XTSDecryptReader(
    IMemoryReader reader,
    byte[] dataKey,
    byte[] tweakKey,
    uint startSector = 16,
    uint sectorSize = Constants.HEX_1000
) : IMemoryReader
{

    #region Fields

    /// <summary>
    /// The Data Key Used for XTS Decryption
    /// </summary>
    private readonly byte[] _dataKey = dataKey;

    /// <summary>
    /// The Tweak Key Used for Cryptographic Operations
    /// </summary>
    private readonly byte[] _tweakKey = tweakKey;

    /// <summary>
    /// The Size, in Bytes, of a Sector
    /// </summary>
    private readonly uint _sectorSize = sectorSize;

    /// <summary>
    /// The Starting Sector Used for XTS Decryption
    /// </summary>
    private readonly uint _cryptStartSector = startSector;

    /// <summary>
    /// The Memory Reader Used for Data Operations
    /// </summary>
    private readonly IMemoryReader _reader = reader;

    /// <summary>
    /// A 16-Byte Array Containing Zeros
    /// </summary>
    private static readonly byte[] s_zeroes = new byte[16];

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Decrypts a Sector of Data Using AES-XTS
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="sector">Sector</param>
    /// <param name="sectorNum">Sector Num</param>
    public static unsafe void DecryptSector(
        XTSDecryptReaderContextModel context,
        byte[] sector,
        ulong sectorNum
    )
    {
        byte[] tweak = context.Tweak;
        byte[] encryptedTweak = context.EncryptedTweak;
        byte[] xor = context.XOR;

        // Reset tweak to sector number
        Buffer.BlockCopy(BitConverter.GetBytes(sectorNum), 0, tweak, 0, 8);
        Buffer.BlockCopy(s_zeroes, 0, tweak, 8, 8);

        using ICryptoTransform tweakEncryptor = context.TweakCipher.CreateEncryptor();
        using ICryptoTransform decryptor = context.Cipher.CreateDecryptor();

        // Transform the tweak using the tweak key
        _ = tweakEncryptor.TransformBlock(tweak, 0, 16, encryptedTweak, 0);

        // For each 16-byte block in the sector, XOR with the encrypted tweak, decrypt, and then XOR again with
        // the encrypted tweak to produce the final decrypted block.
        for (int plaintextOffset = 0; plaintextOffset < sector.Length; plaintextOffset += 16)
        {
            // XOR the plaintext block with the encrypted tweak to produce the input for decryption.
            fixed (byte* xor_ = xor)
            fixed (byte* encryptedTweak_ = encryptedTweak)
            fixed (byte* sector_ = &sector[plaintextOffset])
            {
                *(ulong*)xor_ = *(ulong*)sector_ ^ *(ulong*)encryptedTweak_;

                *((ulong*)xor_ + 1) = *((ulong*)sector_ + 1) ^ *((ulong*)encryptedTweak_ + 1);
            }

            // Decrypt the XORed block using the data key.
            _ = decryptor.TransformBlock(xor, 0, 16, xor, 0);

            // XOR the decrypted block with the encrypted tweak to produce the final decrypted plaintext block.
            fixed (byte* xor_ = xor)
            fixed (byte* encryptedTweak_ = encryptedTweak)
            fixed (byte* sector_ = &sector[plaintextOffset])
            {
                *(ulong*)sector_ = *(ulong*)xor_ ^ *(ulong*)encryptedTweak_;

                *((ulong*)sector_ + 1) = *((ulong*)xor_ + 1) ^ *((ulong*)encryptedTweak_ + 1);
            }

            // Used to determine if the most significant bit of the encrypted tweak was set before
            // the multiplication by x.
            int feedback = 0;

            // Perform GF(2^128) multiplication by x on the encrypted tweak.
            for (int k = 0; k < 16; k++)
            {
                byte tmp = encryptedTweak[k];

                // Shift left by 1 and add the feedback bit from the previous byte.
                encryptedTweak[k] = (byte)(2 * encryptedTweak[k] | feedback);

                // Update feedback to be the most significant bit of the current byte before shifting.
                feedback = (tmp & 0x80) >> 7;
            }

            // If the most significant bit of the encrypted tweak was set before the multiplication, XOR with 0x87.
            if (feedback != 0)
            {
                encryptedTweak[0] ^= 0x87;
            }
        }
    }

    /// <summary>
    /// Reads Decrypted Data From the Underlying Memory Reader Into the Provided Buffer
    /// </summary>
    /// <param name="sourceOffset">Source Starting Offset</param>
    /// <param name="targetBuffer">Target Buffer</param>
    /// <param name="targetOffset">Target Starting Offset</param>
    /// <param name="byteCount">Byte Count</param>
    public void Read(
        long sourceOffset,
        byte[] targetBuffer,
        int targetOffset,
        int byteCount
    )
    {
        XTSDecryptReaderContextModel ctx = MakeDecryptReaderContext();

        byte[] sectorBuf = new byte[_sectorSize];
        int currentSector = (int)(sourceOffset / _sectorSize);
        int offsetIntoSector = (int)(sourceOffset - (_sectorSize * currentSector));

        ReadSectorBuffer(ctx, currentSector, sectorBuf);

        int totalRead = 0;

        // While there are still bytes to read, continue reading from the current sector and moving to the next
        // as needed.
        while (byteCount > 0)
        {
            if (offsetIntoSector >= _sectorSize)
            {
                currentSector++;

                ReadSectorBuffer(ctx, currentSector, sectorBuf);

                offsetIntoSector = 0;
            }

            // Determine how many bytes can be read from the current sector without exceeding its size.
            int bufferedRead = Math.Min((int)_sectorSize - offsetIntoSector, byteCount);

            // Copy the decrypted data from the sector buffer to the target buffer.
            Buffer.BlockCopy(sectorBuf, offsetIntoSector, targetBuffer, targetOffset, bufferedRead);

            byteCount -= bufferedRead;

            targetOffset += bufferedRead;

            totalRead += bufferedRead;

            offsetIntoSector += bufferedRead;

            sourceOffset += bufferedRead;
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads a Sector From the Underlying Memory Reader Into the Sector Buffer and Decrypts It If Necessary
    /// </summary>
    /// <remarks>
    ///     Notes:<list type="bullet">
    ///         <item><term>Pre condition</term> <description>Active sector is set</description></item>
    ///         <item>
    ///             <b>Post conditions:</b><list type="bullet">
    ///                 <item>Sector offset is reset to 0</item>
    ///                 <item>Sector buffer is filled with decrypted sector</item>
    ///                 <item>Position is updated</item>
    ///             </list>
    ///         </item>
    ///     </list>
    /// </remarks>
    private void ReadSectorBuffer(
        XTSDecryptReaderContextModel context,
        int currentSector,
        byte[] sectorBuffer
    )
    {
        // Read the sector data from the underlying reader into the sector buffer.
        _reader.Read(currentSector * _sectorSize, sectorBuffer, 0, (int)_sectorSize);

        // If the current sector is greater than or equal to the starting sector for decryption, decrypt the sector.
        if (currentSector >= _cryptStartSector)
        {
            DecryptSector(context, sectorBuffer, (ulong)currentSector);
        }
    }

    /// <summary>
    /// Creates and Initializes a New <see cref="XTSDecryptReaderContextModel"/> with the Necessary
    /// Cryptographic Components
    /// </summary>
    /// <returns>A XTS Decrypt Reader Context</returns>
    private XTSDecryptReaderContextModel MakeDecryptReaderContext()
    {
        Aes cipher = Aes.Create();

        cipher.Mode = CipherMode.ECB;
        cipher.KeySize = 128;
        cipher.Key = _dataKey;
        cipher.Padding = PaddingMode.None;
        cipher.BlockSize = 128;

        Aes tweakCipher = Aes.Create();

        tweakCipher.Mode = CipherMode.ECB;
        tweakCipher.KeySize = 128;
        tweakCipher.Key = _tweakKey;
        tweakCipher.Padding = PaddingMode.None;
        tweakCipher.BlockSize = 128;

        return new XTSDecryptReaderContextModel
        {
            Cipher = cipher,
            TweakCipher = tweakCipher,
            XOR = new byte[16],
            EncryptedTweak = new byte[16],
            Tweak = new byte[16]
        };
    }

    #endregion Private Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        // The underlying reader is not owned by this instance.
        GC.SuppressFinalize(this);
    }

    #endregion Disposable Support

}
