using PKGEditorRemastered.Helpers;
using System;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the Content Flags That Describe the Nature of a PKG
/// </summary>
/// <remarks>
/// The enum values are bit flags that can be combined to describe package attributes.
/// </remarks>
[Flags]
public enum CONTENT_FLAGS : uint
{

    /// <summary>
    /// Marks the Package as the First Patch
    /// </summary>
    FirstPatch = 0x00100000,

    /// <summary>
    /// Marks the Package as a PatchGo Package
    /// </summary>
    PatchGo = 0x00200000,

    /// <summary>
    /// Marks the Package as a Remaster
    /// </summary>
    Remaster = 0x00400000,

    /// <summary>
    /// Marks the Package as a PlayStation Cloud Package
    /// </summary>
    PSCloud = 0x00800000,

    /// <summary>
    /// Marks the Package as a GD (Digital Game) / AC (Add-on Content) Package
    /// </summary>
    GDAC = 0x02000000,

    /// <summary>
    /// Marks the Package as a Non-Game Package
    /// </summary>
    NonGame = 0x04000000,

    /// <summary>
    /// Unknown Flag at Bit 0x08000000
    /// </summary>
    Unknown0x8000000 = 0x08000000, /* has data? */

    /// <summary>
    /// Marks the Package as a Subsequent Patch
    /// </summary>
    SubsequentPatch = Constants.HEX_40000000,

    /// <summary>
    /// Marks the Package as a Delta Patch
    /// </summary>
    DeltaPatch = 0x41000000,

    /// <summary>
    /// Marks the Package as a Cumulative Patch
    /// </summary>
    CumulativePatch = Constants.HEX_60000000

}
