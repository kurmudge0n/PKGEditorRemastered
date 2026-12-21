using PKGEditorRemastered.PFS.Models;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Worker-Produced Browser Snapshot and Any Nonfatal Warning
/// </summary>
/// <param name="directories">Directories in hierarchy order.</param>
/// <param name="warning">Nonfatal load warning, if any.</param>
/// <param name="error">An expected error that prevented loading, if any.</param>
internal sealed class PFSBrowserResultModel(
    List<PFSBrowserDirectoryModel> directories,
    string? warning,
    string? error = null,
    PFSHeaderModel? innerHeader = null
)
{

    #region Properties

    /// <summary>
    /// Inner Header From the Same Detached Browser Snapshot
    /// </summary>
    public PFSHeaderModel? InnerHeader { get; } = innerHeader;

    /// <summary>
    /// Directories in Hierarchy Order, Including Image Roots
    /// </summary>
    /// <value>The directory rows.</value>
    public List<PFSBrowserDirectoryModel> Directories { get; } = directories;

    /// <summary>
    /// Nonfatal Load Warning, If Any
    /// </summary>
    /// <value>The warning message, or null when no warning occurred.</value>
    public string? Warning { get; } = warning;

    /// <summary>
    /// Expected Error That Prevented Loading the Image
    /// </summary>
    public string? Error { get; } = error;

    #endregion Properties

}
