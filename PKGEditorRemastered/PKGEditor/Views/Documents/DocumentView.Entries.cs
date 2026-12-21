using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;
using PKGData = PKGEditorRemastered.PKG.PKG;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// Package Entry Preview and Raw or Decrypted Extraction
/// </summary>
public partial class DocumentView
{

    #region Fields

    /// <summary>
    /// Prepared Rows Waiting to Be Displayed
    /// </summary>
    private List<object>? _preparedEntries;

    /// <summary>
    /// Whether Entry Preparation or Publication Is Active
    /// </summary>
    private bool _entriesPreparing;

    /// <summary>
    /// Whether the Current Package Entries Have Been Published
    /// </summary>
    private bool _entriesDisplayed;

    /// <summary>
    /// Identifies the Current Document Summary
    /// </summary>
    private int _entriesGeneration;

    #endregion Fields

    #region Internal Methods

    /// <summary>
    /// Resumes Deferred Displays When This Document Becomes Active
    /// </summary>
    internal void OnDocumentActivated()
    {
        if (PKGEntriesPanel.IsVisible)
        {
            EnsureEntriesDisplayed();
        }

        if (PKGSFOPanel.IsVisible)
        {
            EnsurePackageSFODisplayed();
        }
    }

    #endregion Internal Methods

    #region Private Methods

    /// <summary>
    /// Clears Rows and Invalidates Work for the Previous Summary
    /// </summary>
    private void ResetEntries()
    {
        _entriesGeneration++;

        _entriesPreparing = false;

        _entriesDisplayed = false;

        _preparedEntries = null;

        PKGEntriesList.SetItems([]);

        EntriesProgressPanel.IsVisible = false;

        EntriesActivityIndicator.IsRunning = false;
    }

    /// <summary>
    /// Prepares and Displays the Current Package Entries After the Empty Panel Renders
    /// </summary>
    private async void EnsureEntriesDisplayed()
    {
        if (_entriesPreparing || _entriesDisplayed || _loadedPkg is not PKGData pkg)
        {
            return;
        }

        int generation = _entriesGeneration;

        _entriesPreparing = true;

        EntriesProgressPanel.IsVisible = true;

        EntriesProgressBar.IsVisible = _preparedEntries is null;

        EntriesProgressBar.Progress = 0;

        EntriesActivityIndicator.IsVisible = _preparedEntries is not null;

        EntriesActivityIndicator.IsRunning = _preparedEntries is not null;

        EntriesProgressLabel.Text = _preparedEntries is null ? "Preparing entries" : "Displaying entries";

        try
        {
            if (!await WaitForDocumentFrameAsync() || generation != _entriesGeneration)
            {
                return;
            }

            if (_preparedEntries is null)
            {
                int total = pkg.Metas.Metas.Count;

                Progress<int> progress = new(completed =>
                {
                    if (generation == _entriesGeneration && _entriesPreparing && _preparedEntries is null && total > 0)
                    {
                        EntriesProgressBar.Progress = (double)completed / total;

                        EntriesProgressLabel.Text = $"Preparing entries ({completed:N0}/{total:N0})";
                    }
                });

                List<object> rows = await Task.Run(() => PrepareEntries(pkg, progress));

                if (generation != _entriesGeneration)
                {
                    return;
                }

                _preparedEntries = rows;
            }

            if (!IsVisible || !PKGEntriesPanel.IsVisible || Handler is null)
            {
                return;
            }

            EntriesProgressBar.IsVisible = false;

            EntriesActivityIndicator.IsVisible = true;

            EntriesActivityIndicator.IsRunning = true;

            EntriesProgressLabel.Text = "Displaying entries";

            if (
                !await WaitForDocumentFrameAsync()
                || generation != _entriesGeneration
                || !IsVisible
                || !PKGEntriesPanel.IsVisible
                || Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement { IsLoaded: true }
                || _preparedEntries is not List<object> rowsToDisplay
            )
            {
                return;
            }

            PKGEntriesList.SetItems(rowsToDisplay);

            _entriesDisplayed = true;

            _preparedEntries = null;

            _ = await WaitForDocumentFrameAsync();

            if (generation == _entriesGeneration)
            {
                EntriesProgressPanel.IsVisible = false;

                EntriesActivityIndicator.IsRunning = false;
            }
        }
        catch (Exception ex)
        {
            if (generation == _entriesGeneration)
            {
                EntriesActivityIndicator.IsRunning = false;

                EntriesActivityIndicator.IsVisible = false;

                EntriesProgressBar.IsVisible = false;

                EntriesProgressLabel.Text = $"Could not display entries: {ex.Message}. Select entries to retry";
            }
        }
        finally
        {
            if (generation == _entriesGeneration)
            {
                _entriesPreparing = false;
            }
        }
    }

