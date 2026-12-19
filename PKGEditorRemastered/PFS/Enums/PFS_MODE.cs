using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// PFS Mode
/// </summary>
public enum PFS_MODE : ushort
{

    /// <summary>
    /// None
    /// </summary>
    None = 0,

    /// <summary>
    /// Signed
    /// </summary>
    Signed = 0x1,

    /// <summary>
    /// Is64 Bit
    /// </summary>
    Is64Bit = Constants.HEX_2,

    /// <summary>
    /// Encrypted
    /// </summary>
    Encrypted = Constants.HEX_4,

    /// <summary>
    /// Unknown Flag Always Set
    /// </summary>
    UnknownFlagAlwaysSet = Constants.HEX_8

}
