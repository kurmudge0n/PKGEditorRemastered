using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The GENERAL_DIGESTS entry.
/// </summary>
public class GeneralDigestsEntry : Entry
{

    #region Fields

    /// <summary>
    /// Unk1
    /// </summary>
    public ushort unk1 = 0xD256;

    /// <summary>
    /// Type
    /// </summary>
    public ushort type = 0x100;

    /// <summary>
    /// Set Digests
    /// </summary>
    public GENERAL_DIGEST set_digests = 0;

    /// <summary>
    /// Digests
    /// </summary>
    public Dictionary<GENERAL_DIGEST, byte[]> Digests = new()
    {
        { GENERAL_DIGEST.ContentDigest, new byte[32] },
        { GENERAL_DIGEST.GameDigest, new byte[32] },
        { GENERAL_DIGEST.HeaderDigest, new byte[32] },
        { GENERAL_DIGEST.SystemDigest, new byte[32] },
        { GENERAL_DIGEST.MajorParamDigest, new byte[32] },
        { GENERAL_DIGEST.ParamDigest, new byte[32] },
        { GENERAL_DIGEST.PlaygoDigest, new byte[32] },
        { GENERAL_DIGEST.TrophyDigest, new byte[32] },
        { GENERAL_DIGEST.ManualDigest, new byte[32] },
        { GENERAL_DIGEST.KeymapDigest, new byte[32] },
        { GENERAL_DIGEST.OriginDigest, new byte[32] },
        { GENERAL_DIGEST.TargetDigest, new byte[32] },
        { GENERAL_DIGEST.OriginGameDigest, new byte[32] },
        { GENERAL_DIGEST.TargetGameDigest, new byte[32] },
    };

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Set
    /// </summary>
    /// <param name="flag">Flag</param>
    /// <param name="value">Value</param>
    public void Set(
        GENERAL_DIGEST flag,
        byte[] value
    )
    {
        Buffer.BlockCopy(value, 0, Digests[flag], 0, 32);

        set_digests |= flag;
    }

    #endregion Public Methods

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public override ENTRY_ID ID => ENTRY_ID.GeneralDigests;

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Length in bytes</value>
    public override uint Length => type == 0x100
        ? 0x180u
        : type == 0x101
            ? 0x1C0u
            : 0x1E0u;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Null because the entry has no name.</value>
    public override string? Name => null;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(
        Stream s
    )
    {
        s.WriteUInt16BE(unk1);
        s.WriteUInt16BE(type);

        s.Position += 24;

        s.WriteInt32BE((int)set_digests);
        s.Write(Digests[GENERAL_DIGEST.ContentDigest], 0, 32);
        s.Write(Digests[GENERAL_DIGEST.GameDigest], 0, 32);
        s.Write(Digests[GENERAL_DIGEST.HeaderDigest], 0, 32);
        s.Write(Digests[GENERAL_DIGEST.SystemDigest], 0, 32);
        s.Write(Digests[GENERAL_DIGEST.MajorParamDigest], 0, 32);
        s.Write(Digests[GENERAL_DIGEST.ParamDigest], 0, 32);

        if (type > 0x100)
        {
            s.Write(Digests[GENERAL_DIGEST.PlaygoDigest], 0, 32);
            s.Write(Digests[GENERAL_DIGEST.TrophyDigest], 0, 32);
            s.Write(Digests[GENERAL_DIGEST.ManualDigest], 0, 32);
            s.Write(Digests[GENERAL_DIGEST.KeymapDigest], 0, 32);
        }
        else
        {
            s.Position += 0xA0;
        }
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>General Digests Entry Result</returns>
    public static GeneralDigestsEntry Read(
        Stream s
    )
    {
        GeneralDigestsEntry retVal = new()
        {
            unk1 = s.ReadUInt16BE(),
            type = s.ReadUInt16BE()
        };

        s.Position += 24;

        retVal.set_digests = (GENERAL_DIGEST)s.ReadUInt32BE();

        for (
            GENERAL_DIGEST digest = GENERAL_DIGEST.ContentDigest;
            (int)digest < 1 << 15;
            digest = (GENERAL_DIGEST)((int)digest << 1)
        )
        {
            s.ReadExactly(retVal.Digests[digest]);
        }

        return retVal;
    }

    #endregion Public Methods

}