    /// <summary>
    /// Builds Entry Rows Without Accessing UI Controls
    /// </summary>
    /// <param name="pkg">Package</param>
    /// <param name="progress">Completed Entry Reporter</param>
    /// <returns>Prepared Rows</returns>
    private static List<object> PrepareEntries(PKGData pkg, IProgress<int> progress)
    {
        List<object> rows = new(pkg.Metas.Metas.Count);

        long nextReport = 0;

        foreach (MetaEntryModel entry in pkg.Metas.Metas)
        {
            rows.Add(new PKGEntryRowModel(entry));

            long now = Environment.TickCount64;

            if (now >= nextReport)
            {
                progress.Report(rows.Count);

                nextReport = now + 100;
            }
        }

        progress.Report(rows.Count);

        return rows;
    }

    /// <summary>
    /// Waits Until WinUI Begins a Frame or the Document Is Unloaded
    /// </summary>
    /// <returns>Whether A Frame Was Raised</returns>
    private async Task<bool> WaitForDocumentFrameAsync()
    {
        if (Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement nativeView || !nativeView.IsLoaded)
        {
            return false;
        }

        TaskCompletionSource<bool> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        void OnRendering(object? sender, object args)
        {
            _ = completion.TrySetResult(true);
        }

        void OnUnloaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs args)
        {
            _ = completion.TrySetResult(false);
        }

        Microsoft.UI.Xaml.Media.CompositionTarget.Rendering += OnRendering;

        nativeView.Unloaded += OnUnloaded;

