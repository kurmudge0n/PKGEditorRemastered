using PKGEditorRemastered.GP4.Models;
using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Reports Navigation to a Directory or Image0
/// </summary>
/// <param name="directory">Current Directory Or Root</param>
public sealed class GP4BrowserDirectoryChangedEventArgs(DirectoryModel? directory) : EventArgs
{

    #region Properties

    /// <summary>
    /// Current Directory, or Null for Image0
    /// </summary>
    public DirectoryModel? Directory { get; } = directory;

    #endregion Properties

}
