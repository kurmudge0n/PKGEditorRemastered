using PKGEditorRemastered.GP4.Models;
using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Cancelable Directory Navigation; Null Identifies Image0
/// </summary>
/// <param name="current">Current Directory Or Root</param>
/// <param name="proposed">Proposed Directory Or Root</param>
public sealed class GP4BrowserDirectoryChangingEventArgs(DirectoryModel? current, DirectoryModel? proposed) : EventArgs
{

    #region Properties

    /// <summary>
    /// Current Directory or Root
    /// </summary>
    public DirectoryModel? Current { get; } = current;

    /// <summary>
    /// Proposed Directory or Root
    /// </summary>
    public DirectoryModel? Proposed { get; } = proposed;

    /// <summary>
    /// Set to Reject Navigation
    /// </summary>
    public bool Cancel { get; set; }

    #endregion Properties

}
