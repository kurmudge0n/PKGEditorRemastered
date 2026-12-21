namespace PKGEditorRemastered.PKGEditor.Enums;

/// <summary>
/// Action Requested by the GP4 Browser
/// </summary>
public enum GP4_BROWSER_ACTION
{
    /// <summary>
    /// Add Files to the Current Directory
    /// </summary>
    AddFiles,

    /// <summary>
    /// Create a Child Directory
    /// </summary>
    NewFolder,

    /// <summary>
    /// Delete the Selected Files
    /// </summary>
    Delete,

    /// <summary>
    /// Import a Directory Into the Current Directory
    /// </summary>
    ImportDirectory,

    /// <summary>
    /// Edit the Target and Source Paths of the Selected File
    /// </summary>
    EditPaths,

    /// <summary>
    /// Rename the Current Non-Root Directory
    /// </summary>
    RenameDirectory,

    /// <summary>
    /// Delete the Current Non-Root Directory
    /// </summary>
    DeleteDirectory

}
