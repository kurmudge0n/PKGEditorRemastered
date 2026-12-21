using System;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Content Flags
/// </summary>
[Flags]
public enum CONTENT_FLAGS : uint
{

    /// <summary>
    /// FIRST PATCH
    /// </summary>
    FirstPatch = 0x00100000,

    /// <summary>
    /// PATCHGO
    /// </summary>
    Patchgo = 0x00200000,

    /// <summary>
    /// REMASTER
    /// </summary>
    Remaster = 0x00400000,

    /// <summary>
    /// PS CLOUD
    /// </summary>
    PsCloud = 0x00800000,

    /// <summary>
    /// GD AC
    /// </summary>
    GDAC = 0x02000000,

    /// <summary>
    /// NON GAME
    /// </summary>
    NonGame = 0x04000000,

    /// <summary>
    /// Unk X8000000
    /// </summary>
    UnkX8000000 = 0x08000000, /* has data? */

    /// <summary>
    /// SUBSEQUENT PATCH
    /// </summary>
    SubsequentPatch = 0x40000000,

    /// <summary>
    /// DELTA PATCH
    /// </summary>
    DeltaPatch = 0x41000000,

    /// <summary>
    /// CUMULATIVE PATCH
    /// </summary>
    CumulativePatch = 0x60000000

}
