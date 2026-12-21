using Microsoft.Maui.Storage;
using System;
using System.IO;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Persists the Most Recently Used Input or Output Folder in User Preferences
/// </summary>
internal static class LastUsedPathPreference
{

    #region Constants

    /// <summary>
    /// Preference Key for the GP4 Build Output Path
    /// </summary>
    private const string GP4_OUTPUT_PATH_KEY = "GP4OutputPath";

    /// <summary>
    /// Preference Key Indicating Whether the GP4 Output Path Is a Folder
    /// </summary>
    private const string GP4_OUTPUT_IS_FOLDER_KEY = "GP4OutputIsFolder";

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Gets the Last-Used Folder When It Still Exists, or the Documents Folder Otherwise
    /// </summary>
    /// <param name="key">Workflow Preference Key</param>
    /// <returns>Existing Last-Used Folder</returns>
    public static string GetFolder(string key)
    {
        string? savedPath = Preferences.Default.Get(key, string.Empty);
        string? folder = null;

        if (!string.IsNullOrWhiteSpace(savedPath))
        {
            try
            {
                string fullPath = Path.GetFullPath(savedPath);

                if (Directory.Exists(fullPath))
                {
                    folder = fullPath;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
            {
                folder = null;
            }
        }

        if (folder is not null)
        {
            return folder;
        }

        return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }

    /// <summary>
    /// Stores the Containing Folder of a Selected or Entered input/output Path
    /// </summary>
    /// <param name="key">Workflow Preference Key</param>
    /// <param name="path">Selected Folder Or File Path</param>
    public static void Remember(string key, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        string? folder = GetExistingFolder(path.Trim());

        if (folder is not null)
        {
            Preferences.Default.Set(key, folder);
        }
    }

    /// <summary>
    /// Gets a Saved Output File When Its Parent Folder Still Exists
    /// </summary>
    /// <param name="key">Workflow Preference Key</param>
    /// <returns>Saved Output File Or Null</returns>
    public static string? GetOutputFile(string key)
    {
        string path = Preferences.Default.Get(key, string.Empty);

        return !string.IsNullOrWhiteSpace(path) && !Directory.Exists(path) && GetExistingFolder(path) is not null
            ? path
            : null;
    }

    /// <summary>
    /// Stores an Output File and Its Existing Parent Folder
    /// </summary>
    /// <param name="key">File Preference Key</param>
    /// <param name="folderKey">Folder Preference Key</param>
    /// <param name="path">Output File Path</param>
    public static void RememberOutputFile(string key, string folderKey, string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || Directory.Exists(path))
        {
            return;
        }

        string? folder = GetExistingFolder(path);

        if (folder is not null)
        {
            Preferences.Default.Set(key, Path.GetFullPath(path));

            Preferences.Default.Set(folderKey, folder);
        }
    }

    /// <summary>
    /// Gets the Saved GP4 Output Path When Its Folder Exists, or the Documents Folder Otherwise
    /// </summary>
    /// <returns>GP4 Output Folder Or File Path</returns>
    public static string GetGP4OutputPath()
    {
        string savedPath = Preferences.Default.Get(GP4_OUTPUT_PATH_KEY, string.Empty);
        bool isFolder = Preferences.Default.Get(GP4_OUTPUT_IS_FOLDER_KEY, true);

        string? existingFolder = isFolder
            ? Directory.Exists(savedPath) ? savedPath : null
            : GetExistingFolder(savedPath);

        return existingFolder is not null
            ? savedPath
            : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }

    /// <summary>
    /// Gets the Folder Containing the GP4 Output Path
    /// </summary>
    /// <returns>Existing Folder</returns>
    public static string GetGP4OutputFolder()
    {
        return GetExistingFolder(GetGP4OutputPath())
            ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
    }

    /// <summary>
    /// Stores a GP4 Output Folder or File Path When Its Containing Folder Exists
    /// </summary>
    /// <param name="path">Output Folder Or File Path</param>
    public static void RememberGP4OutputPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        string trimmedPath = path.Trim();
        string? folder = GetExistingFolder(trimmedPath);
        bool isFolder = Directory.Exists(trimmedPath) || !Path.HasExtension(trimmedPath);

        if (folder is not null && (!isFolder || Directory.Exists(trimmedPath)))
        {
            Preferences.Default.Set(GP4_OUTPUT_IS_FOLDER_KEY, isFolder);

            Preferences.Default.Set(GP4_OUTPUT_PATH_KEY, Path.GetFullPath(trimmedPath));
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Resolves a Path to an Existing Folder or Its Existing Parent Folder
    /// </summary>
    /// <param name="path">Folder Or File Path</param>
    /// <returns>Existing Folder, Or Null</returns>
    private static string? GetExistingFolder(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        try
        {
            string fullPath = Path.GetFullPath(path);

            if (Directory.Exists(fullPath))
            {
                return fullPath;
            }

            string? parent = Path.GetDirectoryName(fullPath);

            return parent is not null && Directory.Exists(parent)
                ? parent
                : null;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    #endregion Private Methods

}
