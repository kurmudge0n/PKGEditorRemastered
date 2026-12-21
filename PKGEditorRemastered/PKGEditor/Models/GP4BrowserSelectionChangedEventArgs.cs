using System;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Reports the Selected List Items
/// </summary>
/// <param name="items">Selected Items</param>
public sealed class GP4BrowserSelectionChangedEventArgs(IReadOnlyList<GP4BrowserItem> items) : EventArgs
{

    #region Properties

    /// <summary>
    /// Selected Items
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> Items { get; } = items;

    #endregion Properties

}
