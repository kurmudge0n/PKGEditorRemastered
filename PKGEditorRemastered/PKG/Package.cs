using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Entries;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.SFO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG;

/// <summary>
/// Represents a PlayStation PKG Package Container
/// </summary>
/// <remarks>
/// Holds the header, key material, digests, and the entries that make up the package.
/// </remarks>
public class Package
{

    #region Constants

    /// <summary>
    /// The flag indicating that the package is finalized.
    /// </summary>
    public const uint PKG_FLAG_FINALIZED = 1u << 31;

    /// <summary>
    /// The PlayStation File System flag indicating that the image is nested.
    /// </summary>
    public const ulong PKG_PFS_FLAG_NESTED_IMAGE = 0x8000000000000000UL;

    /// <summary>
    /// The size, in bytes, of each entry in the package entry table.
    /// </summary>
    public const int PKG_TABLE_ENTRY_SIZE = 0x20;

    /// <summary>
    /// The size, in bytes, of an entry keyset.
    /// </summary>
    public const int PKG_ENTRY_KEYSET_SIZE = 0x20;

    /// <summary>
    /// The size, in bytes, of a SHA-256 hash.
    /// </summary>
    public const int HASH_SIZE = 0x20;

    /// <summary>
    /// The entry name of the param.sfo System File Object.
    /// </summary>
    public readonly string PKG_ENTRY_NAME_PARAM_SFO = ENTRY_ID.ParamSFO.GetDescription();

    /// <summary>
    /// The entry name of the shareparam.json file.
    /// </summary>
    public readonly string PKG_ENTRY_NAME_SHAREPARAM_JSON = ENTRY_ID.ShareParamJSON.GetDescription();

    /// <summary>
    /// The starting entry identifier for SC entries.
    /// </summary>
    public const uint PKG_SC_ENTRY_ID_START = (uint)ENTRY_ID.LicenseDAT;

    /// <summary>
    /// The maximum number of entry keys.
    /// </summary>
    public const int PKG_MAX_ENTRY_KEYS = 7;

    /// <summary>
    /// The size, in bytes, of the Content ID hash.
    /// </summary>
    public const int PKG_CONTENT_ID_HASH_SIZE = HASH_SIZE;

    /// <summary>
    /// The size, in bytes, of the seven XOR hashes of the derived entry keys.
    /// </summary>
    public const int PKG_ENTRY_KEYS_XHASHES_SIZE = PKG_MAX_ENTRY_KEYS * HASH_SIZE;

    /// <summary>
    /// The size, in bytes, of the passcode key.
    /// </summary>
    public const int PKG_PASSCODE_KEY_SIZE = Constants.HEX_100;

    /// <summary>
    /// The size, in bytes, of the image key.
    /// </summary>
    public const int PKG_IMAGE_KEY_SIZE = Constants.HEX_100;

    /// <summary>
    /// The size, in bytes, of an entry key.
    /// </summary>
    public const int PKG_ENTRY_KEY_SIZE = Constants.HEX_100;

    /// <summary>
    /// The offset, in bytes, of the PlayGo chunk hash table.
    /// </summary>
    public const int PKG_PLAYGO_CHUNK_HASH_TABLE_OFFSET = 0x40;

    /// <summary>
    /// The size, in bytes, of a PlayGo chunk hash.
    /// </summary>
    public const int PKG_PLAYGO_CHUNK_HASH_SIZE = Constants.HEX_4;

    /// <summary>
    /// The size, in bytes, of a PlayGo PlayStation File System chunk.
    /// </summary>
    public const int PKG_PLAYGO_PFS_CHUNK_SIZE = Constants.HEX_10000;

    /// <summary>
    /// The major version of the shareparam.json file.
    /// </summary>
    public const int PKG_SHAREPARAM_FILE_VERSION_MAJOR = 1;

    /// <summary>
    /// The minor version of the shareparam.json file.
    /// </summary>
    public const int PKG_SHAREPARAM_FILE_VERSION_MINOR = 10;

    /// <summary>
    /// The size, in bytes, of the Content ID.
    /// </summary>
    public const int PKG_CONTENT_ID_SIZE = Constants.HEX_30;

    /// <summary>
    /// The size, in bytes, of the package header.
    /// </summary>
    public const int PKG_HEADER_SIZE = 0x5A0;

    /// <summary>
    /// The size, in bytes, of the encrypted entry keyset.
    /// </summary>
    public const int PKG_ENTRY_KEYSET_ENC_SIZE = Constants.HEX_100;

    #endregion Constants

    #region Fields

    /// <summary>
    /// PKG Header Structure
    /// <para/>(0x000 - 0x5A0, HeaderModel)
    /// </summary>
    public HeaderModel Header;

    /// <summary>
    /// SHA-256 Digest of the PKG Header
    /// <para/>(0xFE0 - 0xFFF, Byte[32])
    /// </summary>
    public required byte[] HeaderDigest;

    /// <summary>
    /// RSA-2048 Signature of the PKG Header
    /// <para/>(0x1000 - 0x10FF, Byte[256])
    /// </summary>
    public required byte[] HeaderSignature;

