using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Models;
using System.Security.Cryptography;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Provides XTS decryption on an IMemoryReader
/// </summary>
/// <remarks>
/// Creates an AES-XTS-128 stream.
/// Reads will decrypt data.
/// </remarks>
public partial class XTSDecryptReader(
    IMemoryReader r,
    byte[] dataKey,
    byte[] tweakKey,
    uint startSector = 16,
    uint sectorSize = Constants.HEX_1000
) : IMemoryReader
{

    #region Fields

    /// <summary>
    /// Data Key
    /// </summary>
    private readonly byte[] _dataKey = dataKey;

    /// <summary>
    /// Tweak Key
    /// </summary>
    private readonly byte[] _tweakKey = tweakKey;

    /// <summary>
    /// Size of each XEX sector
    /// </summary>
    private readonly uint _sectorSize = sectorSize;

    /// <summary>
    /// Sector at and after which the encryption is active
    /// </summary>
    private readonly uint _cryptStartSector = startSector;

    /// <summary>
    /// Reader
    /// </summary>
    private readonly IMemoryReader _reader = r;

    /// <summary>
    /// Zeroes
    /// </summary>
    private static readonly byte[] s_zeroes = new byte[16];

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Decrypt Sector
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
        byte[] tweak = context.tweak,
            encryptedTweak = context.encryptedTweak,
            xor = context.xor;

        // Reset tweak to sector number
        Buffer.BlockCopy(BitConverter.GetBytes(sectorNum), 0, tweak, 0, 8);
        Buffer.BlockCopy(s_zeroes, 0, tweak, 8, 8);

        using ICryptoTransform tweakEncryptor = context.tweakCipher.CreateEncryptor();
        using ICryptoTransform decryptor = context.cipher.CreateDecryptor();

        _ = tweakEncryptor.TransformBlock(tweak, 0, 16, encryptedTweak, 0);

        for (int plaintextOffset = 0; plaintextOffset < sector.Length; plaintextOffset += 16)
        {
            fixed (byte* xor_ = xor)
            fixed (byte* encryptedTweak_ = encryptedTweak)
            fixed (byte* sector_ = &sector[plaintextOffset])
            {
                *(ulong*)xor_ = *(ulong*)sector_ ^ *(ulong*)encryptedTweak_;

                *((ulong*)xor_ + 1) = *((ulong*)sector_ + 1) ^ *((ulong*)encryptedTweak_ + 1);
            }

            _ = decryptor.TransformBlock(xor, 0, 16, xor, 0);

            fixed (byte* xor_ = xor)
            fixed (byte* encryptedTweak_ = encryptedTweak)
            fixed (byte* sector_ = &sector[plaintextOffset])
            {
                *(ulong*)sector_ = *(ulong*)xor_ ^ *(ulong*)encryptedTweak_;

                *((ulong*)sector_ + 1) = *((ulong*)xor_ + 1) ^ *((ulong*)encryptedTweak_ + 1);
            }

            // GF-Multiply Tweak
            int feedback = 0;

            for (int k = 0; k < 16; k++)
            {
                byte tmp = encryptedTweak[k];

                encryptedTweak[k] = (byte)(2 * encryptedTweak[k] | feedback);

                feedback = (tmp & 0x80) >> 7;
            }

            if (feedback != 0)
            {
                encryptedTweak[0] ^= 0x87;
            }
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Precondition: activeSector is set
    /// Postconditions:
    /// - sectorOffset is reset to 0
    /// - sectorBuf[] is filled with decrypted sector
    /// - position is updated
    /// </summary>
    private void ReadSectorBuffer(
        XTSDecryptReaderContextModel ctx,
        int currentSector,
        byte[] sectorBuf
    )
    {
        _reader.Read(currentSector * _sectorSize, sectorBuf, 0, (int)_sectorSize);

        if (currentSector >= _cryptStartSector)
        {
            DecryptSector(ctx, sectorBuf, (ulong)currentSector);
        }
    }

    /// <summary>
    /// Make Ctx
    /// </summary>
    /// <returns>XTS Decrypt Reader Context Model Result</returns>
    private XTSDecryptReaderContextModel MakeCtx()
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
            cipher = cipher,
            tweakCipher = tweakCipher,
            xor = new byte[16],
            encryptedTweak = new byte[16],
            tweak = new byte[16]
        };
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="position">Position</param>
    /// <param name="buffer">Buffer</param>
    /// <param name="offset">Offset</param>
    /// <param name="count">Count</param>
    public void Read(
        long position,
        byte[] buffer,
        int offset,
        int count
    )
    {
        XTSDecryptReaderContextModel ctx = MakeCtx();
        byte[] sectorBuf = new byte[_sectorSize];
        int currentSector = (int)(position / _sectorSize);
        int offsetIntoSector = (int)(position - (_sectorSize * currentSector));

        ReadSectorBuffer(ctx, currentSector, sectorBuf);

        int totalRead = 0;

        while (count > 0)
        {
            if (offsetIntoSector >= _sectorSize)
            {
                currentSector++;

                ReadSectorBuffer(ctx, currentSector, sectorBuf);

                offsetIntoSector = 0;
            }

            int bufferedRead = Math.Min((int)_sectorSize - offsetIntoSector, count);

            Buffer.BlockCopy(sectorBuf, offsetIntoSector, buffer, offset, bufferedRead);

            count -= bufferedRead;

            offset += bufferedRead;

            totalRead += bufferedRead;

            offsetIntoSector += bufferedRead;

            position += bufferedRead;
        }
    }

    #endregion Public Methods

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
