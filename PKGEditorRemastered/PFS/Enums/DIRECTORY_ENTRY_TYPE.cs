using System.ComponentModel;

namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Describes the Nature of the Directory Entry
/// </summary>
public enum DIRECTORY_ENTRY_TYPE : int
{

    /// <summary>
    /// A File
    /// </summary>
    [Description("A file")]
    File = 2,

    /// <summary>
    /// A Directory
    /// </summary>
    [Description("A directory")]
    Directory = 3,

    /// <summary>
    /// The Special "." File That Points to the Current Dir
    /// </summary>
    [Description("Single dot (current directory)")]
    Dot = 4,

    /// <summary>
    /// The Special ".." File That Points to the Parent Dir
    /// </summary>
    [Description("Double dot (parent directory)")]
    DotDot = 5

}
