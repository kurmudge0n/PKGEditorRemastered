using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PKGEditor.Enums;
using System;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Reports an Action and Its Captured Target Selection
/// </summary>
/// <param name="action">Requested Action</param>
/// <param name="directory">Target Directory Or Root</param>
/// <param name="selection">Selected Items</param>
public sealed class GP4BrowserActionEventArgs(
    GP4_BROWSER_ACTION action,
    DirectoryModel? directory,
    IReadOnlyList<GP4BrowserItem> selection
) : EventArgs
{

    #region Properties

    /// <summary>
    /// Requested Action
    /// </summary>
    public GP4_BROWSER_ACTION Action { get; } = action;

    /// <summary>
    /// Target Directory, or Null for Image0
    /// </summary>
    public DirectoryModel? Directory { get; } = directory;

    /// <summary>
    /// Selected Items When Requested
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> Selection { get; } = selection;

    #endregion Properties

}
