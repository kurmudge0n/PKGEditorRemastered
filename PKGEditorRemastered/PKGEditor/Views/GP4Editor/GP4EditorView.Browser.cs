using Microsoft.Maui.Controls;
using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PKGEditor.Enums;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Connects the GP4 Project Browser to the Editor and Validation
/// </summary>
public partial class GP4EditorView
{
    private void OnBrowserDirectoryChanging(object? sender, GP4BrowserDirectoryChangingEventArgs e)
    {
        if (_changing)
        {
            return;
        }

        _browserChanging = true;
        try
        {
            e.Cancel = IsBusy || !TryApply();
        }
        finally
        {
            _browserChanging = false;
        }
    }

    private void OnBrowserDirectoryChanged(object? sender, GP4BrowserDirectoryChangedEventArgs e)
    {
        if (_changing || _project is null)
        {
            return;
        }

        _changing = true;
        try
        {
            _directory = e.Directory;
            RefreshFiles(null);
        }
        finally
        {
            _changing = false;
        }
    }

    private void OnBrowserSelectionChanging(object? sender, GP4BrowserSelectionChangingEventArgs e)
    {
        if (_changing)
        {
            return;
        }

        _browserChanging = true;
        try
        {
            e.Cancel = IsBusy || !TryApply();
        }
        finally
        {
            _browserChanging = false;
        }
    }

    private void OnBrowserSelectionChanged(object? sender, GP4BrowserSelectionChangedEventArgs e)
    {
        if (!_changing && _project is not null)
        {
            _file = e.Items.Count == 1 ? e.Items[0].File : null;
        }
    }

    private async void OnBrowserActionRequested(object? sender, GP4BrowserActionEventArgs e)
    {
        if (_project is null || IsBusy || !ReferenceEquals(e.Directory, _directory) || !TryApply())
        {
            return;
        }

        GP4Project project = _project;
        DirectoryModel? directory = _directory;
        int version = _loadVersion;
        _dialogBusy = true;
        BusyChanged?.Invoke(this, EventArgs.Empty);

        try
        {
            switch (e.Action)
            {
                case GP4_BROWSER_ACTION.AddFiles:
                    await AddFilesAsync(project, directory, version);
                    break;
                case GP4_BROWSER_ACTION.ImportDirectory:
                    await ImportDirectoryAsync(project, directory, version);
                    break;
                case GP4_BROWSER_ACTION.NewFolder:
                    await CreateDirectoryAsync(project, directory, version);
                    break;
                case GP4_BROWSER_ACTION.RenameDirectory:
                    await RenameDirectoryAsync(project, directory, version);
                    break;
                case GP4_BROWSER_ACTION.DeleteDirectory:
                    await DeleteDirectoryAsync(project, directory, version);
                    break;
                case GP4_BROWSER_ACTION.EditPaths:
                    await EditPathsAsync(project, directory, version, e.Selection);
                    break;
                case GP4_BROWSER_ACTION.Delete:
                    DeleteBrowserItems(project, e.Selection);
                    break;
            }
        }
        catch (Exception ex)
        {
            if (version == _loadVersion && ReferenceEquals(project, _project))
            {
                StatusLabel.Text = ex.Message;
            }
        }
        finally
        {
            _dialogBusy = false;
            BusyChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool IsCurrent(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
        return version == _loadVersion && ReferenceEquals(project, _project)
            && ReferenceEquals(directory, _directory);
    }

    private Page? GetDialogPage()
    {
        Element? element = this;
        while (element is not null && element is not Page)
        {
            element = element.Parent;
        }

        if (element is not Page page)
        {
            StatusLabel.Text = "The application page is not available";
            return null;
        }

        return page;
    }

    private async Task AddFilesAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw Error("The application window is not available.");
        }

        List<string> paths = await PackagePartsPicker.PickFilesAsync(
            WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
            "All files\0*.*\0\0",
            "Select files",
            LastUsedPathKeys.GP4_IMPORT_FILES
        );

        if (paths.Count > 0 && IsCurrent(project, directory, version))
        {
            await ImportPathsAsync(paths);
        }
    }

