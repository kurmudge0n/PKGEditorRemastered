using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.Helpers.Randomness;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using HMACSHA256Algorithm = System.Security.Cryptography.HMACSHA256;
using SHA256Algorithm = System.Security.Cryptography.SHA256;

namespace PKGEditorRemastered.Helpers.Cryptography;

/// <summary>
/// A static class containing cryptographic helper functions for PFS and PKG operations.
/// </summary>
public static class Crypto
{

    #region PFS Key Operations

    /// <summary>
    /// Generates a cryptographic key for PFS operations.
    /// </summary>
    /// <param name="ekpfs">EKPFS Key</param>
    /// <param name="seed">Seed Value</param>
    /// <param name="index">Index Value</param>
    /// <returns>A byte array representing the generated cryptographic key.</returns>
    public static byte[] PFSGenCryptoKey(
        byte[] ekpfs,
        byte[] seed,
        uint index
    )
    {
        byte[] d = new byte[4 + seed.Length];

        Array.Copy(BitConverter.GetBytes(index), d, 4);
        Array.Copy(seed, 0, d, 4, seed.Length);

        using HMACSHA256Algorithm hmac = new(ekpfs);

        return hmac.ComputeHash(d);
    }

    /// <summary>
    /// Generates encryption data and tweak keys for PFS operations based on the provided EKPFS and seed.
    /// </summary>
    /// <param name="ekpfs">EKPFS Key</param>
    /// <param name="seed">Seed Value</param>
    /// <param name="newCrypt">Indicates whether to use a new cryptographic key</param>
    /// <returns>A tuple containing the tweak key and data key as byte arrays.</returns>
    public static Tuple<byte[], byte[]> PFSGenEncKey(
        byte[] ekpfs,
        byte[] seed,
        bool newCrypt = false
    )
    {
        byte[] encKey = PFSGenCryptoKey(
            newCrypt
                ? new HMACSHA256Algorithm(ekpfs).ComputeHash(seed)
                : ekpfs,
            seed,
            1
        );

        byte[] dataKey = new byte[16];
        byte[] tweakKey = new byte[16];

        Buffer.BlockCopy(encKey, 0, tweakKey, 0, 16);
        Buffer.BlockCopy(encKey, 16, dataKey, 0, 16);

        return Tuple.Create(tweakKey, dataKey);
    }

    /// <summary>
    /// Generates a signing key for PFS operations based on the provided EKPFS and seed.
    /// </summary>
    /// <param name="ekpfs">EKPFS Key</param>
    /// <param name="seed">Seed Value</param>
    /// <returns>A byte array representing the generated signing key.</returns>
    public static byte[] PFSGenSignKey(byte[] ekpfs, byte[] seed)
    {
        return PFSGenCryptoKey(ekpfs, seed, 2);
    }

    /// <summary>
    /// Decrypts a PKCS#1 v1.5 encrypted PFS key (EKPFS) using the provided RSA keyset.
    /// </summary>
    /// <param name="eEKPFS">Encrypted PFS Key</param>
    /// <param name="keyset">RSA Keyset</param>
    /// <returns>A byte array representing the decrypted PFS Key.</returns>
    public static byte[] DecryptEKPFS(byte[] eEKPFS, RSAParameters keyset)
    {
        using RSA rsa = RSA.Create();

        rsa.ImportParameters(keyset);

        return rsa.Decrypt(eEKPFS, RSAEncryptionPadding.Pkcs1);
    }

    #endregion PFS Key Operations

    #region RSA Operations

