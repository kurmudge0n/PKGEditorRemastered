using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.RIF.Enums;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.RIF;

/// <summary>
/// License DAT
/// </summary>
public class LicenseDAT : Entry
{

    #region Constructors

    /// <summary>
    /// License DAT
    /// </summary>
    public LicenseDAT()
    {
    }

    /// <summary>
    /// Constructs a Signed Debug license.dat
    /// </summary>
    [SetsRequiredMembers]
    public LicenseDAT(
        string contentID,
        CONTENT_TYPE contentType,
        byte[]? entitlementKey = null
    )
    {
        this.ContentId = contentID;

        ContentType = contentType;

        SecretIv = new byte[16];

        Secret = new byte[144];

        byte[] contentId = new byte[48];

        Buffer.BlockCopy(Encoding.ASCII.GetBytes(contentID), 0, contentId, 0, 36);

        byte[] tmp = SHA256.HashData(contentId);

        Buffer.BlockCopy(tmp, 0, SecretIv, 0, 16);
        Buffer.BlockCopy(tmp, 16, Secret, 0, 16);

        if (entitlementKey is not null && entitlementKey.Length == 16)
        {
            Buffer.BlockCopy(entitlementKey, 0, Secret, 0x70, 16);
        }

        if (ContentType == CONTENT_TYPE.GD)
        {
            SkuFlag = 3; // this is needed according to ShellCore
        }

        EncryptSecretWithDebugKey();
        Sign();
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Version
    /// </summary>
    public short Version = 1;

    /// <summary>
    /// Unknown
    /// </summary>
    public short Unknown = -1;

    /// <summary>
    /// PSN Account ID
    /// </summary>
    public ulong PsnAccountId = 0;

    /// <summary>
    /// Start Time
    /// </summary>
    public long StartTime = 1364222275L;

    /// <summary>
    /// End Time
    /// </summary>
    public long EndTime = long.MaxValue;

    /// <summary>
    /// Content ID
    /// </summary>
    public required string ContentId;

    /// <summary>
    /// License Type
    /// </summary>
    public LICENSE_TYPE LicenseType = LICENSE_TYPE.Debug0;

    /// <summary>
    /// DRM Type
    /// </summary>
    public DRM_TYPE DrmType = DRM_TYPE.PS4;

    /// <summary>
    /// Content Type
    /// </summary>
    public CONTENT_TYPE ContentType = CONTENT_TYPE.AC;

    /// <summary>
    /// Sku Flag
    /// </summary>
    public short SkuFlag = 0;

    /// <summary>
    /// Flags
    /// </summary>
    public int Flags = 0;

    /// <summary>
    /// Unk 5 C
    /// </summary>
    public int Unk_5C = 0;

    /// <summary>
    /// Unk 60
    /// </summary>
    public int Unk_60 = 0;

    /// <summary>
    /// Unk 64
    /// </summary>
    public int Unk_64 = 1;

    /// <summary>
    /// Unk Flag
    /// </summary>
    public int Unk_Flag = 0;

    /// <summary>
    /// Disc Key
    /// </summary>
    public byte[] DiscKey = new byte[32];

    /// <summary>
    /// Secret IV
    /// </summary>
    public required byte[] SecretIv;

    /// <summary>
    /// Secret
    /// </summary>
    public required byte[] Secret;

    /// <summary>
    /// Signature
    /// </summary>
    public byte[] Signature = new byte[256];

    #endregion Fields

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public override ENTRY_ID ID => ENTRY_ID.LicenseDAT;

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Length in bytes</value>
    public override uint Length => Constants.HEX_400;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Null because the license is not saved with a name in the PKG.</value>
    public override string? Name => null;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Decrypt Secret with Debug Key
    /// </summary>
    public void DecryptSecretWithDebugKey()
    {
        _ = Utilities.AESDecrypt(Secret, Secret, Secret.Length, Keys.RIFDebugKey, SecretIv);
    }

    /// <summary>
    /// Encrypt Secret with Debug Key
    /// </summary>
    public void EncryptSecretWithDebugKey()
    {
        _ = Utilities.AESEncrypt(Secret, Secret, Secret.Length, Keys.RIFDebugKey, SecretIv);
    }

    /// <summary>
    /// Sign
    /// </summary>
    public void Sign()
    {
        using MemoryStream ms = new();

        new LicenseDatWriter(ms).Write(this);

        byte[] hash = Utilities.ComputeSHA256Hash(ms, 0, 0x300);

        Signature = Utilities.SignSHA256HashWithRSA2048(hash, RSAKeysetDebugRIF.Parameters);
    }

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        new LicenseDatWriter(s).Write(this);
    }

    #endregion Public Methods

}
