using System.Security.Cryptography;

namespace PKGEditorRemastered.Helpers.Cryptography;

/// <summary>
/// Encrypts and decrypts sectors using an AES-XTS block transform.
/// </summary>
/// <remarks>
/// Sector buffers are modified in place and must contain a whole number of 16-byte blocks.
/// Instances share mutable buffers and must not be used concurrently.
/// </remarks>
public class XTSBlockTransform
{

    #region Fields

    /// <summary>
    /// AES Cipher For Sector Data
    /// </summary>
    private readonly Aes _cipher;

    /// <summary>
    /// AES Cipher For The Sector Tweak
    /// </summary>
    private readonly Aes _tweakCipher;

    /// <summary>
    /// Buffer For The Sector Number
    /// </summary>
    private readonly byte[] _tweak = new byte[16];

    /// <summary>
    /// Buffer For Data XORed With The Encrypted Tweak
    /// </summary>
    private readonly byte[] _xor = new byte[16];

    /// <summary>
    /// Current Encrypted Tweak
    /// </summary>
    private readonly byte[] _encryptedTweak = new byte[16];

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates an AES-XTS-128 transform.
    /// </summary>
    /// <param name="dataKey">AES Data Key</param>
    /// <param name="tweakKey">AES Tweak Key</param>
    public XTSBlockTransform(
        byte[] dataKey,
        byte[] tweakKey
    )
    {
        _cipher = Aes.Create();

        _cipher.Mode = CipherMode.ECB;
        _cipher.KeySize = 128;
        _cipher.Key = dataKey;
        _cipher.Padding = PaddingMode.None;
        _cipher.BlockSize = 128;

        _tweakCipher = Aes.Create();

        _tweakCipher.Mode = CipherMode.ECB;
        _tweakCipher.KeySize = 128;
        _tweakCipher.Key = tweakKey;
        _tweakCipher.Padding = PaddingMode.None;
        _tweakCipher.BlockSize = 128;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Encrypts the sector buffer in place.
    /// </summary>
    /// <param name="sector">Sector Plaintext Buffer</param>
    /// <param name="sectorNum">Sector Index</param>
    public void EncryptSector(byte[] sector, ulong sectorNum)
    {
        CryptSector(sector, sectorNum, true);
    }

    /// <summary>
    /// Decrypts the sector buffer in place.
    /// </summary>
    /// <param name="sector">Sector Ciphertext Buffer</param>
    /// <param name="sectorNum">Sector Index</param>
    public void DecryptSector(byte[] sector, ulong sectorNum)
    {
        CryptSector(sector, sectorNum, false);
    }

    /// <summary>
    /// Encrypts or decrypts the sector buffer in place using XEX.
    /// </summary>
    /// <param name="sector">Sector Plaintext or Ciphertext Buffer</param>
    /// <param name="sectorNum">Sector Index</param>
    /// <param name="encrypt">Encrypt or Decrypt Flag</param>
    public void CryptSector(
        byte[] sector,
        ulong sectorNum,
        bool encrypt = false
    )
    {
        // Prepare the tweak buffer with the sector number in little-endian format.
        Buffer.BlockCopy(BitConverter.GetBytes(sectorNum), 0, _tweak, 0, 8);

        // Clear the upper half of the tweak buffer.
        for (int x = 8; x < 16; x++)
        {
            _tweak[x] = 0;
        }

        // Encrypt the tweak using the tweak cipher.
        using ICryptoTransform tweakEncryptor = _tweakCipher.CreateEncryptor();

        // Create the appropriate encryptor or decryptor for the sector data.
        using ICryptoTransform cryptor = encrypt
            ? _cipher.CreateEncryptor()
            : _cipher.CreateDecryptor();

        // Encrypt the tweak to produce the initial encrypted tweak.
        tweakEncryptor.TransformBlock(_tweak, 0, 16, _encryptedTweak, 0);

        // Process each 16-byte block of the sector.
        for (int destOffset = 0; destOffset < sector.Length; destOffset += 16)
        {
            // XOR the sector block with the encrypted tweak. This is the XEX step.
            for (int x = 0; x < 16; x++)
            {
                _xor[x] = (byte)(sector[x + destOffset] ^ _encryptedTweak[x]);
            }

            // Encrypt or decrypt the XORed block.
            cryptor.TransformBlock(_xor, 0, 16, _xor, 0);

            // XOR the result with the encrypted tweak again and write it back to the sector.
            for (int x = 0; x < 16; x++)
            {
                sector[x + destOffset] = (byte)(_xor[x] ^ _encryptedTweak[x]);
            }

            int feedback = 0;

            // For each block, update the encrypted tweak for the next block using GF(2^128) multiplication by x.
            for (int k = 0; k < 16; k++)
            {
                byte tmp = _encryptedTweak[k];

                _encryptedTweak[k] = (byte)(2 * _encryptedTweak[k] | feedback);

                feedback = (tmp & 0x80) >> 7;
            }

            // If there was a carry out of the most significant bit, XOR with the reduction polynomial (0x87)
            // to reduce modulo x^128 + x^7 + x^2 + x + 1.
            if (feedback != 0)
            {
                _encryptedTweak[0] ^= 0x87;
            }
        }
    }

    #endregion Public Methods

}
