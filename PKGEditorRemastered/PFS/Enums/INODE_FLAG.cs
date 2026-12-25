using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Defines Flags for Inode Attributes
/// </summary>
/// <remarks>
/// The enum values represent bit flags that can be combined to describe inode properties.
/// </remarks>
public enum INODE_FLAG : uint
{

    /// <summary>
    /// Compressed
    /// </summary>
    Compressed = Constants.HEX_1,

    /// <summary>
    /// Unknown 1
    /// </summary>
    Unknown1 = Constants.HEX_2,

    /// <summary>
    /// Unknown 2
    /// </summary>
    Unknown2 = Constants.HEX_4,

    /// <summary>
    /// Unknown 3
    /// </summary>
    Unknown3 = Constants.HEX_8,

    /// <summary>
    /// Read-Only
    /// </summary>
    Readonly = Constants.HEX_10,

    /// <summary>
    /// Unknown 4
    /// </summary>
    Unknown4 = 0x20,

    /// <summary>
    /// Unknown 5
    /// </summary>
    Unknown5 = 0x40,

    /// <summary>
    /// Unknown 6
    /// </summary>
    Unknown6 = 0x80,

    /// <summary>
    /// Unknown 7
    /// </summary>
    Unknown7 = 0x100,

    /// <summary>
    /// Unknown 8
    /// </summary>
    Unknown8 = Constants.HEX_200,

    /// <summary>
    /// Unknown 9
    /// </summary>
    Unknown9 = Constants.HEX_400,

    /// <summary>
    /// Unknown 10
    /// </summary>
    Unknown10 = 0x800,

    /// <summary>
    /// Unknown 11
    /// </summary>
    Unknown11 = Constants.HEX_1000,

    /// <summary>
    /// Unknown 12
    /// </summary>
    Unknown12 = Constants.HEX_2000,

    /// <summary>
    /// Unknown 13
    /// </summary>
    Unknown13 = 0x4000,

    /// <summary>
    /// Unknown 14
    /// </summary>
    Unknown14 = 0x8000,

    /// <summary>
    /// Unknown 15
    /// </summary>
    Unknown15 = Constants.HEX_10000,

    /// <summary>
    /// Internal
    /// </summary>
    Internal = 0x20000

}
