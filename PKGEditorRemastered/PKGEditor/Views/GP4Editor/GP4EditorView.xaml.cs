using Microsoft.Maui.Controls;
using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Edits a Caller-Owned GP4 Project
/// </summary>
/// <remarks>
/// The caller owns persistence and save prompts.
/// </remarks>
public partial class GP4EditorView : ContentView
{

    #region Fields

    /// <summary>
    /// Caller-Owned Project
    /// </summary>
    private GP4Project? _project;

    /// <summary>
    /// Directory Used to Resolve Relative Source Paths
    /// </summary>
    private string _projectDirectory = string.Empty;

    /// <summary>
    /// Available Directory Choices Including the Root
    /// </summary>
    private readonly List<DirectoryModel?> _directories = [];

    /// <summary>
    /// Selected Directory or Root
    /// </summary>
    private DirectoryModel? _directory;

    /// <summary>
    /// Selected File
    /// </summary>
    private GP4FileModel? _file;

    /// <summary>
    /// Whether Programmatic Updates Suppress Event Handlers
    /// </summary>
    private bool _changing = true;

    /// <summary>
    /// Generation of the Loaded Project
    /// </summary>
    private int _loadVersion;

    /// <summary>
    /// Whether Source Enumeration Is in Progress
    /// </summary>
    private bool _importBusy;

    /// <summary>
    /// Whether a Browser Selection Is Being Validated
    /// </summary>
    private bool _browserChanging;

    /// <summary>
    /// Applied Package Type Selection
    /// </summary>
    private int _typeIndex;

    /// <summary>
    /// Applied Creation Date Mode
    /// </summary>
    private int _creationMode;

    /// <summary>
    /// Applied Content ID
    /// </summary>
    private string _content = string.Empty;

    /// <summary>
    /// Applied Passcode
    /// </summary>
    private string _passcode = string.Empty;

    /// <summary>
    /// Applied Entitlement Key
    /// </summary>
    private string _entitlement = string.Empty;

    /// <summary>
    /// Applied Volume Timestamp
    /// </summary>
    private string _volume = string.Empty;

    /// <summary>
    /// Applied Fixed Creation Timestamp
    /// </summary>
    private string _creation = string.Empty;

    /// <summary>
    /// Whether an Action Dialog Is Open
    /// </summary>
    private bool _dialogBusy;

    #endregion Fields

    #region Events

    /// <summary>
    /// Raised for Draft Edits and Committed Project Changes, but Not When Loading or Changing Selection
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Notifies the Document When Source Import Starts or Finishes
    /// </summary>
    public event EventHandler? BusyChanged;

    #endregion Events

    #region Properties

    /// <summary>
    /// Whether a Source Import Is Processing
    /// </summary>
    public bool IsBusy => _importBusy || _dialogBusy;

    /// <summary>
    /// Number of Project Directories, Excluding the Synthetic Root
    /// </summary>
    public int DirectoryCount => _project is null ? 0 : CountDirectories(_project.RootDirectory);

    /// <summary>
    /// Number of Project Files
    /// </summary>
    public int FileCount => _project?.Files.Files.Count ?? 0;

