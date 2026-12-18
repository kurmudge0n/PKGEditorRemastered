namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Reports the selected list items.</summary>
/// <param name="items">Selected Items</param>
public sealed class GP4BrowserSelectionChangedEventArgs(IReadOnlyList<GP4BrowserItem> items) : EventArgs
{

    #region Properties

    /// <summary>Selected items.</summary>
    public IReadOnlyList<GP4BrowserItem> Items { get; } = items;

    #endregion Properties

}
