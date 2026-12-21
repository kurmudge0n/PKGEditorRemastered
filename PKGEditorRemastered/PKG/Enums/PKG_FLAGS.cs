using PKGEditorRemastered.Helpers;
using System;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// PKG Flags
/// </summary>
[Flags]
public enum PKG_FLAGS : uint
{

    /// <summary>
    /// Unknown
    /// </summary>
    Unknown = 0x01,

    /// <summary>
    /// VER 1
    /// </summary>
    Ver1 = 0x01000000,

    /// <summary>
    /// VER 2
    /// </summary>
    Ver2 = 0x02000000,

    /// <summary>
    /// INTERNAL
    /// </summary>
    Internal = 0x40000000,

    /// <summary>
    /// FINALIZED
    /// </summary>
    Finalized = Constants.HEX_80000000

}
