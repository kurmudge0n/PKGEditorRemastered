using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Worker-produced browser snapshot and any nonfatal warning.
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
    /// Inner Header From The Same Detached Browser Snapshot
    /// </summary>
    public PFSHeaderModel? InnerHeader { get; } = innerHeader;

    /// <summary>
    /// Directories in hierarchy order, including image roots.
    /// </summary>
    /// <value>The directory rows.</value>
    public List<PFSBrowserDirectoryModel> Directories { get; } = directories;

    /// <summary>
    /// Nonfatal load warning, if any.
    /// </summary>
    /// <value>The warning message, or null when no warning occurred.</value>
    public string? Warning { get; } = warning;

    /// <summary>
    /// Expected error that prevented loading the image.
    /// </summary>
    public string? Error { get; } = error;

    #endregion Properties

}
