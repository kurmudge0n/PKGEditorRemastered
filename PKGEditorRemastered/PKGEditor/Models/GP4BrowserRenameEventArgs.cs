namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>The caller validates and applies the rename synchronously, then sets Accepted.</summary>
/// <param name="item">Original Item</param>
/// <param name="proposedName">Proposed Basename</param>
public sealed class GP4BrowserRenameEventArgs(GP4BrowserItem item, string proposedName) : EventArgs
{

    #region Properties

    /// <summary>Original item and underlying caller-owned model.</summary>
    public GP4BrowserItem Item { get; } = item;

    /// <summary>Proposed target basename.</summary>
    public string ProposedName { get; } = proposedName;

    /// <summary>Set after validating and applying the rename.</summary>
    public bool Accepted { get; set; }

    /// <summary>Reason to display if rejected.</summary>
    public string? ErrorMessage { get; set; }

    #endregion Properties

}