    /// <summary>
    /// Gets Whether Controls Contain Edits Not yet Applied to the Project
    /// </summary>
    /// <value>Whether Staged Changes Exist</value>
    public bool HasPendingChanges
    {
        get
        {
            return _project is not null
                && (
                    TypePicker.SelectedIndex != _typeIndex || CreationModePicker.SelectedIndex != _creationMode
                    || Text(ContentEntry) != _content || Text(PasscodeEntry) != _passcode
                    || Text(EntitlementEntry) != _entitlement || Text(VolumeEntry) != _volume
                    || Text(CreationEntry) != _creation
                );
        }
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes a GP4 Editor
    /// </summary>
    /// <remarks>
    /// Call <see cref="Load"/> before editing.
    /// </remarks>
    public GP4EditorView()
    {
        InitializeComponent();

        TreeWidthSlider.ValueChanged += OnTreeWidthChanged;

        ProjectBrowser.DirectoryChanging += OnBrowserDirectoryChanging;

        ProjectBrowser.DirectoryChanged += OnBrowserDirectoryChanged;

        ProjectBrowser.SelectionChanging += OnBrowserSelectionChanging;

        ProjectBrowser.SelectionChanged += OnBrowserSelectionChanged;

        ProjectBrowser.ActionRequested += OnBrowserActionRequested;

        ProjectBrowser.RenameRequested += OnBrowserRenameRequested;

        ProjectBrowser.PathsDroppedAsync += OnBrowserPathsDroppedAsync;

        TypePicker.ItemsSource = new List<string>
        {
            "Game package", "Additional content", "Additional content without data"
        };

        CreationModePicker.ItemsSource = new List<string>
        {
            "Build date", "Build date and time", "Fixed date", "Fixed date and time"
        };
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Loads a Project Without Modifying It or Raising <see cref="Changed"/>
    /// </summary>
    /// <param name="project">Caller-Owned Project</param>
    /// <param name="projectPath">GP4 Project Path</param>
    public void Load(GP4Project project, string projectPath)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentException.ThrowIfNullOrWhiteSpace(projectPath);

        _loadVersion++;

        _project = project;

        _projectDirectory = Path.GetDirectoryName(Path.GetFullPath(projectPath)) ?? string.Empty;

        _directory = null;

        _file = null;

        _changing = true;

        TypePicker.SelectedIndex = project.Volume.VolumeType switch
        {
            "pkg_ps4_app" => 0,
            "pkg_ps4_ac_data" => 1,
            "pkg_ps4_ac_nodata" => 2,
            _ => -1
        };

        VolumeTypeEntry.Text = project.Volume.VolumeType ?? string.Empty;

        ContentEntry.Text = project.Volume.Package.ContentID ?? string.Empty;

        PasscodeEntry.Text = project.Volume.Package.Passcode ?? string.Empty;

        EntitlementEntry.Text = project.Volume.Package.EntitlementKey ?? string.Empty;

        VolumeEntry.Text = project.Volume.VolumeTimestamp ?? string.Empty;

        string? creation = project.Volume.Package.CreationDate;

        CreationModePicker.SelectedIndex = creation switch
        {
            null => 0,
            "actual_datetime" => 1,
            _ when creation.Contains(' ') => 3,
            _ => 2
        };

        CreationEntry.Text = creation is null or "actual_datetime" ? string.Empty : creation;

        EditorPanel.IsEnabled = true;

        StatusLabel.Text = TypePicker.SelectedIndex < 0
            ? $"Existing type: {project.Volume.VolumeType ?? "(missing)"}. It is preserved until changed"
            : string.Empty;

        CaptureMetadata();
        RefreshDirectories(null);

        _changing = false;

        UpdateControls();
    }

    /// <summary>
    /// Validates and Atomically Applies Staged Metadata and Selected-File Edits
    /// </summary>
    /// <exception cref="InvalidOperationException">A Staged Value Is Invalid</exception>
    public void ApplyChanges()
    {
        if (_project is null)
        {
            return;
        }

        VolumeTypeEntry.Text = _project.Volume.VolumeType ?? string.Empty;

        if (!HasPendingChanges)
        {
            return;
        }

        string content = Text(ContentEntry);
        string passcode = Text(PasscodeEntry);
        string entitlement = Text(EntitlementEntry);
        string volume = Text(VolumeEntry);
        string creation = Text(CreationEntry);
        int type = TypePicker.SelectedIndex;
        int mode = CreationModePicker.SelectedIndex;

        if (content != _content && content.Length != 36)
        {
            throw Error("Content ID must contain exactly 36 characters");
        }

        if (passcode != _passcode && passcode.Length != 32)
        {
            throw Error("Passcode must contain exactly 32 characters");
        }

        if (
            type != _typeIndex
            && (
                type < 0
                || type > 2
            )
        )
        {
            throw Error("Select a supported package type");
        }

        if (
            (
                entitlement != _entitlement
                || type != _typeIndex
            )
            && type > 0
            && (
                entitlement.Length != 32
                || !entitlement.All(Uri.IsHexDigit)
            )
        )
        {
            throw Error("Additional content requires a 32-character hexadecimal entitlement key");
        }

        if (volume != _volume && !ValidDate(volume, "yyyy-MM-dd HH:mm:ss"))
        {
            throw Error("Volume timestamp must be UTC in yyyy-MM-dd HH:mm:ss format");
        }

        if (
            (
                creation != _creation
                || mode != _creationMode
            )
            && (
                (
                    mode == 2
                    && !ValidDate(creation, "yyyy-MM-dd")
                )
                || (
                    mode == 3
                    && !ValidDate(creation, "yyyy-MM-dd HH:mm:ss")
                )
            )
        )
        {
            throw Error("Enter a valid fixed creation date or timestamp in the displayed UTC format");
        }

        if (type != _typeIndex)
        {
            string? existingType = _project.Volume.VolumeType;

            bool unknownType = existingType is not null && existingType is not (
                "bd25" or "bd50" or "bd50_50" or "bd50_25" or "bd25_50" or "exfat" or
                "pfs_plain" or "pfs_signed" or "pfs_nested" or "pkg_ps4_app" or "pkg_ps4_patch" or
                "pkg_ps4_remaster" or "pkg_ps4_ac_data" or "pkg_ps4_ac_nodata" or
                "pkg_ps4_sf_theme" or "pkg_ps4_theme");

            if (unknownType)
            {
                _project.Volume.VolumeType = null;
            }

            try
            {
                _project.SetType(type switch
                {
                    0 => VOLUME_TYPE.PKGPS4App,
                    1 => VOLUME_TYPE.PKGPS4ACData,
                    _ => VOLUME_TYPE.PKGPS4ACNoData
                });
            }
            finally
            {
                if (unknownType && _project.Volume.VolumeType is null)
                {
                    _project.Volume.VolumeType = existingType;
                }
            }
        }

        if (content != _content)
        {
            _project.Volume.Package.ContentID = content;
        }

        if (passcode != _passcode)
        {
            _project.Volume.Package.Passcode = passcode;
        }

        if (type != _typeIndex || entitlement != _entitlement)
        {
            _project.Volume.Package.EntitlementKey = type == 0 ? null : entitlement;
        }

        if (volume != _volume)
        {
            _project.Volume.VolumeTimestamp = volume;
        }

        if (creation != _creation || mode != _creationMode)
        {
            _project.Volume.Package.CreationDate = mode switch
            {
                0 => null,
                1 => "actual_datetime",
                _ => creation
            };
        }

        _changing = true;

        VolumeTypeEntry.Text = _project.Volume.VolumeType ?? string.Empty;

        EntitlementEntry.Text = _project.Volume.Package.EntitlementKey ?? string.Empty;

        CaptureMetadata();

        _changing = false;

        StatusLabel.Text = string.Empty;

        UpdateControls();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Returns Entry Text Without Null Values
    /// </summary>
    /// <param name="entry">Entry Control</param>
    /// <returns>Entry Text</returns>
    private static string Text(Entry entry)
    {
        return entry.Text ?? string.Empty;
    }

    /// <summary>
    /// Checks an Invariant UTC Date Representation
    /// </summary>
    /// <param name="text">Date Text</param>
    /// <param name="format">Required Format</param>
    /// <returns>Whether The Date Is Valid</returns>
    private static bool ValidDate(string text, string format)
    {
        return DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    /// <summary>
    /// Reports a Validation Error to Both the User and the Caller
    /// </summary>
    /// <param name="message">Error Message</param>
    /// <returns>Validation Exception</returns>
    private InvalidOperationException Error(string message)
    {
        StatusLabel.Text = message;

        return new InvalidOperationException(message);
    }

    /// <summary>
    /// Captures the Current Applied Metadata Values
    /// </summary>
    private void CaptureMetadata()
    {
        _typeIndex = TypePicker.SelectedIndex;

        _creationMode = CreationModePicker.SelectedIndex;

        _content = Text(ContentEntry);

        _passcode = Text(PasscodeEntry);

        _entitlement = Text(EntitlementEntry);

        _volume = Text(VolumeEntry);

        _creation = Text(CreationEntry);
    }

    /// <summary>
    /// Enables Controls Appropriate to the Selected Metadata and File
    /// </summary>
    private void UpdateControls()
    {
        EntitlementEntry.IsEnabled = TypePicker.SelectedIndex > 0;

        CreationEntry.IsEnabled = CreationModePicker.SelectedIndex >= 2;

        CreationDateDisabledOverlay.IsVisible = !CreationEntry.IsEnabled;
    }

    /// <summary>
    /// Updates the Directory Tree Width From the Footer Slider
    /// </summary>
    /// <param name="sender">Width Slider</param>
    /// <param name="e">Value Change</param>
    private void OnTreeWidthChanged(object? sender, ValueChangedEventArgs e)
    {
        ProjectBrowser.SetTreeWidth(e.NewValue);
    }

    /// <summary>
    /// Notifies the Caller When a Draft Changes
    /// </summary>
    /// <param name="sender">Event Source</param>
    /// <param name="e">Event Arguments</param>
    private void OnDraftChanged(object? sender, EventArgs e)
    {
        if (_changing || _project is null)
        {
            return;
        }

        UpdateControls();

        StatusLabel.Text = string.Empty;

        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Applies Drafts From an Editor Button
    /// </summary>
    /// <param name="sender">Event Source</param>
    /// <param name="e">Event Arguments</param>
    private void OnApplyClicked(object? sender, EventArgs e)
    {
        _ = TryApply();
    }

    /// <summary>
    /// Attempts to Apply Drafts Without Dismissing Errors
    /// </summary>
    /// <returns>Whether The Draft Was Applied</returns>
    private bool TryApply()
    {
        try
        {
            ApplyChanges();

            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>
    /// Rebuilds the Directory Tree Without Mutating the Model
    /// </summary>
    private void RefreshDirectories(DirectoryModel? selected)
    {
        if (_project is null)
        {
            return;
        }

        _directories.Clear();
        _directories.Add(null);
        AddDirectoryChoices(_project.RootDirectory);
        _directory = _directories.Contains(selected) ? selected : null;
        ProjectBrowser.SetRoots(_project.RootDirectory);
        ProjectBrowser.SetCurrentDirectory(_directory);
        RefreshFiles(null);
    }

    /// <summary>
    /// Counts Directories From the Live Project Tree
    /// </summary>
    private static int CountDirectories(IEnumerable<DirectoryModel> directories)
    {
        return directories.Sum(directory => 1 + CountDirectories(directory.Children));
    }

    /// <summary>
    /// Collects Directories Recursively
    /// </summary>
    private void AddDirectoryChoices(List<DirectoryModel> directories)
    {
        foreach (DirectoryModel directory in directories)
        {
            _directories.Add(directory);
            AddDirectoryChoices(directory.Children);
        }
    }

    /// <summary>
    /// Rebuilds the Current Directory's Immediate File List
    /// </summary>
    private void RefreshFiles(GP4FileModel? selected)
    {
        if (_project is null)
        {
            return;
        }

        string path = _directory?.Path ?? string.Empty;
        _file = selected is not null && selected.DirName == path && _project.Files.Files.Contains(selected)
            ? selected : null;

        if (!_browserChanging)
        {
            ProjectBrowser.SetItems(_project.Files.Files.Where(file => file.DirName == path));
            ProjectBrowser.SetSelection(
                ProjectBrowser.Items.Where(item => _file is not null && ReferenceEquals(item.File, _file))
            );
        }

        UpdateControls();
    }

    /// <summary>
    /// Restores Selected File Models After a Programmatic Browser Refresh
    /// </summary>
    private void RestoreFileSelection(IReadOnlyCollection<GP4FileModel> selected)
    {
        ProjectBrowser.SetSelection(ProjectBrowser.Items.Where(item => item.File is not null && selected.Contains(item.File)));
        _file = ProjectBrowser.SelectedItems.Count == 1 ? ProjectBrowser.SelectedItems[0].File : null;
    }

    /// <summary>
    /// Checks a Single Image Path Segment
    /// </summary>
    /// <param name="name">Target Name</param>
    /// <returns>Whether The Name Is Valid</returns>
    private static bool ValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name != Constants.DOT && name != Constants.DOT_DOT
            && name.IndexOfAny(['/', '\\', ':', '\0']) < 0 && !name.Any(char.IsControl);
    }

    /// <summary>
    /// Checks a File Target for Valid Components, Directory Existence, and Collisions
    /// </summary>
    /// <param name="target">Target Path</param>
    /// <param name="except">Existing File To Ignore</param>
    private void ValidateTarget(string target, GP4FileModel? except)
    {
        if (_project is null)
        {
            throw Error("No project is loaded");
        }

        string[] parts = target.Split('/');

        if (parts.Length == 0 || parts.Any(part => !ValidName(part)))
        {
            throw Error("Target path must contain valid nonempty /-separated names");
        }

        string parent = target.Contains('/') ? target[..(target.LastIndexOf('/') + 1)] : string.Empty;

        if (parent.Length > 0 && !_directories.Any(dir => dir?.Path == parent))
        {
            throw Error("The target directory does not exist in the project");
        }

        if (
            _project.Files.Files.Any(file => !ReferenceEquals(file, except) && file.TargetPath == target)
            || _directories.Any(dir => dir?.Path == target + "/")
        )
        {
            throw Error("A file or directory already uses that target path");
        }
    }

    /// <summary>
    /// Enumerates and Validates All Sources Before Modifying the Project
    /// </summary>
    /// <param name="sources">Source File And Directory Paths</param>
    /// <returns>Import Operation</returns>
    private async Task ImportPathsAsync(List<string> sources)
    {
        if (
            _importBusy
            || _project is null
            || sources.Count == 0
            || !TryApply()
        )
        {
            return;
        }

        GP4Project project = _project;
        DirectoryModel? parent = _directory;
        int loadVersion = _loadVersion;
        string projectDirectory = _projectDirectory;
        GP4FileModel[] selected = [.. ProjectBrowser.SelectedItems.Select(item => item.File).OfType<GP4FileModel>()];

        HashSet<string> existingDirectories = new(
            _directories.OfType<DirectoryModel>().Select(directory => directory.Path),
            StringComparer.Ordinal
        );

        try
        {
            _importBusy = true;

            BusyChanged?.Invoke(this, EventArgs.Empty);

            EditorPanel.IsEnabled = false;

            StatusLabel.Text = "Importing source files and directories";

            ImportBusyIndicator.IsVisible = true;

            ImportBusyIndicator.IsRunning = true;

            List<(string Source, string Relative, bool IsDirectory)> entries = await Task.Run(
                () => EnumerateSources(sources)
            );

            if (!IsCurrent(project, parent, loadVersion))
            {
                return;
            }

            HashSet<string> existingFiles = new(
                project.Files.Files.Select(file => file.TargetPath),
                StringComparer.Ordinal
            );

            (List<DirectoryModel> directories, List<GP4FileModel> files) = await Task.Run(
                () => PrepareImport(parent, projectDirectory, existingDirectories, existingFiles, entries)
            );

            if (!IsCurrent(project, parent, loadVersion))
            {
                return;
            }

            List<DirectoryModel> destination = parent?.Children ?? project.RootDirectory;

            _ = destination.EnsureCapacity(checked(destination.Count + directories.Count));

            _ = project.Files.Files.EnsureCapacity(checked(project.Files.Files.Count + files.Count));

            destination.AddRange(directories);

            project.Files.Files.AddRange(files);

            _changing = true;

            try
            {
                RefreshDirectories(parent);
                RestoreFileSelection(selected);
            }
            finally
            {
                _changing = false;
            }

            StatusLabel.Text = string.Empty;
            Changed?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            if (loadVersion == _loadVersion)
            {
                StatusLabel.Text = $"Could not import items: {ex.Message}";
            }
        }
        finally
        {
            if (loadVersion == _loadVersion)
            {
                EditorPanel.IsEnabled = true;
            }

            ImportBusyIndicator.IsRunning = false;

            ImportBusyIndicator.IsVisible = false;

            _importBusy = false;

            BusyChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Validates Import Targets and Prepares Detached Models Without Modifying the Project
    /// </summary>
    /// <param name="parent">Selected Parent Directory</param>
    /// <param name="projectDirectory">Project Source Base Directory</param>
    /// <param name="existingDirectories">Existing Directory Paths</param>
    /// <param name="existingFiles">Existing File Targets</param>
    /// <param name="entries">Parent-First Source Entries</param>
    /// <returns>Prepared Top-Level Directories And Files</returns>
    private static (List<DirectoryModel> Directories, List<GP4FileModel> Files) PrepareImport(
        DirectoryModel? parent,
        string projectDirectory,
        HashSet<string> existingDirectories,
        HashSet<string> existingFiles,
        List<(string Source, string Relative, bool IsDirectory)> entries
    )
    {
        string prefix = parent?.Path ?? string.Empty;

        foreach ((string source, string relative, bool isDirectory) in entries)
        {
            string target = prefix + relative;

            if (
                relative.Split('/').Any(part => !ValidName(part))
                || !existingFiles.Add(target)
                || existingDirectories.Contains(target + "/")
            )
            {
                throw new InvalidOperationException($"Invalid or duplicate target path: {target}");
            }
        }

        List<DirectoryModel> roots = [];

        List<GP4FileModel> files = [];

        Dictionary<string, DirectoryModel> directories = new(StringComparer.Ordinal);

        foreach ((string source, string relative, bool isDirectory) in entries)
        {
            int slash = relative.LastIndexOf('/');
            string parentPath = slash < 0 ? string.Empty : relative[..slash];
            string entryName = slash < 0 ? relative : relative[(slash + 1)..];

            if (isDirectory)
            {
                DirectoryModel? directoryParent = parentPath.Length == 0 ? parent : directories[parentPath];

                DirectoryModel directory = new() { TargetName = entryName, Parent = directoryParent };

                directories.Add(relative, directory);

                if (parentPath.Length == 0)
                {
                    roots.Add(directory);
                }
                else
                {
                    directories[parentPath].Children.Add(directory);
                }
            }
            else
            {
                files.Add(
                    new GP4FileModel
                    {
                        TargetPath = prefix + relative,
                        OriginalPath = Path.GetRelativePath(projectDirectory, source)
                    }
                );
            }
        }

        return (roots, files);
    }

    /// <summary>
    /// Collects Source Entries in Parent-First Order Without Following Reparse Points
    /// </summary>
    /// <param name="sources">Source File And Directory Paths</param>
    /// <returns>Source Paths And Image-Relative Paths</returns>
    private static List<(string Source, string Relative, bool IsDirectory)> EnumerateSources(
        IReadOnlyList<string> sources
    )
    {
        List<(string Source, string Relative, bool IsDirectory)> entries = [];

        foreach (string input in sources)
        {
            string root = Path.GetFullPath(input);
            FileAttributes attributes = File.GetAttributes(root);

            if ((attributes & FileAttributes.ReparsePoint) != 0)
            {
                throw new IOException($"Reparse points cannot be imported: {root}");
            }

            bool isDirectory = (attributes & FileAttributes.Directory) != 0;
            string trimmed = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            int lastSeparator = trimmed.LastIndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);
            string name = trimmed[(lastSeparator + 1)..];
            if (name.Length == 2 && name[1] == ':')
            {
                name = name[..1];
            }

            entries.Add((root, name, isDirectory));

            if (isDirectory)
            {
                foreach ((string path, bool childIsDirectory) in EnumerateTree(root))
                {
                    string relative = Path.GetRelativePath(root, path).Replace('\\', '/');

                    entries.Add((path, $"{name}/{relative}", childIsDirectory));
                }
            }
        }

        return entries;
    }

    /// <summary>
    /// Enumerates a Tree in Parent-First Order, Rejecting Reparse Points
    /// </summary>
    /// <param name="root">Source Directory</param>
    /// <returns>Source Paths</returns>
    private static List<(string Path, bool IsDirectory)> EnumerateTree(string root)
    {
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
        {
            throw new IOException("Reparse point directories cannot be imported.");
        }

        List<(string Path, bool IsDirectory)> paths = [];
        Queue<string> directories = new();

        directories.Enqueue(root);

        while (directories.Count > 0)
        {
            string current = directories.Dequeue();

            foreach (string path in Directory.EnumerateFileSystemEntries(current))
            {
                FileAttributes attributes = File.GetAttributes(path);

                if ((attributes & FileAttributes.ReparsePoint) != 0)
                {
                    throw new IOException($"Reparse points cannot be imported: {path}");
                }

                bool isDirectory = (attributes & FileAttributes.Directory) != 0;

                paths.Add((path, isDirectory));

                if (isDirectory)
                {
                    directories.Enqueue(path);
                }
            }
        }

        return paths;
    }

    #endregion Private Methods

}
