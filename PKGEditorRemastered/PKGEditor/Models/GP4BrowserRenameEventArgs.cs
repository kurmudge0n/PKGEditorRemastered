using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// The Caller Validates and Applies the Rename Synchronously, Then Sets Accepted
/// </summary>
/// <param name="item">Original Item</param>
/// <param name="proposedName">Proposed Basename</param>
public sealed class GP4BrowserRenameEventArgs(GP4BrowserItem item, string proposedName) : EventArgs
{

    #region Properties

    /// <summary>
    /// Original Item and Underlying Caller-Owned Model
    /// </summary>
    public GP4BrowserItem Item { get; } = item;

    /// <summary>
    /// Proposed Target Basename
    /// </summary>
    public string ProposedName { get; } = proposedName;

    /// <summary>
    /// Set After Validating and Applying the Rename
    /// </summary>
    public bool Accepted { get; set; }

    /// <summary>
    /// Reason to Display If Rejected
    /// </summary>
    public string? ErrorMessage { get; set; }

    #endregion Properties

}
