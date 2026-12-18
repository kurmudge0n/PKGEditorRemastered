using PKGEditorRemastered.GP4.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Captured destination and local paths for a drop.</summary>
/// <param name="directory">Destination Directory Or Root</param>
/// <param name="paths">Dropped Local Paths</param>
public sealed class GP4BrowserDropEventArgs(DirectoryModel? directory, IReadOnlyList<string> paths) : EventArgs
{

    #region Properties

    /// <summary>Destination directory, or null for Image0.</summary>
    public DirectoryModel? Directory { get; } = directory;

    /// <summary>Dropped local file and directory paths.</summary>
    public IReadOnlyList<string> Paths { get; } = paths;

    #endregion Properties

}