    /// <summary>
    /// A custom RSA 2048 encryption function that uses a Mersenne Twister PRNG to pad the input hash before
    /// performing modular exponentiation with the given modulus.
    /// </summary>
    /// <param name="modulus">RSA Modulus</param>
    /// <param name="hash">Hash To Encrypt</param>
    /// <returns>A byte array representing the encrypted hash.</returns>
    public static byte[] RSA2048EncryptKey(byte[] modulus, byte[] hash)
    {
        // 1. Seed MT PRNG with hash of key and input hash.
        byte[] buffer = new byte[256 + 32];

        Buffer.BlockCopy(modulus, 0, buffer, 0, 256);
        Buffer.BlockCopy(hash, 0, buffer, 256, 32);

        byte[] finalHash = SHA256Algorithm.HashData(SHA256Algorithm.HashData(buffer));
        uint[] finalHashInts = new uint[8];

        for (int i = 0; i < 32; i += 4)
        {
            finalHashInts[i / 4] = ((uint)finalHash[0 + i] << 24)
                | ((uint)finalHash[1 + i] << 16)
                | ((uint)finalHash[2 + i] << 8)
                | ((uint)finalHash[3 + i] << 0);
        }

        MersenneTwister randomGenerator = new(finalHashInts);

        // 2. Pad the RSA input (header hash) using the Mersenne Twister PRNG.
        MemoryStream shaSource = new(48);
        byte[] paddedInput = new byte[256];

        paddedInput[0] = 0;
        paddedInput[1] = 2;
        paddedInput[223] = 0;

        Buffer.BlockCopy(hash, 0, paddedInput, 224, 32);

        for (int k = 2; k < 223;)
        {
            shaSource.Position = 0;

            for (int i = 0; i < 12; i++)
            {
                shaSource.WriteUInt32BE(randomGenerator.Int32());
            }

            byte[] randomBytes = SHA256(shaSource);

            foreach (byte randomByte in randomBytes)
            {
                if (k >= 223)
                {
                    break;
                }

                if (randomByte != 0)
                {
                    paddedInput[k++] = randomByte;
                }
            }
        }

        // 3. Encrypt the padded input with RSA 2048 (modular exponentiation).
        return RSA2048Encrypt(paddedInput, modulus);
    }

    /// <summary>
    /// Signs a SHA256 hash using RSA 2048 with the provided keyset.
    /// </summary>
    /// <param name="sha256Hash">Hash</param>
    /// <param name="keyset">Keys to use</param>
    /// <returns>A byte array representing the RSA 2048 signature of the hash.</returns>
    public static byte[] RSA2048SignSHA256(byte[] sha256Hash, RSAParameters keyset)
    {
        RSACryptoServiceProvider rsa = new();

        rsa.ImportParameters(keyset);

        return rsa.SignHash(sha256Hash, CryptoConfig.MapNameToOID("SHA256"));
    }

