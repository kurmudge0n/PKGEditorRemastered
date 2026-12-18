using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKGEditor.Models;

namespace PKGEditorRemastered.PKGEditor.Views.PFSBrowser;

/// <summary>
/// Stored-Byte And Recursive Directory Export Actions
/// </summary>
public partial class PFSBrowserView
{

    #region Private Methods

    /// <summary>
    /// Exports File Bytes Without Decoding Compressed Files
    /// </summary>
    /// <param name="sender">Export Button</param>
    /// <param name="e">Click Event</param>
    private async void OnExportRawClicked(
        object? sender,
        EventArgs e
    )
    {
        List<PFSBrowserEntryModel> entries = [.. EntriesList.SelectedItems
            .OfType<PFSBrowserEntryModel>()
            .Where(entry => entry.Directory is null)
        ];

        await ExportFileEntriesAsync(entries, false);
    }

    /// <summary>
    /// Exports The Selected Directory And Its Descendants With Their Real Relative Paths
    /// </summary>
    /// <param name="sender">Export Directory Button</param>
    /// <param name="e">Click Event</param>
    private async void OnExportDirectoryClicked(
        object? sender,
        EventArgs e
    )
    {
        if (
            _busy
            || _source is not PFSBrowserSourceModel source
            || DirectoriesList.SelectedDirectory is not PFSBrowserDirectoryModel selected
        )
        {
            return;
        }

        Element? owner = this;

        while (owner is not null && owner is not Page)
        {
            owner = owner.Parent;
        }

        Page page = owner as Page ?? throw new InvalidOperationException("The application page is unavailable.");
        int completed = 0;
        string? warning = null;

        _busy = true;

        SetBusy(true);

        try
        {
            string? folder = await ChooseExportFolderAsync();

            if (folder is null)
            {
                StatusLabel.Text = "Directory export cancelled";

                return;
            }

            List<PFSBrowserDirectoryModel> directories = [];
            Stack<PFSBrowserDirectoryModel> pending = new();

            pending.Push(selected);

            while (pending.TryPop(out PFSBrowserDirectoryModel? current))
            {
                directories.Add(current);

                foreach (PFSBrowserDirectoryModel child in current.Children)
                {
                    pending.Push(child);
                }
            }

            List<PFSBrowserEntryModel> files = [.. directories
                .SelectMany(directory => directory.Entries)
                .Where(entry => entry.Directory is null)
            ];

            string prefix = selected.Parent?.RelativePath ?? string.Empty;
            List<(string Path, bool Overwrite)> targets = [];
            HashSet<string> unique = new(StringComparer.OrdinalIgnoreCase);

            foreach (PFSBrowserEntryModel file in files)
            {
                string relative = file.RelativePath[prefix.Length..];
                string target = ResolveDirectoryExportPath(folder, relative);

                if (!unique.Add(target))
                {
                    throw new IOException("Multiple image files map to the same Windows destination.");
                }

                targets.Add((target, File.Exists(target)));
            }

            int existing = targets.Count(target => target.Overwrite);

            if (
                existing > 0
                && !await page.DisplayAlertAsync(
                    "Replace files?",
                    $"Replace {existing} existing file(s) in the destination?",
                    "Replace",
                    "Cancel"
                )
            )
            {
                StatusLabel.Text = "Directory export cancelled";

                return;
            }

            PFSSourceModel identity = new(Path.GetFullPath(source.Path), source.Length, source.LastWriteTimeUtc);

            PFSFileExporter.VerifySource(identity);

            foreach (PFSBrowserDirectoryModel directory in directories)
            {
                string target = ResolveDirectoryExportPath(folder, directory.RelativePath[prefix.Length..]);

                RejectExportLinks(target);
                Directory.CreateDirectory(target);
            }

            for (int index = 0; index < files.Count; index++)
            {
                PFSBrowserEntryModel file = files[index];

                StatusLabel.Text = $"Exporting directory: {completed} of {files.Count} files";

                string? fileWarning = await PFSFileExporter.ExportAsync(source.Path, source.IsPackage, source.EKPFS,
                    source.DataKey, source.TweakKey, source.Passcode, file.IsInnerImage, file.RelativePath,
                    targets[index].Path, true, targets[index].Overwrite, identity);

                warning = fileWarning ?? warning;

                completed++;
            }

            StatusLabel.Text = string.IsNullOrWhiteSpace(warning)
                ? $"Exported directory: {completed} file(s)"
                : $"Exported directory: {completed} file(s). {warning.TrimEnd('.', '?', '!')}";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Directory export failed after {completed} file(s): {ex.Message}";
        }
        finally
        {
            _busy = false;

            SetBusy(false);
        }
    }

    /// <summary>
    /// Maps A Real Image Relative Path Into The Chosen Folder Without Escaping It
    /// </summary>
    /// <param name="folder">Chosen Folder</param>
    /// <param name="relative">Image Relative Path</param>
    /// <returns>Validated Windows Destination</returns>
    private static string ResolveDirectoryExportPath(
        string folder,
        string relative
    )
    {
        string[] parts = relative.TrimEnd('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (string part in parts)
        {
            if (
                part is "." or ".."
                || part.EndsWith(' ')
                || part.EndsWith('.')
                || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            )
            {
                throw new IOException("The image path cannot be represented safely as a Windows path.");
            }
        }

        string root = Path.GetFullPath(folder);
        string target = Path.GetFullPath(Path.Combine(root, Path.Combine(parts)));

        if (
            !string.Equals(root, target, StringComparison.OrdinalIgnoreCase)
            && !target.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase)
        )
        {
            throw new IOException("The export path must remain within the chosen folder.");
        }

        RejectExportLinks(target);

        return target;
    }

    /// <summary>
    /// Rejects Linked Destination Components Before Directory Creation
    /// </summary>
    /// <param name="path">Destination Path</param>
    private static void RejectExportLinks(
        string path
    )
    {
        string? current = path;

        while (!string.IsNullOrEmpty(current))
        {
            if (Path.Exists(current) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
            {
                throw new IOException("Directory export cannot traverse symbolic links or junctions.");
            }

            current = Path.GetDirectoryName(current);
        }
    }

    #endregion Private Methods

}
