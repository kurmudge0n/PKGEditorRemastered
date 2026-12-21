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
/// Entry
/// </summary>
public abstract class Entry
{

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public abstract ENTRY_ID ID { get; }

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Entry length in bytes</value>
    public abstract uint Length { get; }

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Entry name, or null if the entry has no name.</value>
    public abstract string? Name { get; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public abstract void Write(Stream s);

    /// <summary>
    /// Writes the Entry While Checking Cancellation Before and After the Write
    /// </summary>
    /// <param name="s">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public virtual void Write(Stream s, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Write(s);
        cancellationToken.ThrowIfCancellationRequested();
    }

    #endregion Public Methods

    #region Fields

    /// <summary>
    /// Meta
    /// </summary>
    private MetaEntryModel? _meta;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Meta
    /// </summary>
    /// <value>Initialized Entry Metadata</value>
    public MetaEntryModel Metadata
    {
        get => _meta ?? throw new InvalidOperationException("The package entry metadata was not initialized.");
        set => _meta = value;
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Writes the Entry in an Encrypted Form to the Given Stream
    /// </summary>
    public void WriteEncrypted(
        Stream s,
        string contentID,
        string passcode,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        byte[] ivKey = SHA256.HashData(
            [
                .. Metadata.GetBytes(),
                .. Utilities.ComputeKeys(contentID, passcode, Metadata.KeyIndex)
            ]
        );

        byte[] tmp = new byte[Length];

        using (MemoryStream ms = new(tmp))
        {
            Write(ms, cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();
        _ = Utilities.AESEncrypt(tmp, tmp, tmp.Length, [.. ivKey.Skip(16).Take(16)], [.. ivKey.Take(16)]);
        cancellationToken.ThrowIfCancellationRequested();
        s.Write(tmp, 0, tmp.Length);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Decrypt
    /// </summary>
    /// <param name="entryBytes">Entry Bytes</param>
    /// <param name="keySeed">Key Seed</param>
    /// <param name="meta">Meta</param>
    /// <returns>Byte[] Result</returns>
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

    #region Public Methods

    /// <summary>
    /// Decrypts the Given Bytes Using the Entry Encryption
    /// </summary>
    public static byte[] Decrypt(
        byte[] entryBytes,
        string contentID,
        string passcode,
        MetaEntryModel meta
    )
    {
        return Decrypt(entryBytes, Utilities.ComputeKeys(contentID, passcode, meta.KeyIndex), meta);
    }

    /// <summary>
    /// Decrypts the Given Entry Using the Entry Encryption
    /// </summary>
    /// <remarks>
    /// Throws an exception if it can't be decrypted.
    /// </remarks>
    public static byte[] Decrypt(
        byte[] entryBytes,
        PKG pkg,
        MetaEntryModel meta
    )
    {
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

}
