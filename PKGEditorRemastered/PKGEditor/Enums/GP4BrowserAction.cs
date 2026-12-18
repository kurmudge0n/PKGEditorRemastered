namespace PKGEditorRemastered.PKGEditor.Enums;

// TODO: Rename to GP4_BROWSER_ACTION when the API can change.
/// <summary>Action requested by the GP4 browser.</summary>
public enum GP4BrowserAction
{
    /// <summary>Add files to the current directory.</summary>
    AddFiles,

    /// <summary>Create a child directory.</summary>
    NewFolder,

    /// <summary>Delete the selected files.</summary>
    Delete,

    /// <summary>Import a directory into the current directory.</summary>
    ImportDirectory,

    /// <summary>Edit the target and source paths of the selected file.</summary>
    EditPaths,

    /// <summary>Rename the current non-root directory.</summary>
    RenameDirectory,

    /// <summary>Delete the current non-root directory.</summary>
    DeleteDirectory
}
