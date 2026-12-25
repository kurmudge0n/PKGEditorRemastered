using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.Helpers.Randomness;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using HMACSHA256Algorithm = System.Security.Cryptography.HMACSHA256;
using SHA256Algorithm = System.Security.Cryptography.SHA256;

namespace PKGEditorRemastered.Helpers.Cryptography;

/// <summary>
/// A Static Class Containing Cryptographic Helper Functions for PlayStation File System and PKG Operations
/// </summary>
public static class Utilities
{

    #region PFS Key Operations

    /// <summary>
    /// Generates a Cryptographic Key for PlayStation File System Operations Based on the Provided
    /// PlayStation File System Encryption Key, Seed Value, and Index
    /// </summary>
    /// <param name="ekpfs">PlayStation File System Encryption Key</param>
    /// <param name="seed">Seed Value</param>
    /// <param name="index">Index Value</param>
    /// <returns>A byte array representing the generated cryptographic key.</returns>
    public static byte[] GeneratePFSCryptoKey(
        byte[] ekpfs,
        byte[] seed,
        uint index
    )
    {
        byte[] buffer = new byte[4 + seed.Length];

        Array.Copy(BitConverter.GetBytes(index), buffer, 4);
        Array.Copy(seed, 0, buffer, 4, seed.Length);

        using HMACSHA256Algorithm hmac = new(ekpfs);

        return hmac.ComputeHash(buffer);
    }

