using PKGEditorRemastered.GP4.Models;
using System;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Captured Destination and Local Paths for a Drop
/// </summary>
/// <param name="directory">Destination Directory Or Root</param>
/// <param name="paths">Dropped Local Paths</param>
public sealed class GP4BrowserDropEventArgs(DirectoryModel? directory, IReadOnlyList<string> paths) : EventArgs
{

    #region Properties

    /// <summary>
    /// Destination Directory, or Null for Image0
    /// </summary>
    public DirectoryModel? Directory { get; } = directory;

    /// <summary>
    /// Dropped Local File and Directory Paths
    /// </summary>
    public IReadOnlyList<string> Paths { get; } = paths;

    #endregion Properties

}
