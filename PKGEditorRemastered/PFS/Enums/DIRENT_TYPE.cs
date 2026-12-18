namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Describes the nature of the dirent
/// </summary>
public enum DIRENT_TYPE : int
{

    /// <summary>
    /// A regular file
    /// </summary>
    File = 2,

    /// <summary>
    /// A directory
    /// </summary>
    Directory = 3,

    /// <summary>
    /// The special "." file that points to the current dir
    /// </summary>
    Dot = 4,

    /// <summary>
    /// The special ".." file that points to the parent dir
    /// </summary>
    DotDot = 5
}
