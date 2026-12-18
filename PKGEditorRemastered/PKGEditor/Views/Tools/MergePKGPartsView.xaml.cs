using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Helpers;

namespace PKGEditorRemastered.PKGEditor.Views.Tools;

/// <summary>Merge Workspace And Its Destinations</summary>
public partial class MergePKGPartsView : ContentView
{

    #region Fields

    /// <summary>First Part Of Each Selected Package</summary>
    private readonly List<string> _mergeSources = [];

    /// <summary>Whether A Picker Or Merge Is Running</summary>
    private bool _mergeWorking;

    /// <summary>Checks Whether An Output Is Open In A Document</summary>
    private readonly Func<string, bool> _isDocumentOpen;

    #endregion Fields

    #region Constructors

    /// <summary>Creates An Empty Merge Workspace</summary>
    /// <param name="isDocumentOpen">Open Document Check</param>
    public MergePKGPartsView(Func<string, bool> isDocumentOpen)
    {
        ArgumentNullException.ThrowIfNull(isDocumentOpen);

        _isDocumentOpen = isDocumentOpen;

        InitializeComponent();
    }

    #endregion Constructors

    #region Properties

    /// <summary>Whether A Picker, Merge, Or Close Is In Progress</summary>
    public bool IsBusy => _mergeWorking;

    /// <summary>The Page Hosting This Tool</summary>
    private Page CurrentDialogPage => Parent as Page
        ?? throw new InvalidOperationException("The merge tool is not hosted by a page.");

    #endregion Properties

    #region Events

    /// <summary>Raised After The Tool Has Closed</summary>
    public event EventHandler? Closed;

    #endregion Events

    #region Private Methods

    /// <summary>Selects Numbered Parts Without Changing The Current Selection On Cancellation</summary>
    /// <param name="sender">Select Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeSelectClicked(
        object? sender,
        EventArgs e
    )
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

            MergeDestination.Text = string.Empty;

            UpdateMergeDestinationMode();

            MergeProgress.Progress = 0;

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

    /// <summary>Chooses An Output File For One Package Or An Output Folder For Multiple Packages</summary>
    /// <param name="sender">Browse Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeBrowseClicked(
        object? sender,
        EventArgs e
    )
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

                Windows.Storage.Pickers.FolderPicker picker = new();

                picker.FileTypeFilter.Add("*");
                WinRT.Interop.InitializeWithWindow.Initialize(picker, GetMergeWindowHandle());

                Windows.Storage.StorageFolder? folder = await picker.PickSingleFolderAsync();

                if (folder is not null)
                {
                    MergeDestination.Text = folder.Path;
                }
            }
            else
            {
                Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(
                    GetMergeWindowHandle()
                );

                Microsoft.Windows.Storage.Pickers.FileSavePicker picker = new(windowId)
                {
                    SuggestedFileName = Path.GetFileName(_mergeSources[0])[..^6],
                    DefaultFileExtension = ".pkg"
                };

                picker.FileTypeChoices.Add("PKG files", [".pkg"]);

                Microsoft.Windows.Storage.Pickers.PickFileResult? selected = await picker.PickSaveFileAsync();

                if (selected is not null)
                {
                    MergeDestination.Text = selected.Path;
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

    /// <summary>Validates Every Destination And Merges Each Package With Byte-Weighted Progress</summary>
    /// <param name="sender">Merge Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeStartClicked(
        object? sender,
        EventArgs e
    )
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

            MergeProgress.Progress = 0;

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

            foreach ((string source, string output) in jobs)
            {
                int index = completed;
                long before = completedBytes;

                Progress<double> progress = new(
                    value =>
                    {
                        if (!_mergeWorking || completed != index)
                        {
                            return;
                        }

                        double fraction = Math.Min((before + value * sizes[index]) / total, 0.999);

                        MergeProgress.Progress = fraction;

                        string stage = value >= 1
                            ? "Finalizing"
                            : "Merging";

                        MergeStatus.Text = $"{stage} package {index + 1} of {jobs.Count}: {fraction:P1}";
                    }
                );

                await Task.Run(() => MergePKGPartsService.CombineParts(source, output, progress));

                completedBytes += sizes[index];

                completed++;

                MergeProgress.Progress = (double)completedBytes / total;
            }

            MergeStatus.Text = $"Merged {completed} package(s)";

            await CurrentDialogPage.DisplayAlertAsync("Merge complete", $"Merged {completed} package(s).", "OK");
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

    /// <summary>Clears The Workspace When No Merge Or Picker Is Active</summary>
    /// <param name="sender">Reset Button</param>
    /// <param name="e">Click Event</param>
    private void OnMergeResetClicked(
        object? sender,
        EventArgs e
    )
    {
        if (!_mergeWorking)
        {
            ResetMergeWorkspace();
        }
    }

    /// <summary>Clears The Workspace And Returns To The Document Workspace</summary>
    /// <param name="sender">Close Button</param>
    /// <param name="e">Click Event</param>
    private async void OnMergeCloseClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_mergeWorking)
        {
            return;
        }

        SetMergeWorking(true);

        try
        {
            await Navigation.PopAsync(true);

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

    /// <summary>Checks Source Protection And Retrieves Declared Package Sizes For Progress Weighting</summary>
    /// <param name="jobs">Source And Output Paths</param>
    /// <returns>Declared Sizes In Job Order</returns>
    private static long[] GetMergeSizes(
        List<(string Source, string Output)> jobs
    )
    {
        MergePKGPartsService.ValidateCombineDestinations(jobs);

        List<long> sizes = [];

        foreach ((string source, string _) in jobs)
        {
            using FileStream stream = File.OpenRead(source);
            HeaderModel header = new PKGReader(stream).ReadHeader();
            long size = checked((long)header.package_size);

            if (size <= 0)
            {
                throw new InvalidDataException($"The declared package size is invalid: {source}");
            }

            sizes.Add(size);
        }

        return [.. sizes];
    }

    /// <summary>Clears Selection, Destination, Progress, And Status</summary>
    private void ResetMergeWorkspace()
    {
        _mergeSources.Clear();

        MergePartsList.ItemsSource = null;

        MergeDestination.Text = string.Empty;

        MergeProgress.Progress = 0;

        MergeStatus.Text = "Select PKG parts to begin";

        UpdateMergeDestinationMode();
    }

    /// <summary>Explains Whether The Destination Is A File Or A Batch Folder</summary>
    private void UpdateMergeDestinationMode()
    {
        bool batch = _mergeSources.Count > 1;

        MergeDestinationLabel.Text = batch
            ? "Output folder: each package is saved as <package>.pkg"
            : "Output PKG";

        MergeDestination.Placeholder = batch ? "Enter an output folder path" : "Enter a destination PKG path";

        MergeBrowseButton.Text = batch ? "Choose Output Folder..." : "Choose Output PKG...";
    }

    /// <summary>Enables Or Disables Workspace Inputs During A Picker Or Merge</summary>
    /// <param name="working">Whether Work Is Active</param>
    private void SetMergeWorking(
        bool working
    )
    {
        _mergeWorking = working;

        MergeSelectButton.IsEnabled = !working;

        MergeDestination.IsEnabled = !working;

        MergeBrowseButton.IsEnabled = !working;

        MergeStartButton.IsEnabled = !working;

        MergeResetButton.IsEnabled = !working;

        MergeCloseButton.IsEnabled = !working;
    }

    /// <summary>Obtains The Native Owner For Windows File Pickers</summary>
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
