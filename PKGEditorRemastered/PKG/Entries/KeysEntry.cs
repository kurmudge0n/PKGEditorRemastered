using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a Keys Entry That Stores the Package's Key Derivation Data
/// </summary>
/// <remarks>
/// A Keys Entry is a special type of entry in a PKG file that contains the necessary information for deriving
/// the encryption keys used to encrypt and decrypt the package's contents. It includes a seed digest, which is a
/// SHA-256 hash of the content ID, and an array of seven RSA-encrypted entry keys. These keys are generated based
/// on the content ID and a passcode, allowing for secure access to the package's data.
/// </remarks>
public class KeysEntry : Entry
{

    #region Fields

    /// <summary>
    /// SHA-256 Digest of the Content ID
    /// </summary>
    public byte[] SeedDigest;

    /// <summary>
    /// The Seven RSA-Encrypted Entry Keys
    /// </summary>
    public PKGEntryKeyModel[] Keys;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Key Entry Identifier
    /// </summary>
    public override ENTRY_ID ID => ENTRY_ID.EntryKeys;

    /// <summary>
    /// The Name of the Key Entry
    /// </summary>
    public override string? Name => null;

    /// <summary>
    /// The Serialized Entry Length
    /// </summary>
    public override uint Length => 2048;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates a Keys Entry From a Seed Digest and Keys
    /// </summary>
    /// <param name="digest">Seed Digest</param>
    /// <param name="keys">Entry Keys</param>
    public KeysEntry(byte[] digest, PKGEntryKeyModel[] keys)
    {
        SeedDigest = digest;
        Keys = keys;
    }

    /// <summary>
    /// Creates a Keys Entry From a Content ID and Passcode
    /// </summary>
    /// <param name="contentID">Content ID</param>
    /// <param name="passcode">Passcode</param>
    public KeysEntry(string contentID, string passcode)
    {
        // Initialize the Keys array with a length of 7.
        Keys = new PKGEntryKeyModel[7];

        // Compute the Seed Digest by hashing the Content ID padded to 48 bytes with null characters.
        SeedDigest = SHA256.HashData(Encoding.ASCII.GetBytes(contentID.PadRight(48, '\0')));

        // Generate the seven entry keys using the content ID and passcode.
        for (uint i = 0; i < 7; i++)
        {
            byte[] passcodeKey = Utilities.ComputeKeys(contentID, passcode, i);

            Keys[i] = new PKGEntryKeyModel {
                // Compute the digest for the entry key by hashing the passcode key and XORing it with the passcode key.
                Digest = SHA256.HashData(passcodeKey).XOR(passcodeKey),

                // Generate the RSA-2048 encrypted key using the public key and the passcode key.
                Key = Utilities.GenerateRSA2048EncryptKey(
                    PKGEditorRemastered.Helpers.Cryptography.Keys.PKGPublicKeys[i],
                    passcodeKey
                )
            };
        }

        // Generate the RSA-2048 encrypted key for the first entry key using the public key and the passcode.
        Keys[0].Key = Utilities.GenerateRSA2048EncryptKey(
            PKGEditorRemastered.Helpers.Cryptography.Keys.PKGPublicKeys[0],
            Encoding.ASCII.GetBytes(passcode)
        );
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes the Key Entry To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        // Write the Seed Digest to the stream.
        stream.Write(SeedDigest, 0, 32);

        // Write each entry key's digest to the stream.
        foreach (PKGEntryKeyModel key in Keys)
        {
            stream.Write(key.Digest, 0, 32);
        }

        // Write each entry key's RSA-encrypted key to the stream.
        foreach (PKGEntryKeyModel key in Keys)
        {
            stream.Write(key.Key, 0, 256);
        }
    }

    /// <summary>
    /// Reads a Keys Entry From a PKG
    /// </summary>
    /// <param name="e">Entry Metadata</param>
    /// <param name="pkg">PKG Stream</param>
    /// <returns>The read Keys entry</returns>
    public static KeysEntry Read(MetaEntryModel e, Stream pkg)
    {
        // Set the position of the stream to the data offset of the entry.
        pkg.Position = e.DataOffset;

        // Read the seed digest from the stream.
        byte[] seedDigest = pkg.ReadBytes(32);

        // Initialize arrays to hold the digests and keys.
        byte[][] digests = new byte[7][];
        PKGEntryKeyModel[] keys = new PKGEntryKeyModel[7];

        // Read the digests for each of the seven entry keys from the stream.
        for (int x = 0; x < 7; x++)
        {
            digests[x] = pkg.ReadBytes(32);
        }

        // Read the RSA-encrypted keys for each of the seven entry keys from the stream.
        for (int x = 0; x < 7; x++)
        {
            keys[x] = new PKGEntryKeyModel {
                Digest = digests[x],
                Key = pkg.ReadBytes(256)
            };
        }

        return new KeysEntry(seedDigest, keys) {
            EntryMetadata = e
        };
    }

    #endregion Public Methods

}