    /// <summary>
    /// Verifies a SHA256 hash signature using RSA 2048 with the provided keyset.
    /// </summary>
    /// <param name="sha256Hash">SHA256 Hash</param>
    /// <param name="signature">Signature Byte Array</param>
    /// <param name="keyset">Keyset</param>
    /// <returns>A boolean value indicating whether the SHA256 hash signature is valid.</returns>
    public static bool RSA2048VerifySHA256(
        byte[] sha256Hash,
        byte[] signature,
        RSAParameters keyset
    )
    {
        RSACryptoServiceProvider rsa = new();

        rsa.ImportParameters(keyset);

        return rsa.VerifyHash(sha256Hash, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    /// <summary>
    /// Encrypts a byte array using RSA 2048 with the provided modulus byte array and exponent integer.
    /// </summary>
    /// <param name="value">Big-Endian Value</param>
    /// <param name="mod">Big-Endian RSA Modulus</param>
    /// <param name="exp">RSA Public Exponent</param>
    /// <returns>A byte array representing the Big-Endian encrypted value.</returns>
    public static byte[] RSA2048Encrypt(
        byte[] value,
        byte[] mod,
        int exp = 65537
    )
    {
        BigInteger message = new([.. value.Reverse()]);
        BigInteger modulus = new([.. mod.Reverse(), .. new byte[] { 0 }]);
        BigInteger exponent = new(exp);
        IEnumerable<byte> leResult = BigInteger.ModPow(message, exponent, modulus).ToByteArray().Take(256);

        return [..
            leResult
                .Concat(Enumerable.Range(0, 256 - leResult.Count()).Select(x => (byte)0))
                .Reverse()
        ];
    }

    /// <summary>
    /// Decrypts a byte array using RSA 2048 with the provided keyset.
    /// </summary>
    /// <param name="ciphertext">Ciphertext</param>
    /// <param name="keyset">Keyset</param>
    /// <returns>A byte array representing the decrypted value.</returns>
    public static byte[] RSA2048Decrypt(byte[] ciphertext, RSAParameters keyset)
    {
        RSACryptoServiceProvider rsa = new();

        rsa.ImportParameters(keyset);

        return rsa.Decrypt(ciphertext, false);
    }

    #endregion RSA Operations

    #region AES Operations

    /// <summary>
    /// Encrypts a byte array using AES in CBC mode with CFB128 feedback.
    /// </summary>
    /// <param name="out">Out</param>
    /// <param name="in">In</param>
    /// <param name="size">Size</param>
    /// <param name="key">Key</param>
    /// <param name="iv">Iv</param>
    /// <returns>An integer representing the result of the encryption operation.</returns>
    public static int AESCBCCFB128Encrypt(
        byte[] @out,
        byte[] @in,
        int size,
        byte[] key,
        byte[] iv
    )
    {
        using Aes cipher = Aes.Create();

        cipher.Mode = CipherMode.CBC;
        cipher.KeySize = 128;
        cipher.Key = key;
        cipher.IV = iv;
        cipher.Padding = PaddingMode.None;
        cipher.BlockSize = 128;

        byte[] temporaryOutput = new byte[size];

        using (MemoryStream inputStream = new(@in))
        using (MemoryStream outputStream = new(temporaryOutput))
        using (ICryptoTransform cryptoTransform = cipher.CreateEncryptor(key, iv))

        using (CryptoStream cryptoStream = new(outputStream, cryptoTransform, CryptoStreamMode.Write))
        {
            inputStream.CopyTo(cryptoStream);
        }

        Buffer.BlockCopy(temporaryOutput, 0, @out, 0, temporaryOutput.Length);

        return 0;
    }

    /// <summary>
    /// Decrypts a byte array using AES in CBC mode with CFB128 feedback.
    /// </summary>
    /// <param name="out">Out</param>
    /// <param name="in">In</param>
    /// <param name="size">Size</param>
    /// <param name="key">Key</param>
    /// <param name="iv">Iv</param>
    /// <returns>An integer representing the result of the decryption operation.</returns>
    public static int AESCBCCFB128Decrypt(
        byte[] @out,
        byte[] @in,
        int size,
        byte[] key,
        byte[] iv
    )
    {
        using Aes cipher = Aes.Create();

        cipher.Mode = CipherMode.CBC;
        cipher.KeySize = 128;
        cipher.Key = key;
        cipher.IV = iv;
        cipher.Padding = PaddingMode.None;
        cipher.BlockSize = 128;

        byte[] temporaryOutput = new byte[size];

        using (MemoryStream inputStream = new(@in))
        using (MemoryStream outputStream = new(temporaryOutput))
        using (ICryptoTransform cryptoTransform = cipher.CreateDecryptor(key, iv))

        using (CryptoStream cryptoStream = new(inputStream, cryptoTransform, CryptoStreamMode.Read))
        {
            cryptoStream.CopyTo(outputStream);
        }

        Buffer.BlockCopy(temporaryOutput, 0, @out, 0, temporaryOutput.Length);

        return 0;
    }

    #endregion AES Operations

    #region Hash Operations

    /// <summary>
    /// Computes the SHA256 hash of the given stream.
    /// </summary>
    /// <param name="data">Data</param>
    /// <returns>A byte array representing the SHA256 hash of the given stream.</returns>
    public static byte[] SHA256(Stream data)
    {
        data.Position = 0;

        return SHA256Algorithm.Create().ComputeHash(data);
    }

    /// <summary>
    /// Computes the SHA256 hash of a portion of the given stream, starting at the specified position and reading
    /// the specified length.
    /// </summary>
    /// <param name="data">Data</param>
    /// <param name="start">Start</param>
    /// <param name="length">Length</param>
    /// <returns>A byte array representing the SHA256 hash of the specified portion of the stream.</returns>
    public static byte[] SHA256(
        Stream data,
        long start,
        long length
    )
    {
        using SubStream s = new(data, start, length);

        return SHA256(s);
    }

    /// <summary>
    /// Computes the HMAC SHA256 of the given stream using the provided key.
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="data">Data</param>
    /// <returns>A byte array representing the HMAC SHA256 of the given stream.</returns>
    public static byte[] HMACSHA256(byte[] key, Stream data)
    {
        data.Position = 0;
        return new HMACSHA256Algorithm(key).ComputeHash(data);
    }

    /// <summary>
    /// Computes the HMAC SHA256 of a portion of the given stream using the provided key, starting at the
    /// specified position and reading the specified length.
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="data">Data</param>
    /// <param name="start">Start</param>
    /// <param name="length">Length</param>
    /// <returns>A byte array representing the HMAC SHA256 of the specified portion of the stream.</returns>
    public static byte[] HMACSHA256(
        byte[] key,
        Stream data,
        long start,
        long length
    )
    {
        using SubStream s = new(data, start, length);

        return HMACSHA256(key, s);
    }

    #endregion Hash Operations

    #region Key Derivation

    /// <summary>
    /// Computes the keys for a given content ID, passcode, and index.
    /// </summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item>The content ID must be 36 characters long, and the passcode must be 32 characters long.</item>
    ///         <item>
    ///             The method concatenates the SHA256 hashes of the index, content ID, and passcode to produce a
    ///             final SHA256 hash that serves as the derived key.
    ///         </item>
    ///         <item>
    ///             The key is the result of a SHA256 hash of the concatenation of:
    ///             <list type="bullet">
    ///                 <item>The SHA256 hash of the index (4 bytes big-endian)</item>
    ///                 <item>The SHA256 hash of the Content ID (36 bytes padded to 48 with nulls)</item>
    ///                 <item>The passcode</item>
    ///             </list>
    ///         </item>
    ///     </list>
    /// </remarks>
    /// <returns>A byte array representing the derived key.</returns>
    public static byte[] ComputeKeys(
        string contentID,
        string passcode,
        uint index
    )
    {
        if (contentID.Length != 36)
        {
            throw new Exception("Content ID must be 36 characters long");
        }

        if (passcode.Length != 32)
        {
            throw new Exception("Passcode must be 32 characters long");
        }

        byte[] data = new byte[96];

        Buffer.BlockCopy(SHA256Algorithm.HashData([.. BitConverter.GetBytes(index).Reverse()]), 0, data, 0, 32);
        Buffer.BlockCopy(SHA256Algorithm.HashData(Encoding.ASCII.GetBytes(contentID.PadRight(48, '\0'))), 0, data, 32, 32);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(passcode), 0, data, 64, 32);

        return SHA256Algorithm.HashData(data);
    }

    /// <summary>
    /// Creates a keystone for a given passcode.
    /// </summary>
    /// <param name="passcode">Passcode</param>
    /// <returns>A byte array representing the keystone.</returns>
    public static byte[] CreateKeystone(string passcode)
    {
        byte[] keystoneHeader = "6b657973746f6e65020001000000000000000000000000000000000000000000".FromHexCompact();

        byte[] fingerprint = HMACSHA256Algorithm.HashData(Keys.KeystoneHMACKey, Encoding.ASCII.GetBytes(passcode));

        byte[] macInput = [.. keystoneHeader, .. fingerprint];

        byte[] final = HMACSHA256Algorithm.HashData(Keys.KeystoneMacData, macInput);

        return [.. keystoneHeader, .. fingerprint, .. final];
    }

    #endregion Key Derivation

    #region Utility Methods

    /// <summary>
    /// XORs a with b and stores the result in a
    /// </summary>
    /// <param name="a">First byte array</param>
    /// <param name="b">Second byte array</param>
    /// <returns>A byte array representing the result of XORing a with b.</returns>
    public static byte[] Xor(this byte[] a, byte[] b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] ^= b[i];
        }

