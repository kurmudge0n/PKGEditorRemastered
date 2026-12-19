using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.SFO.Enums;

/// <summary>
/// SFO Entry Type
/// </summary>
public enum SFO_ENTRY_TYPE : ushort
{

    /// <summary>
    /// UTF8 Special
    /// </summary>
    UTF8Special = Constants.HEX_4,

    /// <summary>
    /// UTF8
    /// </summary>
    UTF8 = 0x204,

    /// <summary>
    /// Integer
    /// </summary>
    Integer = 0x404

};