    /// <summary>
    /// The ENTRY_KEYS Entry
    /// <para/>(0x2000 - 0x27FF, KeysEntry)
    /// </summary>
    public KeysEntry? EntryKeys;

    /// <summary>
    /// The IMAGE_KEY Entry
    /// <para/>(0x2800 - 0x28FF, GenericEntry)
    /// </summary>
    public GenericEntry? ImageKey;

    /// <summary>
    /// The GENERAL_DIGESTS Entry
    /// <para/>(0x2900 - 0x2A7F, GeneralDigestsEntry)
    /// </summary>
    public GeneralDigestsEntry? GeneralDigests;

    /// <summary>
    /// The METAS Entry, the Table of Meta Entries
    /// <para/>(0x2A80 - 0x2xxx, MetasEntry)
    /// </summary>
    public required MetadataEntry Metas;

    /// <summary>
    /// The DIGESTS Entry, the Table of Entry Digests
    /// </summary>
    public GenericEntry? Digests;

    /// <summary>
    /// The ENTRY_NAMES Entry
    /// </summary>
    public NameTableEntry? EntryNames;

    /// <summary>
    /// The license.dat Entry
    /// </summary>
    public RIF.LicenseDAT? LicenseDAT;

    /// <summary>
    /// The license.info Entry
    /// </summary>
    public GenericEntry? LicenseInfo;

    /// <summary>
    /// The param.sfo Entry
    /// </summary>
    public SFOEntry? ParamSFO;

    /// <summary>
    /// The psreserved.dat Entry
    /// </summary>
    public GenericEntry? PSReservedDAT;

    /// <summary>
    /// The playgo-chunk.dat Entry
    /// </summary>
    public PlayGo.ChunkDAT? ChunkDAT;

    /// <summary>
    /// The playgo-chunk.sha Entry
    /// </summary>
    public GenericEntry? ChunkSHA;

    /// <summary>
    /// The playgo-manifest.xml Entry
    /// </summary>
    public GenericEntry? ChunkXML;

