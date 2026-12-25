using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the IRO Tags That Identify the Theme Type of a PKG
/// </summary>
public enum IRO_TAG : int
{

    /// <summary>
    /// No IRO Tag
    /// </summary>
    None = 0,

    /// <summary>
    /// A SHAREfactory Theme
    /// </summary>
    SfTheme = Constants.HEX_1,

    /// <summary>
    /// A System Software Theme
    /// </summary>
    SsTheme = Constants.HEX_2

}
