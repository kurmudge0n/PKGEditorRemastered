using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using System;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a General Digests Entry That Stores the Package's General Digests
/// </summary>
public class GeneralDigestsEntry : Entry
{

    #region Fields

    /// <summary>
    /// Unknown 16-Bit Field, Usually 0xD256
    /// </summary>
    public ushort Unknown1 = 0xD256;

    /// <summary>
    /// Entry Type (0x100, 0x101, or 0x102)
    /// </summary>
    public ushort Type = Constants.HEX_100;

    /// <summary>
    /// Bitmask of the Digests That Are Set
    /// </summary>
    public GENERAL_DIGEST SetDigests = GENERAL_DIGEST.None;

    /// <summary>
    /// Digest Values Indexed by Digest Type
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

    #region Properties

    /// <summary>
    /// The Identifier of the General Digests Entry
    /// </summary>
    public override ENTRY_ID ID => ENTRY_ID.GeneralDigests;

    /// <summary>
    /// Length of the General Digests Entry, Which Varies Based on the <see cref="Type"/>
    /// </summary>
    public override uint Length => Type == Constants.HEX_100
        ? 0x180u
        : Type == Constants.HEX_101
            ? 0x1C0u
            : 0x1E0u;

    /// <summary>
    /// The Name of the General Digests Entry
    /// </summary>
    public override string? Name => null;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Sets the Value of a Digest and Marks It as Set
    /// </summary>
    /// <param name="flag">Digest Flag</param>
    /// <param name="value">Digest Value</param>
    public void SetDigestValue(GENERAL_DIGEST flag, byte[] value)
    {
        Buffer.BlockCopy(value, 0, Digests[flag], 0, 32);

        // Mark the digest as set.
        SetDigests |= flag;
    }

    /// <summary>
    /// Writes the Entry To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        // Write the header fields.
        stream.WriteUnsignedInt(Unknown1, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG);
        stream.WriteUnsignedInt(Type, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG);

        // Skip 24 bytes for the reserved fields.
        stream.Position += 24;

        // Write the set digests bitmask and the digest values.
        stream.WriteUnsignedInt((uint)SetDigests, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        stream.Write(Digests[GENERAL_DIGEST.ContentDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.GameDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.HeaderDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.SystemDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.MajorParamDigest], 0, 32);
        stream.Write(Digests[GENERAL_DIGEST.ParamDigest], 0, 32);

        // Write the additional digests for types greater than 0x100, such as PlaygoDigest, TrophyDigest,
        // ManualDigest, and KeymapDigest.
        if (Type > Constants.HEX_100)
        {
            stream.Write(Digests[GENERAL_DIGEST.PlaygoDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.TrophyDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.ManualDigest], 0, 32);
            stream.Write(Digests[GENERAL_DIGEST.KeymapDigest], 0, 32);
        }
        else
        {
            // Set the stream position to skip the unused digest fields for types 0x100 and 0x101.
            stream.Position += 0xA0;
        }
    }

    /// <summary>
    /// Reads a General Digests Entry From a Stream
    /// </summary>
    /// <param name="stream">Source Stream</param>
    /// <returns>The read general digests entry</returns>
    public static GeneralDigestsEntry Read(Stream stream)
    {
        GeneralDigestsEntry retVal = new() {
            Unknown1 = stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG),
            Type = stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.BIG)
        };

        // Skip 24 bytes for the reserved fields.
        stream.Position += 24;

        // Read the set digests bitmask.
        retVal.SetDigests = (GENERAL_DIGEST)stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);

        // Read the digest values based on the set digests bitmask.
        for (
            GENERAL_DIGEST digest = GENERAL_DIGEST.ContentDigest;
            (int)digest < 1 << 15;
            digest = (GENERAL_DIGEST)((int)digest << 1)
        )
        {
            stream.ReadExactly(retVal.Digests[digest]);
        }

        return retVal;
    }

    #endregion Public Methods

}
