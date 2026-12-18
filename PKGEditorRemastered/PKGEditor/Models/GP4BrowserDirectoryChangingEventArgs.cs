using PKGEditorRemastered.GP4.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Cancelable directory navigation; null identifies Image0.</summary>
/// <param name="current">Current Directory Or Root</param>
/// <param name="proposed">Proposed Directory Or Root</param>
public sealed class GP4BrowserDirectoryChangingEventArgs(DirectoryModel? current, DirectoryModel? proposed) : EventArgs
{

    #region Properties

    /// <summary>Current directory or root.</summary>
    public DirectoryModel? Current { get; } = current;

    /// <summary>Proposed directory or root.</summary>
    public DirectoryModel? Proposed { get; } = proposed;

    /// <summary>Set to reject navigation.</summary>
    public bool Cancel { get; set; }

    #endregion Properties

}
