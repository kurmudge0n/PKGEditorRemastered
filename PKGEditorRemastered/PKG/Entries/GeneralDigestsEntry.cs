using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using System;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The GENERAL_DIGESTS Entry
/// </summary>
public class GeneralDigestsEntry : Entry
{

    #region Fields

    /// <summary>
    /// Unk1
    /// </summary>
    public ushort Unk1 = 0xD256;

    /// <summary>
    /// Type
    /// </summary>
    public ushort Type = 0x100;

    /// <summary>
    /// Set Digests
    /// </summary>
    public GENERAL_DIGEST SetDigests = 0;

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
    public void Set(GENERAL_DIGEST flag, byte[] value)
    {
        Buffer.BlockCopy(value, 0, Digests[flag], 0, 32);

        SetDigests |= flag;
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
    public override uint Length => Type == 0x100
        ? 0x180u
        : Type == 0x101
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
    /// <param name="stream">S</param>
    public override void Write(Stream stream)
    {
        stream.WriteUnsignedInt(Unk1, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG);
        stream.WriteUnsignedInt(Type, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG);

        stream.Position += 24;

        stream.WriteUnsignedInt((uint)SetDigests, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        stream.Write(Digests[GENERAL_DIGEST.ContentDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.GameDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.HeaderDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.SystemDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.MajorParamDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.ParamDigest], 0, 32);

        if (Type > 0x100)
        {
            stream.Write(Digests[GENERAL_DIGEST.PlaygoDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.TrophyDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.ManualDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.KeymapDigest], 0, 32);
        }
        else
        {
            stream.Position += 0xA0;
        }
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>General Digests Entry Result</returns>
    public static GeneralDigestsEntry Read(Stream s)
    {
        GeneralDigestsEntry retVal = new()
        {
            Unk1 = s.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG),
            Type = s.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG)
        };

        s.Position += 24;

        retVal.SetDigests = (GENERAL_DIGEST)s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);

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
