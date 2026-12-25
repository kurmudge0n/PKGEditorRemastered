using PKGEditorRemastered.Helpers;
using System;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the Flags That Describe the State of a PKG
/// </summary>
/// <remarks>
/// The enum values are bit flags that can be combined to describe package state.
/// </remarks>
[Flags]
public enum PKG_FLAGS : uint
{

    /// <summary>
    /// An Unknown Flag
    /// </summary>
    Unknown = 0x01,

    /// <summary>
    /// Marks the Package as Version 1
    /// </summary>
    Version1 = 0x01000000,

    /// <summary>
    /// Marks the Package as Version 2
    /// </summary>
    Version2 = 0x02000000,

    /// <summary>
    /// Marks the Package as Internal
    /// </summary>
    Internal = Constants.HEX_40000000,

    /// <summary>
    /// Marks the Package as Finalized
    /// </summary>
    Finalized = Constants.HEX_80000000

}