        try
        {
            return await completion.Task;
        }
        finally
        {
            Microsoft.UI.Xaml.Media.CompositionTarget.Rendering -= OnRendering;

            nativeView.Unloaded -= OnUnloaded;
        }
    }

    /// <summary>
    /// Enables Actions for the Selected Package Entry
    /// </summary>
    /// <param name="sender">Entries Grid</param>
    /// <param name="e">Selection Event</param>
    private void OnPackageEntrySelected(object? sender, EventArgs e)
    {
        PKGEntryRowModel? row = PKGEntriesList.SelectedItems.OfType<PKGEntryRowModel>().FirstOrDefault();

        ExportEntryButton.IsEnabled = !IsBusy && row is not null;

        DecryptEntryButton.IsEnabled = !IsBusy && row?.Encrypted == true;

        PreviewEntryButton.IsEnabled = !IsBusy && row?.Entry.ID == ENTRY_ID.ParamSFO;
    }

    /// <summary>
    /// Displays the Embedded Parameter SFO in Its Read-Only Grid
    /// </summary>
    /// <param name="sender">Preview Button</param>
    /// <param name="e">Click Event</param>
    private void OnPreviewEntryClicked(object? sender, EventArgs e)
    {
        ShowSection("SFO");
    }

    /// <summary>
    /// Exports the Selected Entry in Its Stored Form
    /// </summary>
    /// <param name="sender">Export Button</param>
    /// <param name="e">Click Event</param>
    private async void OnExportEntryClicked(object? sender, EventArgs e)
    {
        await ExportEntryAsync(false);
    }

    /// <summary>
    /// Decrypts and Exports the Selected Entry
    /// </summary>
    /// <param name="sender">Decrypt Button</param>
    /// <param name="e">Click Event</param>
    private async void OnDecryptEntryClicked(object? sender, EventArgs e)
    {
        await ExportEntryAsync(true);
    }

    /// <summary>
    /// Chooses an Entry Destination and Exports Without Blocking the UI
    /// </summary>
    /// <param name="decrypt">Whether To Decrypt Stored Entry Bytes</param>
    private async Task ExportEntryAsync(bool decrypt)
    {
        if (
            IsBusy
            || _loadedPkg is not PKGData pkg
            || PKGEntriesList.SelectedItems.OfType<PKGEntryRowModel>().FirstOrDefault() is not PKGEntryRowModel row
        )
        {
            return;
        }

        await RunOperationAsync("Exporting package entry", async () =>
        {
            if (
                !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240)
                || Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow
            )
            {
                throw new PlatformNotSupportedException("The file picker requires a Windows application window.");
            }

            MetaEntryModel entry = row.Entry;
            string? passcode = null;

            if (
                decrypt
                && entry.Encrypted
                && entry.KeyIndex != 3
            )
            {
                passcode = PasscodeEntry.Text;

                if (
                    string.IsNullOrEmpty(passcode)
                    || passcode.Length != 32
                    || !pkg.CheckPasscode(passcode)
                )
                {
                    passcode = await _owner.DisplayPromptAsync("Package passcode",
                        "Enter the 32-character package passcode to decrypt this entry.", "OK", "Cancel", maxLength: 32);
                }

                if (passcode is null)
                {
                    throw new OperationCanceledException();
                }

                if (
                    passcode.Length != 32
                    || passcode.Any(character => character > 127)
                    || !pkg.CheckPasscode(passcode)
                )
                {
                    throw new ArgumentException("The package passcode is invalid.");
                }
            }

            string name = EntryNames.IDToName.TryGetValue(entry.ID, out string? known)
                ? Path.GetFileName(known)
                : row.ID;

            string extension = Path.GetExtension(name);
            string pattern = string.IsNullOrEmpty(extension) ? "*.bin" : "*" + extension;

            string destination = await NativePathPicker.PickSaveFileAsync(
                WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
                LastUsedPathPreference.GetFolder(LastUsedPathKeys.PKG_ENTRY_EXPORT),
                name,
                "Entry files",
                pattern
            ) ?? throw new OperationCanceledException();

            LastUsedPathPreference.Remember(LastUsedPathKeys.PKG_ENTRY_EXPORT, destination);

            if (string.Equals(Path.GetFullPath(destination), Path.GetFullPath(_selectedFilePath),
                StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException("The entry destination must not be the source package.");
            }

            string source = _selectedFilePath;

            await Task.Run(() => SaveEntry(pkg, entry, source, destination, decrypt, passcode));
        });
    }

    /// <summary>
    /// Writes an Entry Through a Temporary File to Preserve Existing Outputs on Failure
    /// </summary>
    /// <param name="pkg">Package</param>
    /// <param name="entry">Entry Metadata</param>
    /// <param name="source">Package Path</param>
    /// <param name="destination">Output Path</param>
    /// <param name="decrypt">Whether To Decrypt</param>
    /// <param name="passcode">Validated Passcode When Required</param>
    private static void SaveEntry(
        PKGData pkg,
        MetaEntryModel entry,
        string source,
        string destination,
        bool decrypt,
        string? passcode
    )
    {
        string directory = Path.GetDirectoryName(destination)
            ?? throw new InvalidOperationException("The destination directory is unavailable.");

        string temporary = Path.Combine(directory, Path.GetRandomFileName());
        bool created = false;

        try
        {
            long storedSize = entry.Encrypted ? ((long)entry.DataSize + 15) & ~15L : entry.DataSize;
            using FileStream input = new(source, FileMode.Open, FileAccess.Read, FileShare.Read);

            if (entry.DataOffset > input.Length || storedSize > input.Length - entry.DataOffset)
            {
                throw new InvalidDataException("The entry extends beyond the source package.");
            }

            input.Position = entry.DataOffset;

            using (FileStream output = new(temporary, FileMode.CreateNew, FileAccess.Write))
            {
                created = true;

                if (
                    storedSize > 0
                    && decrypt
                    && entry.Encrypted
                )
                {
                    byte[] bytes = new byte[checked((int)storedSize)];

                    input.ReadExactly(bytes);

                    byte[] decoded = entry.KeyIndex == 3
                        ? Entry.Decrypt(bytes, pkg, entry)
                        : Entry.Decrypt(bytes, pkg.Header.ContentID,
                            passcode ?? throw new InvalidOperationException("A passcode is required."), entry);

                    output.Write(decoded, 0, checked((int)entry.DataSize));
                }
                else
                {
                    byte[] buffer = new byte[81920];
                    long remaining = storedSize;

                    while (remaining > 0)
                    {
                        int length = (int)Math.Min(buffer.Length, remaining);

                        input.ReadExactly(buffer.AsSpan(0, length));
                        output.Write(buffer, 0, length);

                        remaining -= length;
                    }
                }
            }

            File.Move(temporary, destination, true);
        }
        finally
        {
            if (created && File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }

    #endregion Private Methods

}
