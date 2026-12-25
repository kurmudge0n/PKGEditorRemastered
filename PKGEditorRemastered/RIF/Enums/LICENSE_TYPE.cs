using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.RIF.Enums;

/// <summary>
/// License Type
/// </summary>
public enum LICENSE_TYPE
{
    // Incomplete listing from psdevwiki

    /// <summary>
    /// KDS 1
    /// </summary>
    Kds1 = 0,

    /// <summary>
    /// KDS 2
    /// </summary>
    Kds2 = 1,

    /// <summary>
    /// KDS 3
    /// </summary>
    Kds3 = 2,

    /// <summary>
    /// Isolated 1
    /// </summary>
    Isolated1 = 0x101,

    /// <summary>
    /// Isolated 2
    /// </summary>
    Isolated2 = 0x302,

    /// <summary>
    /// Disc
    /// </summary>
    Disc = 0x102,

    /// <summary>
    /// Debug 0
    /// </summary>
    Debug0 = Constants.HEX_200,

    /// <summary>
    /// Debug 1
    /// </summary>
    Debug1 = 0x201,

    /// <summary>
    /// Debug 2
    /// </summary>
    Debug2 = 0x202,

    /// <summary>
    /// CEX
    /// </summary>
    Cex = 0x303,

    /// <summary>
    /// Unknown
    /// </summary>
    Unknown = 0x304,

    /// <summary>
    /// DEX
    /// </summary>
    Dex = 0x305

}