    private async Task ImportDirectoryAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
#if WINDOWS
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            throw Error("Selecting a folder requires Windows 10 or later.");
        }

        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw Error("The application window is not available.");
        }

        string? folder = await NativePathPicker.PickFolderAsync(
            WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
            LastUsedPathPreference.GetFolder(LastUsedPathKeys.GP4_IMPORT_FOLDER)
        );

        if (folder is not null && IsCurrent(project, directory, version))
        {
            LastUsedPathPreference.Remember(LastUsedPathKeys.GP4_IMPORT_FOLDER, folder);

            await ImportPathsAsync([folder]);
        }
#else
        await Task.CompletedTask;
        throw Error("Selecting a folder is supported only on Windows.");
#endif
    }

    private async Task CreateDirectoryAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
        Page? page = GetDialogPage();
        if (page is null)
        {
            return;
        }

        string? name = await page.DisplayPromptAsync("New folder", "Folder name:", "Create", "Cancel");
        if (name is null || !IsCurrent(project, directory, version) || !TryApply())
        {
            return;
        }

        if (!ValidName(name))
        {
            throw Error("Enter a valid directory name without path separators.");
        }

        ValidateTarget((directory?.Path ?? string.Empty) + name, null);
        DirectoryModel created = project.AddDirectory(directory, name);
        _changing = true;
        try
        {
            RefreshDirectories(created);
        }
        finally
        {
            _changing = false;
        }
        StatusLabel.Text = string.Empty;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private async Task RenameDirectoryAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
        if (directory is null)
        {
            throw Error("The root directory cannot be renamed.");
        }
        Page? page = GetDialogPage();
        if (page is null)
        {
            return;
        }

        string? name = await page.DisplayPromptAsync(
            "Rename folder", "Folder name:", "Rename", "Cancel", initialValue: directory.TargetName);
        if (name is null || !IsCurrent(project, directory, version) || !TryApply() || name == directory.TargetName)
        {
            return;
        }
        GP4FileModel[] selected = [.. ProjectBrowser.SelectedItems.Select(item => item.File).OfType<GP4FileModel>()];
        RenameDirectory(project, directory, name);
        _changing = true;
        try
        {
            RefreshDirectories(directory);
            RestoreFileSelection(selected);
        }
        finally
        {
            _changing = false;
        }
        StatusLabel.Text = string.Empty;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void RenameDirectory(
        GP4Project project,
        DirectoryModel directory,
        string name
    )
    {
        if (!ValidName(name))
        {
            throw Error("Enter a valid directory name without path separators.");
        }
        ValidateTarget((directory.Parent?.Path ?? string.Empty) + name, null);
        string oldPath = directory.Path;
        directory.TargetName = name;
        string newPath = directory.Path;
        foreach (GP4FileModel file in project.Files.Files)
        {
            if (file.TargetPath.StartsWith(oldPath, StringComparison.Ordinal))
            {
                file.OriginalPath ??= file.SourcePath;
                file.TargetPath = newPath + file.TargetPath[oldPath.Length..];
            }
        }
    }

    private async Task DeleteDirectoryAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version
    )
    {
        if (directory is null)
        {
            throw Error("The root directory cannot be removed.");
        }
        Page? page = GetDialogPage();
        if (page is null)
        {
            return;
        }
        bool confirmed = await page.DisplayAlertAsync("Delete folder?",
            $"Remove '{directory.Path}' and all of its contents from the project? Source files will not be deleted.",
            "Delete", "Cancel");
        if (!confirmed || !IsCurrent(project, directory, version) || !TryApply())
        {
            return;
        }

        DirectoryModel? parent = directory.Parent;
        string prefix = directory.Path;
        _ = project.Files.Files.RemoveAll(file => file.TargetPath.StartsWith(prefix, StringComparison.Ordinal));
        _ = (parent?.Children ?? project.RootDirectory).Remove(directory);
        _changing = true;
        try
        {
            RefreshDirectories(parent);
        }
        finally
        {
            _changing = false;
        }
        StatusLabel.Text = string.Empty;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private async Task EditPathsAsync(
        GP4Project project,
        DirectoryModel? directory,
        int version,
        IReadOnlyList<GP4BrowserItem> selection
    )
    {
        if (selection.Count != 1 || selection[0].File is not GP4FileModel file)
        {
            throw Error("Select one file to edit its paths.");
        }
        Page? page = GetDialogPage();
        if (page is null)
        {
            return;
        }
        string? target = await page.DisplayPromptAsync("Edit target path", "Target path relative to image root:",
            "Next", "Cancel", initialValue: file.TargetPath);
        if (target is null || !IsCurrent(project, directory, version))
        {
            return;
        }
        string? source = await page.DisplayPromptAsync("Edit source path", "Source path (relative or absolute):",
            "Apply", "Cancel", initialValue: file.SourcePath);
        if (source is null || !IsCurrent(project, directory, version) || !ReferenceEquals(_file, file) || !TryApply())
        {
            return;
        }
        ValidateTarget(target, file);
        if (string.IsNullOrWhiteSpace(source))
        {
            throw Error("A source path is required.");
        }
        try
        {
            _ = Path.GetFullPath(source, _projectDirectory);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or IOException)
        {
            throw Error($"Invalid source path: {ex.Message}");
        }
        if (target == file.TargetPath && source == file.SourcePath)
        {
            return;
        }
        file.TargetPath = target;
        file.OriginalPath = source;
        DirectoryModel? destination = _directories.FirstOrDefault(item => item?.Path == file.DirName);
        _changing = true;
        try
        {
            RefreshDirectories(destination);
            RefreshFiles(file);
        }
        finally
        {
            _changing = false;
        }
        StatusLabel.Text = string.Empty;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void DeleteBrowserItems(GP4Project project, IReadOnlyList<GP4BrowserItem> selection)
    {
        bool changed = false;
        foreach (GP4BrowserItem item in selection)
        {
            if (item.File is GP4FileModel file)
            {
                changed |= project.Files.Files.Remove(file);
            }
        }
        if (!changed)
        {
            return;
        }
        _changing = true;
        try
        {
            RefreshFiles(null);
        }
        finally
        {
            _changing = false;
        }
        StatusLabel.Text = string.Empty;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void OnBrowserRenameRequested(object? sender, GP4BrowserRenameEventArgs e)
    {
        if (_project is null || IsBusy || !TryApply())
        {
            e.ErrorMessage = _project is null ? "No project is loaded." : StatusLabel.Text;
            return;
        }
        try
        {
            if (!ValidName(e.ProposedName) || e.Item.File is not GP4FileModel file)
            {
                throw Error("Enter a valid file name without path separators.");
            }
            string target = file.DirName + e.ProposedName;
            if (target != file.TargetPath)
            {
                ValidateTarget(target, file);
                file.OriginalPath ??= file.SourcePath;
                file.TargetPath = target;
                _changing = true;
                try
                {
                    RefreshFiles(file);
                }
                finally
                {
                    _changing = false;
                }
                Changed?.Invoke(this, EventArgs.Empty);
            }
            StatusLabel.Text = string.Empty;
            e.Accepted = true;
        }
        catch (InvalidOperationException ex)
        {
            e.ErrorMessage = ex.Message;
        }
    }

    private async Task OnBrowserPathsDroppedAsync(GP4BrowserDropEventArgs e)
    {
        if (IsBusy || !ReferenceEquals(e.Directory, _directory))
        {
            throw new InvalidOperationException("The editor is busy or the selected directory changed before the drop completed.");
        }
        await ImportPathsAsync([.. e.Paths]);
    }
}
