using System;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// General Digest
/// </summary>
[Flags]
public enum GENERAL_DIGEST : int
{

    /// <summary>
    /// Digest Meta Data
    /// </summary>
    DigestMetaData = 1 << 0, // Never set.

    /// <summary>
    /// Content Digest
    /// </summary>
    ContentDigest = 1 << 1,

    /// <summary>
    /// Game Digest
    /// </summary>
    GameDigest = 1 << 2,

    /// <summary>
    /// Header Digest
    /// </summary>
    HeaderDigest = 1 << 3,

    /// <summary>
    /// System Digest
    /// </summary>
    SystemDigest = 1 << 4,

    /// <summary>
    /// Major Param Digest
    /// </summary>
    MajorParamDigest = 1 << 5,

    /// <summary>
    /// Param Digest
    /// </summary>
    ParamDigest = 1 << 6,

    /// <summary>
    /// Playgo Digest
    /// </summary>
    PlaygoDigest = 1 << 7,

    /// <summary>
    /// Trophy Digest
    /// </summary>
    TrophyDigest = 1 << 8,

    /// <summary>
    /// Manual Digest
    /// </summary>
    ManualDigest = 1 << 9,

    /// <summary>
    /// Keymap Digest
    /// </summary>
    KeymapDigest = 1 << 10,

    /// <summary>
    /// Origin Digest
    /// </summary>
    OriginDigest = 1 << 11,

    /// <summary>
    /// Target Digest
    /// </summary>
    TargetDigest = 1 << 12,

    /// <summary>
    /// Origin Game Digest
    /// </summary>
    OriginGameDigest = 1 << 13,

    /// <summary>
    /// Target Game Digest
    /// </summary>
    TargetGameDigest = 1 << 14

}
