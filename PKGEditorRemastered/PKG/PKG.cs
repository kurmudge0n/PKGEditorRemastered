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
/// PKG
/// </summary>
public class PKG
{
    // 0x0 - 0x5A0

    /// <summary>
    /// Header
    /// </summary>
    public HeaderModel Header;

    // 0xFE0 - 0xFFF

    /// <summary>
    /// Header Digest
    /// </summary>
    public required byte[] HeaderDigest;

    // 0x1000 - 0x10FF

    /// <summary>
    /// Header Signature
    /// </summary>
    public required byte[] HeaderSignature;

    // 0x2000 - 0x27FF

    /// <summary>
    /// Entry Keys
    /// </summary>
    public KeysEntry? EntryKeys;

    // 0x2800 - 0x28FF

    /// <summary>
    /// Image Key
    /// </summary>
    public GenericEntry? ImageKey;

    // 0x2900 - 0x2A7F

    /// <summary>
    /// General Digests
    /// </summary>
    public GeneralDigestsEntry? GeneralDigests;

    // 0x2A80 - 0x2xxx

    /// <summary>
    /// Metas
    /// </summary>
    public required MetasEntry Metas;

    // variable...

    /// <summary>
    /// Digests
    /// </summary>
    public GenericEntry? Digests;

    /// <summary>
    /// Entry Names
    /// </summary>
    public NameTableEntry? EntryNames;

    /// <summary>
    /// License DAT
    /// </summary>
    public RIF.LicenseDat? LicenseDat;

    /// <summary>
    /// License Info
    /// </summary>
    public GenericEntry? LicenseInfo;

    /// <summary>
    /// Param SFO
    /// </summary>
    public SFOEntry? ParamSFO;

    /// <summary>
    /// Ps Reserved DAT
    /// </summary>
    public GenericEntry? PsReservedDat;

    /// <summary>
    /// Chunk DAT
    /// </summary>
    public PlayGo.ChunkDat? ChunkDat;

    /// <summary>
    /// Chunk SHA
    /// </summary>
    public GenericEntry? ChunkSha;

    /// <summary>
    /// Chunk XML
    /// </summary>
    public GenericEntry? ChunkXml;

    /// <summary>
    /// Entries
    /// </summary>
    public List<Entry>? Entries;

    #region Constants

    /// <summary>
    /// PKG FLAG FINALIZED
    /// </summary>
    public const uint PKG_FLAG_FINALIZED = 1u << 31;

    /// <summary>
    /// PKG PFS FLAG NESTED IMAGE
    /// </summary>
    public const ulong PKG_PFS_FLAG_NESTED_IMAGE = 0x8000000000000000UL;

    /// <summary>
    /// PKG TABLE ENTRY SIZE
    /// </summary>
    public const int PKG_TABLE_ENTRY_SIZE = 0x20;

    /// <summary>
    /// PKG ENTRY KEYSET SIZE
    /// </summary>
    public const int PKG_ENTRY_KEYSET_SIZE = 0x20;

    /// <summary>
    /// HASH SIZE
    /// </summary>
    public const int HASH_SIZE = 0x20;

    /// <summary>
    /// PKG ENTRY NAME PARAM SFO
    /// </summary>
    public readonly string PKG_ENTRY_NAME_PARAM_SFO = ENTRY_ID.ParamSFO.GetDescription();

    /// <summary>
    /// PKG ENTRY NAME SHAREPARAM JSON
    /// </summary>
    public readonly string PKG_ENTRY_NAME_SHAREPARAM_JSON = ENTRY_ID.ShareParamJSON.GetDescription();

    /// <summary>
    /// PKG SC ENTRY ID START
    /// </summary>
    public const uint PKG_SC_ENTRY_ID_START = (uint)ENTRY_ID.LicenseDAT;

    /// <summary>
    /// PKG MAX ENTRY KEYS
    /// </summary>
    public const int PKG_MAX_ENTRY_KEYS = 7;

    /// <summary>
    /// PKG CONTENT ID HASH SIZE
    /// </summary>
    public const int PKG_CONTENT_ID_HASH_SIZE = HASH_SIZE;

    /// <summary>
    /// PKG ENTRY KEYS XHASHES SIZE
    /// </summary>
    public const int PKG_ENTRY_KEYS_XHASHES_SIZE = PKG_MAX_ENTRY_KEYS * HASH_SIZE;