    /// <summary>
    /// Generates Encryption Data and Tweak Keys for PlayStation File System Operations Based on the Provided
    /// PlayStation File System Encryption Key and Seed Value
    /// </summary>
    /// <param name="ekpfs">PlayStation File System Encryption Key</param>
    /// <param name="seed">Seed Value</param>
    /// <param name="newCrypt">Indicates whether to use a new cryptographic key</param>
    /// <returns>A tuple containing the encryption data key and tweak key as byte arrays.</returns>
    public static Tuple<byte[], byte[]> GeneratePFSEncryptionKey(
        byte[] ekpfs,
        byte[] seed,
        bool newCrypt = false
    )
    {
        byte[] encKey = GeneratePFSCryptoKey(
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

        return Tuple.Create(dataKey, tweakKey);
    }

    /// <summary>
    /// Generates a Signing Key for PFS Operations Based on the Provided EKPFS and Seed
    /// </summary>
    /// <param name="ekpfs">EKPFS Key</param>
    /// <param name="seed">Seed Value</param>
    /// <returns>A byte array representing the generated signing key.</returns>
    public static byte[] PFSGenSignKey(byte[] ekpfs, byte[] seed)
    {
        return GeneratePFSCryptoKey(ekpfs, seed, 2);
    }

    /// <summary>
    /// Decrypts a PKCS#1 v1.5 Encrypted PlayStation File System Key (EKPFS) Using the Provided RSA Keyset
    /// </summary>
    /// <param name="ekpfs">Encrypted PlayStation File System Key</param>
    /// <param name="keyset">RSA Keyset</param>
    /// <returns>A byte array representing the decrypted PlayStation File System Key.</returns>
    public static byte[] DecryptEKPFS(byte[] ekpfs, RSAParameters keyset)
    {
        using RSA rsa = RSA.Create();

        rsa.ImportParameters(keyset);

        return rsa.Decrypt(ekpfs, RSAEncryptionPadding.Pkcs1);
    }

    #endregion PFS Key Operations

    #region RSA Operations

    /// <summary>
    /// Generates A Custom RSA-2048 Encryption Key Using a Mersenne Twister Pseudorandom Number Generator
    /// to Pad the Input Hash Before Performing Modular Exponentiation with the Given Modulus
    /// </summary>
    /// <param name="modulus">RSA Modulus</param>
    /// <param name="hash">Hash To Encrypt</param>
    /// <returns>A byte array representing the encrypted hash.</returns>
    public static byte[] GenerateRSA2048EncryptKey(byte[] modulus, byte[] hash)
    {
        // Generate a Mersenne Twister PRNG seed from the modulus and hash.
        byte[] buffer = new byte[256 + 32];

        // Concatenate the modulus and hash to create a seed for the Mersenne Twister PRNG.
        Buffer.BlockCopy(modulus, 0, buffer, 0, 256);
        Buffer.BlockCopy(hash, 0, buffer, 256, 32);

        byte[] finalHash = SHA256Algorithm.HashData(SHA256Algorithm.HashData(buffer));
        uint[] finalHashInts = new uint[8];

        // Convert the final hash into an array of 8 unsigned integers for seeding the Mersenne Twister.
        for (int i = 0; i < 32; i += 4)
        {
            finalHashInts[i / 4] = ((uint)finalHash[0 + i] << 24)
                | ((uint)finalHash[1 + i] << 16)
                | ((uint)finalHash[2 + i] << 8)
                | ((uint)finalHash[3 + i] << 0);
        }

        MersenneTwister randomGenerator = new(finalHashInts);

        // Pad the input hash to 256 bytes using the Mersenne Twister PRNG.
        MemoryStream shaSource = new(48);
        byte[] paddedInput = new byte[256];

        paddedInput[0] = 0;
        paddedInput[1] = 2;
        paddedInput[223] = 0;

        // Copy the original hash into the padded input starting at index 224.
        Buffer.BlockCopy(hash, 0, paddedInput, 224, 32);

        // Fill the padded input with random non-zero bytes generated by the Mersenne Twister PRNG.
        for (int k = 2; k < 223;)
        {
            shaSource.Position = 0;

            for (int i = 0; i < 12; i++)
            {
                shaSource.WriteUnsignedInt(randomGenerator.Int32(), BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
            }

            byte[] randomBytes = ComputeSHA256Hash(shaSource);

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

        // Encrypt the padded input with RSA 2048 (modular exponentiation).
        return RSA2048Encrypt(paddedInput, modulus);
    }

    /// <summary>
    /// Signs a SHA-256 Hash Using RSA-2048 with the Provided Keyset
    /// </summary>
    /// <param name="sha256Hash">Hash</param>
    /// <param name="keyset">Keys to use</param>
    /// <returns>A byte array representing the RSA-2048 signature of the hash.</returns>
    public static byte[] SignSHA256HashWithRSA2048(byte[] sha256Hash, RSAParameters keyset)
    {
        RSACryptoServiceProvider rsa = new();

        rsa.ImportParameters(keyset);

        return rsa.SignHash(sha256Hash, CryptoConfig.MapNameToOID("SHA256"));
    }

    /// <summary>
    /// Verifies a SHA-256 Hash Signature Using RSA-2048 with the Provided Keyset
    /// </summary>
    /// <param name="sha256Hash">SHA-256 Hash</param>
    /// <param name="signature">Signature Byte Array</param>
    /// <param name="keyset">Keyset</param>
    /// <returns>A boolean value indicating whether the SHA-256 hash signature is valid.</returns>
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
    /// Encrypts a Byte Array Using RSA-2048 with the Provided Modulus Byte Array and Exponent Integer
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
        // Convert the input value, modulus, and exponent to BigInteger representations for modular exponentiation.
        BigInteger message = new([.. value.Reverse()]);

        // Append a zero byte to the modulus to ensure it is treated as a positive number during modular exponentiation.
        BigInteger modulus = new([.. mod.Reverse(), .. new byte[] { 0 }]);

        // Perform modular exponentiation using the provided exponent and modulus to encrypt the message.
        BigInteger exponent = new(exp);

        // Convert the result of modular exponentiation back to a byte array and take the first 256 bytes.
        IEnumerable<byte> leResult = BigInteger.ModPow(message, exponent, modulus).ToByteArray().Take(256);

        // Pad the result with zeros to ensure it is 256 bytes long, and reverse the byte order to return
        // a Big-Endian representation.
        return [..
            leResult
                .Concat(Enumerable.Range(0, 256 - leResult.Count()).Select(x => (byte)0))
                .Reverse()
        ];
    }

    /// <summary>
    /// Decrypts a Byte Array Using RSA-2048 with the Provided Keyset
    /// </summary>
    /// <param name="cipherText">Ciphertext</param>
    /// <param name="keyset">Keyset</param>
    /// <returns>A byte array representing the decrypted value.</returns>
    public static byte[] RSA2048Decrypt(byte[] cipherText, RSAParameters keyset)
    {
        RSACryptoServiceProvider rsa = new();

        rsa.ImportParameters(keyset);

        return rsa.Decrypt(cipherText, false);
    }

    #endregion RSA Operations

    #region AES Operations

    /// <summary>
    /// Encrypts a Byte Array Using AES in CBC Mode with CFB-128 Feedback
    /// </summary>
    /// <param name="out">Out</param>
    /// <param name="in">In</param>
    /// <param name="size">Size</param>
    /// <param name="key">Key</param>
    /// <param name="iv">Iv</param>
    /// <returns>An integer representing the result of the encryption operation.</returns>
    public static int AESEncrypt(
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
    /// Decrypts a Byte Array Using AES in CBC Mode with CFB-128 Feedback
    /// </summary>
    /// <param name="out">Out</param>
    /// <param name="in">In</param>
    /// <param name="size">Size</param>
    /// <param name="key">Key</param>
    /// <param name="iv">Iv</param>
    /// <returns>An integer representing the result of the decryption operation.</returns>
    public static int AESDecrypt(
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
    /// Computes the SHA-256 Hash of the Given Stream
    /// </summary>
    /// <param name="stream">Data</param>
    /// <returns>A byte array representing the SHA-256 hash of the given stream.</returns>
    public static byte[] ComputeSHA256Hash(Stream stream)
    {
        stream.Position = 0;

        return SHA256Algorithm.Create().ComputeHash(stream);
    }

    /// <summary>
    /// Computes the SHA-256 Hash of a Portion of the Given Stream, Starting at the Specified Position and Reading
    /// the Specified Length
    /// </summary>
    /// <param name="stream">Data</param>
    /// <param name="start">Start</param>
    /// <param name="length">Length</param>
    /// <returns>A byte array representing the SHA-256 hash of the specified portion of the stream.</returns>
    public static byte[] ComputeSHA256Hash(
        Stream stream,
        long start,
        long length
    )
    {
        using SubStream subStream = new(stream, start, length);

        return ComputeSHA256Hash(subStream);
    }

    /// <summary>
    /// Computes the HMAC SHA-256 of the Given Stream Using the Provided Key
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="stream">Data</param>
    /// <returns>A byte array representing the HMAC SHA-256 of the given stream.</returns>
    public static byte[] ComputeSHA256HMAC(byte[] key, Stream stream)
    {
        stream.Position = 0;
        return new HMACSHA256Algorithm(key).ComputeHash(stream);
    }

    /// <summary>
    /// Computes the HMAC SHA-256 of a Portion of the Given Stream Using the Provided Key, Starting at the
    /// Specified Position and Reading the Specified Length
    /// </summary>
    /// <param name="key">Key</param>
    /// <param name="stream">Data</param>
    /// <param name="start">Start</param>
    /// <param name="length">Length</param>
    /// <returns>A byte array representing the HMAC SHA-256 of the specified portion of the stream.</returns>
    public static byte[] ComputeSHA256HMAC(
        byte[] key,
        Stream stream,
        long start,
        long length
    )
    {
        using SubStream subSteam = new(stream, start, length);

        return ComputeSHA256HMAC(key, subSteam);
    }

    #endregion Hash Operations

    #region Key Derivation

    /// <summary>
    /// Computes the Keys for a Given Content ID, Passcode, and Index
    /// </summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item>The content ID must be 36 characters long, and the passcode must be 32 characters long.</item>
    ///         <item>
    ///             The method concatenates the SHA-256 hashes of the index, content ID, and passcode to produce a
    ///             final SHA-256 hash that serves as the derived key.
    ///         </item>
    ///         <item>
    ///             The key is the result of a SHA-256 hash of the concatenation of:
    ///             <list type="bullet">
    ///                 <item>The SHA-256 hash of the index (4 bytes big-endian)</item>
    ///                 <item>The SHA-256 hash of the Content ID (36 bytes padded to 48 with nulls)</item>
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

        // Concatenate the SHA-256 hashes of the index, content ID, and passcode to produce the final SHA-256 hash.
        Buffer.BlockCopy(
            SHA256Algorithm.HashData([.. BitConverter.GetBytes(index).Reverse()]),
            0,
            data,
            0,
            32
        );

        // Pad the content ID to 48 bytes with null characters and compute its SHA-256 hash.
        Buffer.BlockCopy(
            SHA256Algorithm.HashData(Encoding.ASCII.GetBytes(contentID.PadRight(48, '\0'))),
            0,
            data,
            32,
            32
        );

        Buffer.BlockCopy(
            Encoding.ASCII.GetBytes(passcode),
            0,
            data,
            64,
            32
        );

        return SHA256Algorithm.HashData(data);
    }

    /// <summary>
    /// Creates a Keystone for a Given Passcode
    /// </summary>
    /// <param name="passcode">Passcode</param>
    /// <returns>A byte array representing the keystone.</returns>
    public static byte[] CreateKeystone(string passcode)
    {
        byte[] keystoneHeader = "6b657973746f6e65020001000000000000000000000000000000000000000000".FromHexCompact();

        // Compute the fingerprint by hashing the passcode with the Keystone HMAC key.
        byte[] fingerprint = HMACSHA256Algorithm.HashData(Keys.KeystoneHMACKey, Encoding.ASCII.GetBytes(passcode));

        // Concatenate the keystone header and fingerprint to create the input for the final HMAC computation.
        byte[] finalHMACInput = [
            .. keystoneHeader,
            .. fingerprint
        ];

        // Compute the final HMAC using the Keystone MAC data as the key and the concatenated input.
        byte[] finalHMAC = HMACSHA256Algorithm.HashData(Keys.KeystoneHMACData, finalHMACInput);

        return [
            .. keystoneHeader,
            .. fingerprint,
            .. finalHMAC
        ];
    }

    #endregion Key Derivation

    #region Utility Methods

    /// <summary>
    /// XORs Two Byte Arrays of Equal Length and Returns the Resulting Byte Array
    /// </summary>
    /// <param name="a">First Byte Array</param>
    /// <param name="b">Second Byte Array</param>
    /// <returns>
    /// A byte array representing the result of XORing <paramref name="a"/> with <paramref name="b"/>.
    /// </returns>
    public static byte[] XOR(this byte[] a, byte[] b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] ^= b[i];
        }

        return a;
    }

    /// <summary>
    /// Converts a Hexadecimal String Representation to a Byte Array
    /// </summary>
    /// <param name="hexString">Hexadecimal String</param>
    /// <returns>A byte array representing the hexadecimal value of the string.</returns>
    public static byte[] FromHexCompact(this string hexString)
    {
        List<byte> bytes = [];
        string key = hexString.Replace(" ", string.Empty);

        // Iterate through the hexadecimal string two characters at a time to convert each pair into a byte.
        for (int x = 0; x < key.Length - 1;)
        {
            byte result = 0;
            int sub;

            // Convert two hexadecimal characters into a single byte.
            for (int i = 0; i < 2; i++, x++)
            {
                // Shift the result left by 4 bits to make room for the next nibble (4 bits).
                result <<= 4;

                // If the current character is a valid hexadecimal digit, determine its numeric value by
                // subtracting the appropriate base value ('0', 'a', or 'A').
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

                // Subtract the base value from the current character to get its numeric value and combine it
                // with the result.
                result |= (byte)(key[x] - sub);
            }

            bytes.Add(result);
        }

        return [.. bytes];
    }

    /// <summary>
    /// Combines Multiple Hash Codes Into a Single Hash Code
    /// </summary>
    /// <param name="hashCodes">Hash Codes</param>
    /// <returns>An integer representing the combined hash code.</returns>
    public static int CombineHashCodes(params int[] hashCodes)
    {
        // Use a variation of the DJB2 hash algorithm to combine multiple hash codes into a single hash code.
        int hash1 = (5381 << 16) + 5381;
        int hash2 = hash1;

        int i = 0;

        // Iterate through the provided hash codes and combine them using bitwise operations.
        foreach (int hashCode in hashCodes)
        {
            // Alternate between two hash values to reduce collisions and improve distribution.
            if (i % 2 == 0)
            {
                // Update hash1 using a combination of left shifts, additions, and XOR operations.
                hash1 = ((hash1 << 5) + hash1 + (hash1 >> 27)) ^ hashCode;
            }
            else
            {
                // Update hash2 using a similar combination of left shifts, additions, and XOR operations.
                hash2 = ((hash2 << 5) + hash2 + (hash2 >> 27)) ^ hashCode;
            }

            ++i;
        }

        // Combine the two hash values into a single hash code using multiplication and addition to reduce collisions.
        return hash1 + (hash2 * 1566083941);
    }

    #endregion Utility Methods

}