        return a;
    }

    /// <summary>
    /// Converts a hexadecimal string representation to a byte array.
    /// </summary>
    /// <param name="k">The hexadecimal string to convert.</param>
    /// <returns>A byte array representing the hexadecimal value of the string.</returns>
    public static byte[] FromHexCompact(this string k)
    {
        List<byte> b = [];
        string key = k.Replace(" ", string.Empty);

        for (int x = 0; x < key.Length - 1;)
        {
            byte result = 0;
            int sub;

            for (int i = 0; i < 2; i++, x++)
            {
                result <<= 4;

                if (key[x] >= '0' && key[x] <= '9')
                {
                    sub = '0';
                }
                else if (key[x] >= 'a' && key[x] <= 'f')
                {
                    sub = 'a' - 10;
                }
                else if (key[x] >= 'A' && key[x] <= 'F')
                {
                    sub = 'A' - 10;
                }
                else
                {
                    continue;
                }

                result |= (byte)(key[x] - sub);
            }

            b.Add(result);
        }

        return [.. b];
    }

    /// <summary>
    /// Combines multiple hash codes into a single hash code.
    /// </summary>
    /// <param name="hashCodes">The hash codes to combine.</param>
    /// <returns>An integer representing the combined hash code.</returns>
    public static int CombineHashCodes(params int[] hashCodes)
    {
        int hash1 = (5381 << 16) + 5381;
        int hash2 = hash1;

        int i = 0;

        foreach (int hashCode in hashCodes)
        {
            if (i % 2 == 0)
            {
                hash1 = ((hash1 << 5) + hash1 + (hash1 >> 27)) ^ hashCode;
            }
            else
            {
                hash2 = ((hash2 << 5) + hash2 + (hash2 >> 27)) ^ hashCode;
            }

            ++i;
        }

        return hash1 + (hash2 * 1566083941);
    }

    #endregion Utility Methods

}
