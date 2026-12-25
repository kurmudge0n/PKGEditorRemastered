using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a Single Entry in a PKG Package
/// </summary>
/// <remarks>
/// Provides the entry's identity, length, and serialization, including encrypted write support.
/// </remarks>
public abstract class Entry
{

    #region Fields

    /// <summary>
    /// The Entry Metadata
    /// </summary>
    private MetaEntryModel? _meta;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Identifier of the Entry
    /// </summary>
    public abstract ENTRY_ID ID { get; }

    /// <summary>
    /// The Length of the Entry in Bytes
    /// </summary>
    public abstract uint Length { get; }

    /// <summary>
    /// The Name of the Entry (or Null if the Entry Has No Name)
    /// </summary>
    public abstract string? Name { get; }

    /// <summary>
    /// The Entry Metadata
    /// </summary>
    /// <remarks>
    /// Must be initialized before use.
    /// </remarks>
    public MetaEntryModel EntryMetadata
    {
        get => _meta ?? throw new InvalidOperationException("The package entry metadata was not initialized.");
        set => _meta = value;
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Writes the Entry To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public abstract void Write(Stream stream);

    /// <summary>
    /// Writes the Entry While Checking Cancellation Before and After the Write
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public virtual void Write(Stream stream, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Write(stream);
        cancellationToken.ThrowIfCancellationRequested();
    }

    /// <summary>
    /// Writes the Entry in an Encrypted Form to the Given Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    /// <param name="contentID">Content ID</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public void WriteEncrypted(
        Stream stream,
        string contentID,
        string passcode,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        byte[] ivKey = SHA256.HashData(
            [
                .. EntryMetadata.GetBytes(),
                .. Utilities.ComputeKeys(contentID, passcode, EntryMetadata.KeyIndex)
            ]
        );

        byte[] tmp = new byte[Length];

        using (MemoryStream ms = new(tmp))
        {
            Write(ms, cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();

        _ = Utilities.AESEncrypt(
            tmp,
            tmp,
            tmp.Length,
            [.. ivKey.Skip(16).Take(16)],
            [.. ivKey.Take(16)]
        );

        cancellationToken.ThrowIfCancellationRequested();
        stream.Write(tmp, 0, tmp.Length);
    }

    /// <summary>
    /// Decrypts the Given Bytes Using the Entry Encryption
    /// </summary>
    /// <param name="entryBytes">Entry Bytes</param>
    /// <param name="contentID">Content ID</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="meta">Entry Metadata</param>
    /// <returns>The decrypted entry bytes</returns>
    public static byte[] Decrypt(
        byte[] entryBytes,
        string contentID,
        string passcode,
        MetaEntryModel meta
    )
    {
        return Decrypt(
            entryBytes,
            Utilities.ComputeKeys(contentID, passcode, meta.KeyIndex),
            meta
        );
    }

    /// <summary>
    /// Decrypts the Given Entry Using the Entry Encryption
    /// </summary>
    /// <param name="entryBytes">Entry Bytes</param>
    /// <param name="pkg">Package</param>
    /// <param name="meta">Entry Metadata</param>
    /// <returns>The decrypted entry bytes</returns>
    /// <exception cref="Exception">Thrown if the entry can't be decrypted.</exception>"
    public static byte[] Decrypt(
        byte[] entryBytes,
        Package pkg,
        MetaEntryModel meta
    )
    {
        // We only have the key for encryption key 3, so we can only decrypt entries that use that key.
        if (meta.KeyIndex != 3)
        {
            throw new Exception("We only have the key for encryption key 3");
        }

        KeysEntry entryKeys = pkg.EntryKeys
            ?? throw new InvalidDataException("The package is missing entry keys.");

        return Decrypt(
            entryBytes,
            Utilities.RSA2048Decrypt(entryKeys.Keys[3].Key, RSAKeysetPKGDerivedKey3.Parameters),
            meta
        );
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Decrypts the Entry Bytes Using the Provided Key Seed
    /// </summary>
    /// <param name="entryBytes">Entry Bytes</param>
    /// <param name="keySeed">Key Seed</param>
    /// <param name="meta">Entry Metadata</param>
    /// <returns>The decrypted entry bytes</returns>
    private static byte[] Decrypt(
        byte[] entryBytes,
        byte[] keySeed,
        MetaEntryModel meta
    )
    {
        byte[] ivKey = SHA256.HashData(
            [
                .. meta.GetBytes(),
                .. keySeed
            ]
        );

        byte[] retVal = new byte[entryBytes.Length];

        _ = Utilities.AESDecrypt(
            retVal,
            entryBytes,
            retVal.Length,
            [.. ivKey.Skip(16).Take(16)],
            [.. ivKey.Take(16)]
        );

        return retVal;
    }

    #endregion Private Methods

}
