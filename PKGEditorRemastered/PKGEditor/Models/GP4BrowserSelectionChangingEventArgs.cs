using System;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Cancelable List Selection Transition
/// </summary>
/// <param name="current">Current Selection</param>
/// <param name="proposed">Proposed Selection</param>
public sealed class GP4BrowserSelectionChangingEventArgs(
    IReadOnlyList<GP4BrowserItem> current,
    IReadOnlyList<GP4BrowserItem> proposed
) : EventArgs
{

    #region Properties

    /// <summary>
    /// Previously Selected Items
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> Current { get; } = current;

    /// <summary>
    /// Proposed Selected Items
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> Proposed { get; } = proposed;

    /// <summary>
    /// Set to Reject the Transition
    /// </summary>
    public bool Cancel { get; set; }

    #endregion Properties

}
