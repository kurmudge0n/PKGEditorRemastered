using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PKGEditor.Enums;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Reports an action and its captured target selection.</summary>
/// <param name="action">Requested Action</param>
/// <param name="directory">Target Directory Or Root</param>
/// <param name="selection">Selected Items</param>
public sealed class GP4BrowserActionEventArgs(
    GP4BrowserAction action,
    DirectoryModel? directory,
    IReadOnlyList<GP4BrowserItem> selection
) : EventArgs
{

    #region Properties

    /// <summary>Requested action.</summary>
    public GP4BrowserAction Action { get; } = action;

    /// <summary>Target directory, or null for Image0.</summary>
    public DirectoryModel? Directory { get; } = directory;

    /// <summary>Selected items when requested.</summary>
    public IReadOnlyList<GP4BrowserItem> Selection { get; } = selection;

    #endregion Properties

}
