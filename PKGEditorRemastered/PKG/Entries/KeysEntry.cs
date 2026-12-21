using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The ENTRY_KEYS Entry
/// </summary>
public class KeysEntry : Entry
{

    #region Constructors

    /// <summary>
    /// Keys Entry
    /// </summary>
    /// <param name="digest">Digest</param>
    /// <param name="keys">Keys</param>
    public KeysEntry(byte[] digest, PKGEntryKeyModel[] keys)
    {
        SeedDigest = digest;
        Keys = keys;
    }

    /// <summary>
    /// Keys Entry
    /// </summary>
    /// <param name="contentID">Content ID</param>
    /// <param name="passcode">Passcode</param>
    public KeysEntry(string contentID, string passcode)
    {
        Keys = new PKGEntryKeyModel[7];
        SeedDigest = SHA256.HashData(Encoding.ASCII.GetBytes(contentID.PadRight(48, '\0')));

        for (uint i = 0; i < 7; i++)
        {
            byte[] passcodeKey = Utilities.ComputeKeys(contentID, passcode, i);

            Keys[i] = new PKGEntryKeyModel
            {
                Digest = SHA256.HashData(passcodeKey).XOR(passcodeKey),
                Key = Utilities.GenerateRSA2048EncryptKey(PKGEditorRemastered.Helpers.Cryptography.Keys.PKGPublicKeys[i], passcodeKey)
            };
        }

        Keys[0].Key = Utilities.GenerateRSA2048EncryptKey(
            PKGEditorRemastered.Helpers.Cryptography.Keys.PKGPublicKeys[0],
            Encoding.ASCII.GetBytes(passcode)
        );
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Seed Digest
    /// </summary>
    public byte[] SeedDigest;

    /// <summary>
    /// Keys
    /// </summary>
    public PKGEntryKeyModel[] Keys;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the Entry Identifier
    /// </summary>
    /// <value>The entry keys identifier.</value>
    public override ENTRY_ID ID => ENTRY_ID.EntryKeys;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Null because the entry has no name.</value>
    public override string? Name => null;

    /// <summary>
    /// Gets the Serialized Entry Length
    /// </summary>
    /// <value>The length in bytes.</value>
    public override uint Length => 2048;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        s.Write(SeedDigest, 0, 32);

        foreach (PKGEntryKeyModel key in Keys)
        {
            s.Write(key.Digest, 0, 32);
        }

        foreach (PKGEntryKeyModel key in Keys)
        {
            s.Write(key.Key, 0, 256);
        }
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="e">E</param>
    /// <param name="pkg">PKG</param>
    /// <returns>Keys Entry Result</returns>
    public static KeysEntry Read(MetaEntryModel e, Stream pkg)
    {
        pkg.Position = e.DataOffset;

        byte[] seedDigest = pkg.ReadBytes(32);
        byte[][] digests = new byte[7][];
        PKGEntryKeyModel[] keys = new PKGEntryKeyModel[7];

        for (int x = 0; x < 7; x++)
        {
            digests[x] = pkg.ReadBytes(32);
        }

        for (int x = 0; x < 7; x++)
        {
            keys[x] = new PKGEntryKeyModel
            {
                Digest = digests[x],
                Key = pkg.ReadBytes(256)
            };
        }

        return new KeysEntry(seedDigest, keys) { Metadata = e };
    }

    #endregion Public Methods

}
