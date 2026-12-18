namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Cancelable list selection transition.</summary>
/// <param name="current">Current Selection</param>
/// <param name="proposed">Proposed Selection</param>
public sealed class GP4BrowserSelectionChangingEventArgs(
    IReadOnlyList<GP4BrowserItem> current,
    IReadOnlyList<GP4BrowserItem> proposed
) : EventArgs
{

    #region Properties

    /// <summary>Previously selected items.</summary>
    public IReadOnlyList<GP4BrowserItem> Current { get; } = current;

    /// <summary>Proposed selected items.</summary>
    public IReadOnlyList<GP4BrowserItem> Proposed { get; } = proposed;

    /// <summary>Set to reject the transition.</summary>
    public bool Cancel { get; set; }

    #endregion Properties

}