    /// <summary>
    /// The Entries That Make Up the Package Body
    /// </summary>
    public List<Entry>? Entries;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Decrypts the EKPFS for a Fake PKG
    /// </summary>
    /// <returns>The EKPFS key, or <see langword="null"/> on failure</returns>
    public byte[]? GetEKPFS()
    {
        try
        {
            KeysEntry entryKeys = EntryKeys ?? throw new InvalidDataException("The package is missing entry keys.");
            byte[] dk3 = Utilities.RSA2048Decrypt(entryKeys.Keys[3].Key, RSAKeysetPKGDerivedKey3.Parameters);
            GenericEntry imageKey = ImageKey ?? throw new InvalidDataException("The package is missing its image key.");
            byte[] iv_key = SHA256.HashData([.. imageKey.EntryMetadata.GetBytes(), .. dk3]);

            byte[] imageKeyData = imageKey.FileData
                ?? throw new InvalidDataException("The image key entry has no data.");

            byte[] imageKeyDecrypted = (byte[])imageKeyData.Clone();

            _ = Utilities.AESDecrypt(
                imageKeyDecrypted,
                imageKeyDecrypted,
                imageKeyDecrypted.Length,
                [.. iv_key.Skip(16).Take(16)],
                [.. iv_key.Take(16)]
            );

            return Utilities.RSA2048Decrypt(imageKeyDecrypted, RSAKeysetFakePKG.Parameters);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Checks If the Given Passcode Is Valid for This PKG
    /// </summary>
    /// <param name="passcode">Passcode to Check</param>
    /// <returns><see langword="true"/> if the passcode is correct; otherwise, <see langword="false"/></returns>
    public bool CheckPasscode(string passcode)
    {
        if (passcode is null || passcode.Length != 32)
        {
            return false;
        }

        KeysEntry entryKeys = EntryKeys ?? throw new InvalidDataException("The package is missing entry keys.");
        byte[] dk0 = Utilities.ComputeKeys(Header.ContentID, passcode, 0);
        byte[] digest0 = SHA256.HashData(dk0).XOR(dk0);

        return digest0.SequenceEqual(entryKeys.Keys[0].Digest);
    }

    /// <summary>
    /// Checks Whether the Specified Derived Key Is Valid
    /// </summary>
    /// <param name="dk">Derived Key</param>
    /// <param name="index">Key Index</param>
    /// <returns><see langword="true"/> if the key is valid; otherwise, <see langword="false"/></returns>
    public bool CheckDerivedKey(byte[] dk, int index)
    {
        if (index < 0 || index > 6)
        {
            throw new ArgumentException("Invalid derived key index: " + index);
        }

        if (dk is null || dk.Length != 32)
        {
            return false;
        }

        KeysEntry entryKeys = EntryKeys ?? throw new InvalidDataException("The package is missing entry keys.");
        byte[] digest = SHA256.HashData(dk).XOR(dk);

        return digest.SequenceEqual(entryKeys.Keys[index].Digest);

    }

    /// <summary>
    /// Checks Whether the Specified Key Is the EKPFS
    /// </summary>
    /// <param name="dk1">Derived Key</param>
    /// <returns><see langword="true"/> if the key is the EKPFS; otherwise, <see langword="false"/></returns>
    public bool CheckEKPFS(byte[] dk1)
    {
        return CheckDerivedKey(dk1, 1);
    }

    /// <summary>
    /// Computes the Content Digest
    /// </summary>
    /// <returns>The content digest</returns>
    internal byte[] ComputeContentDigest()
    {
        byte[] contentDigest;
        byte[] majorParamDigest = SHA256.HashData(Encoding.ASCII.GetBytes(CreateMajorParamString()));

        using (MemoryStream ms = new())
        {
            ms.Write(Encoding.ASCII.GetBytes(Header.ContentID), 0, 36);
            ms.Write(new byte[12], 0, 12);
            ms.WriteSignedInt((int)Header.DRMType, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
            ms.WriteSignedInt((int)Header.ContentType, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);

            if (
                Header.ContentType == CONTENT_TYPE.AC
                || Header.ContentType == CONTENT_TYPE.GD
                || Header.ContentFlags.HasFlag(CONTENT_FLAGS.GDAC)
            )
            {
                ms.Write(Header.PFS_image_digest, 0, 32);
            }

            ms.Write(majorParamDigest, 0, 32);

            contentDigest = Utilities.ComputeSHA256Hash(ms);
        }

        return contentDigest;
    }

    /// <summary>
    /// Computes the Header Digest
    /// </summary>
    /// <returns>The header digest</returns>
    internal byte[] ComputeHeaderDigest()
    {
        byte[] headerDigest;

        using (MemoryStream ms = new())
        {
            new PKGWriter(ms).WriteHeader(Header);

            using SHA256 hash = SHA256.Create();

            ms.Position = 0;

            _ = hash.TransformBlock(ms.ReadBytes(64), 0, 64, null, 0);

            ms.Position = Constants.HEX_400;

            _ = hash.TransformFinalBlock(ms.ReadBytes(128), 0, 128);

            headerDigest = hash.Hash ?? throw new CryptographicException("The PKG header hash was not calculated.");
        }

        return headerDigest;
    }

    /// <summary>
    /// Computes the Major Param Digest
    /// </summary>
    /// <returns>The major param digest</returns>
    internal byte[] ComputeMajorParamDigest()
    {
        return SHA256.HashData(Encoding.ASCII.GetBytes(CreateMajorParamString()));
    }

    /// <summary>
    /// Calculates the Digests for the GeneralDigests Entry
    /// </summary>
    /// <remarks>
    /// Preconditions: the following are set
    ///   - ParamSFO
    ///   - Content ID
    ///   - drm_type
    ///   - content_type
    ///   - pfs_image_digest (if there is a pfs image)
    ///   - all header values from 0x0 to 0x40
    ///   - all header values from <see cref="Constants.HEX_400"/> to 0x480
    /// </remarks>
    /// <returns>The calculated general digests</returns>
    public Dictionary<GENERAL_DIGEST, byte[]> CalcGeneralDigests()
    {
        SFOEntry paramSfo = ParamSFO
            ?? throw new InvalidDataException("The package is missing param.sfo.");

        Dictionary<GENERAL_DIGEST, byte[]> digests = new()
        {
            { GENERAL_DIGEST.HeaderDigest, ComputeHeaderDigest() },
            { GENERAL_DIGEST.GameDigest, Header.PFS_image_digest },
            { GENERAL_DIGEST.ContentDigest, ComputeContentDigest() },
            { GENERAL_DIGEST.MajorParamDigest, ComputeMajorParamDigest() },
            { GENERAL_DIGEST.ParamDigest, SHA256.HashData(paramSfo.ParamSFO.Serialize()) },
        };

        if (Header.ContentType == CONTENT_TYPE.AL)
        {
            _ = digests.Remove(GENERAL_DIGEST.GameDigest);
        }

        return digests;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the Major Param String Used by the Content Digest
    /// </summary>
    /// <returns>The major param string</returns>
    private string CreateMajorParamString()
    {
        ParamSFO sfo = ParamSFO?.ParamSFO
            ?? throw new InvalidDataException("The package is missing param.sfo.");

        string majorParamString = Constants.SFO_KEY_ATTRIBUTE + sfo[Constants.SFO_KEY_ATTRIBUTE];

        if (sfo[Constants.SFO_KEY_ATTRIBUTE2] is SFO.Models.ValueModel v)
        {
            majorParamString += Constants.SFO_KEY_ATTRIBUTE2 + v;
        }

        majorParamString += Constants.SFO_KEY_CATEGORY + sfo[Constants.SFO_KEY_CATEGORY];

        majorParamString += Constants.SFO_KEY_FORMAT + sfo[Constants.SFO_KEY_FORMAT];

        majorParamString += Constants.SFO_KEY_PUBTOOLVER + sfo[Constants.SFO_KEY_PUBTOOLVER];

        return majorParamString;
    }

    #endregion Private Methods

}
