using Microsoft.Maui.Controls;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PKGEditorRemastered.PKGEditor.Views.PFSBrowser;

/// <summary>
/// Stored-Byte and Recursive Directory Extract Actions
/// </summary>
public partial class PFSBrowserView
{

    #region Private Methods

    /// <summary>
    /// Extracts File Bytes Without Decoding Compressed Files
    /// </summary>
    /// <param name="sender">Extract Button</param>
    /// <param name="e">Click Event</param>
    private async void OnExtractRawClicked(object? sender, EventArgs e)
    {
        List<PFSBrowserEntryModel> entries = [.. EntriesList.SelectedItems
            .OfType<PFSBrowserEntryModel>()
            .Where(entry => entry.Directory is null)
        ];

        await ExtractFileEntriesAsync(entries, false);
    }

    /// <summary>
    /// Extracts the Selected Directory and Its Descendants with Their Real Relative Paths
    /// </summary>
    /// <param name="sender">Extract Directory Button</param>
    /// <param name="e">Click Event</param>
    private async void OnExtractDirectoryClicked(object? sender, EventArgs e)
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
            string? folder = await ChooseExtractFolderAsync();

            if (folder is null)
            {
                StatusLabel.Text = "Directory extract cancelled";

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
                string target = ResolveDirectoryExtractPath(folder, relative);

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
                StatusLabel.Text = "Directory extract cancelled";

                return;
            }

            PFSSourceModel identity = new(Path.GetFullPath(source.Path), source.Length, source.LastWriteTimeUtc);

            await using OperationProgressDialog dialog = new(page, "Extracting directory");

            PFSFileExtractor.EnsureSourceUnchanged(identity);

            dialog.Report($"Preparing to extract {files.Count} file(s)", 0);

            foreach (PFSBrowserDirectoryModel directory in directories)
            {
                dialog.Token.ThrowIfCancellationRequested();

                string target = ResolveDirectoryExtractPath(folder, directory.RelativePath[prefix.Length..]);

                RejectExtractLinks(target);
                _ = Directory.CreateDirectory(target);
            }

            for (int index = 0; index < files.Count; index++)
            {
                PFSBrowserEntryModel file = files[index];

                dialog.Token.ThrowIfCancellationRequested();
                dialog.Report(
                    $"Extracting file {index + 1} of {files.Count}: {file.RelativePath}",
                    (double)index / files.Count
                );

                string? fileWarning = await PFSFileExtractor.ExtractAsync(source.Path, source.IsPackage, source.EKPFS,
                    source.DataKey, source.TweakKey, source.Passcode, file.IsInnerImage, file.RelativePath,
                    targets[index].Path, true, targets[index].Overwrite, identity, dialog.Token);

                warning = fileWarning ?? warning;

                completed++;
                dialog.Report(
                    $"Extracted file {completed} of {files.Count}: {file.RelativePath}",
                    (double)completed / files.Count
                );
            }

            StatusLabel.Text = string.IsNullOrWhiteSpace(warning)
                ? $"Extracted directory: {completed} file(s)"
                : $"Extracted directory: {completed} file(s). {warning.TrimEnd('.', '?', '!')}";
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = $"Directory extract cancelled after {completed} file(s)";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Directory extract failed after {completed} file(s): {ex.Message}";
        }
        finally
        {
            _busy = false;

            SetBusy(false);
        }
    }

    /// <summary>
    /// Maps a Real Image Relative Path Into the Chosen Folder Without Escaping It
    /// </summary>
    /// <param name="folder">Chosen Folder</param>
    /// <param name="relative">Image Relative Path</param>
    /// <returns>Validated Windows Destination</returns>
    private static string ResolveDirectoryExtractPath(string folder, string relative)
    {
        string[] parts = relative.TrimEnd('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

        foreach (string part in parts)
        {
            if (
                part is Constants.DOT or Constants.DOT_DOT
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
            throw new IOException("The extract path must remain within the chosen folder.");
        }

        RejectExtractLinks(target);

        return target;
    }

    /// <summary>
    /// Rejects Linked Destination Components Before Directory Creation
    /// </summary>
    /// <param name="path">Destination Path</param>
    private static void RejectExtractLinks(string path)
    {
        string? current = path;

        while (!string.IsNullOrEmpty(current))
        {
            if (Path.Exists(current) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
            {
                throw new IOException("Directory extract cannot traverse symbolic links or junctions.");
            }

            current = Path.GetDirectoryName(current);
        }
    }

    #endregion Private Methods

}