    /// <summary>
    /// PKG PASSCODE KEY SIZE
    /// </summary>
    public const int PKG_PASSCODE_KEY_SIZE = 0x100;

    /// <summary>
    /// PKG IMAGE KEY SIZE
    /// </summary>
    public const int PKG_IMAGE_KEY_SIZE = 0x100;

    /// <summary>
    /// PKG ENTRY KEY SIZE
    /// </summary>
    public const int PKG_ENTRY_KEY_SIZE = 0x100;

    /// <summary>
    /// PKG PLAYGO CHUNK HASH TABLE OFFSET
    /// </summary>
    public const int PKG_PLAYGO_CHUNK_HASH_TABLE_OFFSET = 0x40;

    /// <summary>
    /// PKG PLAYGO CHUNK HASH SIZE
    /// </summary>
    public const int PKG_PLAYGO_CHUNK_HASH_SIZE = Constants.HEX_4;

    /// <summary>
    /// PKG PLAYGO PFS CHUNK SIZE
    /// </summary>
    public const int PKG_PLAYGO_PFS_CHUNK_SIZE = Constants.HEX_10000;

    /// <summary>
    /// PKG SHAREPARAM FILE VERSION MAJOR
    /// </summary>
    public const int PKG_SHAREPARAM_FILE_VERSION_MAJOR = 1;

    /// <summary>
    /// PKG SHAREPARAM FILE VERSION MINOR
    /// </summary>
    public const int PKG_SHAREPARAM_FILE_VERSION_MINOR = 10;

    /// <summary>
    /// PKG CONTENT ID SIZE
    /// </summary>
    public const int PKG_CONTENT_ID_SIZE = Constants.HEX_30;

    /// <summary>
    /// PKG HEADER SIZE
    /// </summary>
    public const int PKG_HEADER_SIZE = 0x5A0;

    /// <summary>
    /// PKG ENTRY KEYSET ENC SIZE
    /// </summary>
    public const int PKG_ENTRY_KEYSET_ENC_SIZE = 0x100;

    #endregion Constants

    /// <summary>
    /// Decrypt EKPFS for Fake PKG
    /// </summary>
    /// <returns>EKPFS Key Or <see langword="null"/> On Failure</returns>
    public byte[]? GetEKPFS()
    {
        try
        {
            KeysEntry entryKeys = EntryKeys ?? throw new InvalidDataException("The package is missing entry keys.");
            byte[] dk3 = Utilities.RSA2048Decrypt(entryKeys.Keys[3].Key, RSAKeysetPKGDerivedKey3.Parameters);
            GenericEntry imageKey = ImageKey ?? throw new InvalidDataException("The package is missing its image key.");
            byte[] iv_key = SHA256.HashData([.. imageKey.Metadata.GetBytes(), .. dk3]);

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
    /// <param name="passcode"></param>
    /// <returns>True if the passcode is correct</returns>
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
    /// Check Derived Key
    /// </summary>
    /// <param name="dk">Dk</param>
    /// <param name="index">Index</param>
    /// <returns>Boolean Result</returns>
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
    /// Check EKPFS
    /// </summary>
    /// <param name="dk1">Dk1</param>
    /// <returns>Boolean Result</returns>
    public bool CheckEKPFS(byte[] dk1)
    {
        return CheckDerivedKey(dk1, 1);
    }

    /// <summary>
    /// Create Major Param String
    /// </summary>
    /// <returns>String Result</returns>
    private string CreateMajorParamString()
    {
        ParamSFO sfo = ParamSFO?.ParamSFO
            ?? throw new InvalidDataException("The package is missing param.sfo.");

        string majorParamString = "ATTRIBUTE" + sfo["ATTRIBUTE"];

        if (sfo["ATTRIBUTE2"] is SFO.Models.ValueModel v)
        {
            majorParamString += "ATTRIBUTE2" + v;
        }

        majorParamString += "CATEGORY" + sfo["CATEGORY"];

        majorParamString += "FORMAT" + sfo["FORMAT"];

        majorParamString += "PUBTOOLVER" + sfo["PUBTOOLVER"];

        return majorParamString;
    }

    /// <summary>
    /// Compute Content Digest
    /// </summary>
    /// <returns>Byte[] Result</returns>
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
    /// Compute Header Digest
    /// </summary>
    /// <returns>Byte[] Result</returns>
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
    /// Compute Major Param Digest
    /// </summary>
    /// <returns>Byte[] Result</returns>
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
}
