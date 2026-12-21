using Microsoft.Maui.Controls;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Tools;

/// <summary>
/// Merge Workspace and Its Destinations
/// </summary>
public partial class MergePKGPartsView : ContentView
{

    #region Fields

    /// <summary>
    /// First Part of Each Selected Package
    /// </summary>
    private readonly List<string> _mergeSources = [];

    /// <summary>
    /// Whether a Picker or Merge Is Running
    /// </summary>
    private bool _mergeWorking;

    /// <summary>
    /// Checks Whether an Output Is Open in a Document
    /// </summary>
    private readonly Func<string, bool> _isDocumentOpen;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates an Empty Merge Workspace
    /// </summary>
    /// <param name="isDocumentOpen">Open Document Check</param>
    public MergePKGPartsView(Func<string, bool> isDocumentOpen)
    {
        ArgumentNullException.ThrowIfNull(isDocumentOpen);

        _isDocumentOpen = isDocumentOpen;

        InitializeComponent();
        MergeDestination.Text = LastUsedPathPreference.GetFolder(LastUsedPathKeys.MERGE_OUTPUT);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Whether a Picker, Merge, or Close Is in Progress
    /// </summary>
    public bool IsBusy => _mergeWorking;

    /// <summary>
    /// The Page Hosting This Tool
    /// </summary>
    private Page CurrentDialogPage => Parent as Page
        ?? throw new InvalidOperationException("The merge tool is not hosted by a page.");

    #endregion Properties

    #region Events

    /// <summary>
    /// Raised After the Tool Has Closed
    /// </summary>
    public event EventHandler? Closed;

    /// <summary>
    /// Remembers the Completed Merge Destination
    /// </summary>
    /// <param name="sender">Destination Entry</param>
    /// <param name="e">Focus Change</param>
    private void OnMergeDestinationUnfocused(object? sender, FocusEventArgs e)
    {
        if (_mergeSources.Count == 1)
        {
            LastUsedPathPreference.RememberOutputFile(
                LastUsedPathKeys.MERGE_OUTPUT_FILE,
                LastUsedPathKeys.MERGE_OUTPUT_FILE_FOLDER,
                MergeDestination.Text
            );
        }
        else if (_mergeSources.Count > 1 && Directory.Exists(MergeDestination.Text))
        {
            LastUsedPathPreference.Remember(LastUsedPathKeys.MERGE_OUTPUT, MergeDestination.Text);
        }
    }

    #endregion Events

    #region Private Methods

    /// <summary>
    /// Selects Numbered Parts Without Changing the Current Selection on Cancellation
    /// </summary>
    /// <param name="sender">Select Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeSelectClicked(object? sender, EventArgs e)
    {
        if (_mergeWorking)
        {
            return;
        }

        SetMergeWorking(true);

        try
        {
            nint hwnd = GetMergeWindowHandle();
            List<string> selected = await PackagePartsPicker.PickAsync(hwnd);

            if (selected.Count == 0)
            {
                return;
            }

            List<string> sources = PackagePartsPicker.GetFirstParts(selected);

            _mergeSources.Clear();
            _mergeSources.AddRange(sources);

            MergePartsList.ItemsSource = selected;

            string outputFolder = LastUsedPathPreference.GetFolder(
                sources.Count == 1 ? LastUsedPathKeys.MERGE_OUTPUT_FILE_FOLDER : LastUsedPathKeys.MERGE_OUTPUT
            );

            MergeDestination.Text = sources.Count == 1
                ? LastUsedPathPreference.GetOutputFile(LastUsedPathKeys.MERGE_OUTPUT_FILE)
                    ?? Path.Combine(outputFolder, Path.GetFileName(sources[0])[..^6] + ".pkg")
                : outputFolder;

            UpdateMergeDestinationMode();

            MergeStatus.Text = $"Selected {selected.Count} part(s) for {sources.Count} package(s)";
        }
        catch (Exception ex)
        {
            await CurrentDialogPage.DisplayAlertAsync("Select PKG parts failed", ex.Message, "OK");
        }
        finally
        {
            SetMergeWorking(false);
        }
    }

    /// <summary>
    /// Chooses an Output File for One Package or an Output Folder for Multiple Packages
    /// </summary>
    /// <param name="sender">Browse Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeBrowseClicked(object? sender, EventArgs e)
    {
        if (_mergeWorking)
        {
            return;
        }

        if (_mergeSources.Count == 0)
        {
            await CurrentDialogPage.DisplayAlertAsync("Choose output", "Select PKG parts first.", "OK");

            return;
        }

        SetMergeWorking(true);

        try
        {
            if (_mergeSources.Count > 1)
            {
                if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
                {
                    throw new PlatformNotSupportedException("Selecting a folder requires Windows 10 or later.");
                }

                string? folder = await NativePathPicker.PickFolderAsync(
                    GetMergeWindowHandle(),
                    LastUsedPathPreference.GetFolder(LastUsedPathKeys.MERGE_OUTPUT)
                );

                if (folder is not null)
                {
                    LastUsedPathPreference.Remember(LastUsedPathKeys.MERGE_OUTPUT, folder);
                    MergeDestination.Text = folder;
                }
            }
            else
            {
                string? selected = await NativePathPicker.PickSaveFileAsync(
                    GetMergeWindowHandle(),
                    LastUsedPathPreference.GetFolder(LastUsedPathKeys.MERGE_OUTPUT_FILE_FOLDER),
                    Path.GetFileName(MergeDestination.Text),
                    "PKG files",
                    "*.pkg"
                );

                if (selected is not null)
                {
                    LastUsedPathPreference.RememberOutputFile(
                        LastUsedPathKeys.MERGE_OUTPUT_FILE,
                        LastUsedPathKeys.MERGE_OUTPUT_FILE_FOLDER,
                        selected
                    );

                    MergeDestination.Text = selected;
                }
            }
        }
        catch (Exception ex)
        {
            await CurrentDialogPage.DisplayAlertAsync("Choose output failed", ex.Message, "OK");
        }
        finally
        {
            SetMergeWorking(false);
        }
    }

    /// <summary>
    /// Validates Every Destination and Merges Each Package with Byte-Weighted Progress
    /// </summary>
    /// <param name="sender">Merge Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeStartClicked(object? sender, EventArgs e)
    {
        if (_mergeWorking)
        {
            return;
        }

        SetMergeWorking(true);

        int completed = 0;

        try
        {
            if (_mergeSources.Count == 0)
            {
                throw new InvalidOperationException("Select PKG parts first.");
            }

            string destination = MergeDestination.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(destination))
            {
                throw new InvalidOperationException(
                    _mergeSources.Count > 1
                        ? "Choose an output folder for the selected packages."
                        : "Choose an output path for the selected package."
                );
            }

            bool batch = _mergeSources.Count > 1;
            string destinationPath = Path.GetFullPath(destination);

            if (batch && !Directory.Exists(destinationPath))
            {
                throw new DirectoryNotFoundException("The output folder does not exist.");
            }

            List<(string Source, string Output)> jobs = [];
            HashSet<string> outputs = new(StringComparer.OrdinalIgnoreCase);

            foreach (string source in _mergeSources)
            {
                string output = batch
                    ? Path.Combine(destinationPath, $"{Path.GetFileName(source)[..^6]}.pkg")
                    : destinationPath;

                if (!Path.GetExtension(output).Equals(".pkg", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException("Every output must have a .pkg extension.");
                }

                if (!outputs.Add(output))
                {
                    throw new IOException("Each selected package must have a different output path.");
                }

                if (_isDocumentOpen(output))
                {
                    throw new IOException("An output is open in another document tab.");
                }

                jobs.Add((source, output));
            }

            MergeStatus.Text = "Validating package parts";

            long[] sizes = await Task.Run(() => GetMergeSizes(jobs));
            int existing = jobs.Count(job => File.Exists(job.Output));

            if (
                existing > 0
                && !await CurrentDialogPage.DisplayAlertAsync(
                    "Replace existing files?",
                    $"Replace {existing} existing output file(s)?",
                    "Replace",
                    "Cancel"
                )
            )
            {
                MergeStatus.Text = "Merge cancelled";

                return;
            }

            long total = sizes.Sum();
            long completedBytes = 0;

            await using (OperationProgressDialog dialog = new(CurrentDialogPage, "Merging PKG parts"))
            {
                foreach ((string source, string output) in jobs)
                {
                    dialog.Token.ThrowIfCancellationRequested();

                    int index = completed;
                    long before = completedBytes;

                    dialog.Report(
                        $"Preparing package {index + 1} of {jobs.Count}: {Path.GetFileName(source)}",
                        (double)before / total
                    );

                    Progress<(string File, int Completed, int Total, double Fraction)> progress = new(
                        update =>
                        {
                            if (!_mergeWorking || completed != index)
                            {
                                return;
                            }

                            double fraction = Math.Min((before + update.Fraction * sizes[index]) / total, 0.999);

                            dialog.Report(
                                $"Package {index + 1} of {jobs.Count} "
                                    + $"(part {update.Completed} of {update.Total}, {fraction:P1}): {update.File}",
                                fraction
                            );
                        }
                    );

                    await Task.Run(() => MergePKGPartsService.CombineParts(source, output, progress, dialog.Token));

                    completedBytes += sizes[index];
                    dialog.Report(
                        $"Merged package {index + 1} of {jobs.Count}: {Path.GetFileName(source)}",
                        (double)completedBytes / total
                    );

                    completed++;
                }
            }

            MergeStatus.Text = $"Merged {completed} package(s)";

            await CurrentDialogPage.DisplayAlertAsync("Merge complete", $"Merged {completed} package(s).", "OK");
        }
        catch (OperationCanceledException)
        {
            MergeStatus.Text = $"Merge cancelled after saving {completed} package(s)";
        }
        catch (Exception ex)
        {
            MergeStatus.Text = $"Merge failed after saving {completed} package(s)";

            await CurrentDialogPage.DisplayAlertAsync(
                "Merge failed",
                $"Merge failed after saving {completed} package(s).{Environment.NewLine}{ex.Message}",
                "OK"
            );
        }
        finally
        {
            SetMergeWorking(false);
        }
    }

    /// <summary>
    /// Clears the Workspace When No Merge or Picker Is Active
    /// </summary>
    /// <param name="sender">Reset Button</param>
    /// <param name="e">Click Event</param>
    private void OnMergeResetClicked(object? sender, EventArgs e)
    {
        if (!_mergeWorking)
        {
            ResetMergeWorkspace();
        }
    }

    /// <summary>
    /// Clears the Workspace and Returns to the Document Workspace
    /// </summary>
    /// <param name="sender">Close Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeCloseClicked(object? sender, EventArgs e)
    {
        if (_mergeWorking)
        {
            return;
        }

        SetMergeWorking(true);

        try
        {
            _ = await Navigation.PopAsync(true);

            ResetMergeWorkspace();

            Closed?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            await CurrentDialogPage.DisplayAlertAsync("Close merge failed", ex.Message, "OK");
        }
        finally
        {
            SetMergeWorking(false);
        }
    }

    /// <summary>
    /// Checks Source Protection and Retrieves Declared Package Sizes for Progress Weighting
    /// </summary>
    /// <param name="jobs">Source And Output Paths</param>
    /// <returns>Declared Sizes In Job Order</returns>
    private static long[] GetMergeSizes(List<(string Source, string Output)> jobs)
    {
        MergePKGPartsService.ValidateCombineDestinations(jobs);

        List<long> sizes = [];

        foreach ((string source, string _) in jobs)
        {
            using FileStream stream = File.OpenRead(source);
            HeaderModel header = new PKGReader(stream).ReadHeader();
            long size = checked((long)header.PackageSize);

            if (size <= 0)
            {
                throw new InvalidDataException($"The declared package size is invalid: {source}");
            }

            sizes.Add(size);
        }

        return [.. sizes];
    }

    /// <summary>
    /// Clears Selection, Destination, Progress, and Status
    /// </summary>
    private void ResetMergeWorkspace()
    {
        _mergeSources.Clear();

        MergePartsList.ItemsSource = null;

        MergeDestination.Text = string.Empty;

        MergeStatus.Text = "Select PKG parts to begin";

        UpdateMergeDestinationMode();
    }

    /// <summary>
    /// Explains Whether the Destination Is a File or a Batch Folder
    /// </summary>
    private void UpdateMergeDestinationMode()
    {
        bool batch = _mergeSources.Count > 1;

        MergeDestinationLabel.Text = batch
            ? "Output folder: each package is saved as <package>.pkg"
            : "Output PKG";

        MergeDestination.Placeholder = batch ? "Enter an output folder path" : "Enter a destination PKG path";

        MergeBrowseButton.Text = batch ? "Choose Output Folder..." : "Choose Output PKG...";
    }

    /// <summary>
    /// Enables or Disables Workspace Inputs During a Picker or Merge
    /// </summary>
    /// <param name="working">Whether Work Is Active</param>
    private void SetMergeWorking(bool working)
    {
        _mergeWorking = working;

        MergeSelectButton.IsEnabled = !working;

        MergeDestination.IsEnabled = !working;

        MergeBrowseButton.IsEnabled = !working;

        MergeStartButton.IsEnabled = !working;

        MergeResetButton.IsEnabled = !working;

        MergeCloseButton.IsEnabled = !working;
    }

    /// <summary>
    /// Obtains the Native Owner for Windows File Pickers
    /// </summary>
    /// <returns>Window Handle</returns>
    private nint GetMergeWindowHandle()
    {
        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw new InvalidOperationException("The application window is not available.");
        }

        return WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
    }

    #endregion Private Methods

}
