using Microsoft.Maui;
using Microsoft.Maui.Controls;
using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Helpers;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PFS.Readers;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using PKGEditorRemastered.PKGEditor.Views.Main;
using PKGEditorRemastered.SFO;
using PKGEditorRemastered.SFO.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PKGData = PKGEditorRemastered.PKG.PKG;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// A Single Document and Its Independent Section and Operation State
/// </summary>
public partial class DocumentView : ContentView
{

    #region Fields

    /// <summary>
    /// Owning Document Shell
    /// </summary>
    private readonly MainPage _owner;

    /// <summary>
    /// Selected File Path
    /// </summary>
    private string _selectedFilePath;

    /// <summary>
    /// Loaded PKG
    /// </summary>
    private PKGData? _loadedPkg;

    /// <summary>
    /// Loaded GP4
    /// </summary>
    private GP4Project? _loadedGp4;

    /// <summary>
    /// Loaded PFS Path
    /// </summary>
    private string? _loadedPfsPath;

    /// <summary>
    /// Loaded SFO
    /// </summary>
    private ParamSFO? _loadedSfo;

    /// <summary>
    /// Unsaved SFO Changes
    /// </summary>
    private bool _sfoModified;

    /// <summary>
    /// PFS Browser Snapshot Loaded
    /// </summary>
    private bool _pfsBrowserLoaded;

    /// <summary>
    /// Selected File Browser Key Method
    /// </summary>
    private string _browserKeyMethod = "Automatic";

    /// <summary>
    /// Whether the File Browser Key Fields Are Displayed
    /// </summary>
    private bool _editingBrowserKeys;

    /// <summary>
    /// Key Inputs and Method Before Editing the Current Snapshot
    /// </summary>
    private (string? Passcode, string? EKPFS, string? Data, string? Tweak, string Method)? _previousBrowserKeys;

    /// <summary>
    /// Is Busy
    /// </summary>
    private bool _isBusy;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates an Independent Document View
    /// </summary>
    /// <param name="owner">Document Shell</param>
    /// <param name="path">Document Path</param>
    public DocumentView(MainPage owner, string path)
    {
        _owner = owner;

        _selectedFilePath = path;

        InitializeComponent();

        PKGEntriesList.Configure(
            [
                new("ID", nameof(PKGEntryRowModel.ID), GridLength.Star, nameof(PKGEntryRowModel.IDValue)),

                new(
                    "Size",
                    nameof(PKGEntryRowModel.Size),
                    new GridLength(120),
                    nameof(PKGEntryRowModel.Size),
                    "{0:N0}"
                ),

                new(
                    "Offset",
                    nameof(PKGEntryRowModel.Offset),
                    new GridLength(140),
                    nameof(PKGEntryRowModel.Offset),
                    "0x{0:X8}"
                ),

                new(
                    "Encrypted",
                    nameof(PKGEntryRowModel.Encrypted),
                    new GridLength(120),
                    nameof(PKGEntryRowModel.Encrypted)
                ),

                new("Key", nameof(PKGEntryRowModel.Key), new GridLength(80), nameof(PKGEntryRowModel.Key))
            ],
            false,
            true
        );

        InitializeHeaderGrids();

        PFSBrowser.BusyChanged += OnBrowserBusyChanged;

        GP4Editor.BusyChanged += OnBrowserBusyChanged;

        SelectedFileLabel.Text = path;

        OutputPathEntry.Text = LastUsedPathPreference.GetFolder(LastUsedPathKeys.PFS_OUTPUT);
    }

    #endregion Constructors

    #region Events

    /// <summary>
    /// Notifies the Shell When Document State Changes
    /// </summary>
    public event EventHandler? StateChanged;

    #endregion Events

    #region Properties

    /// <summary>
    /// Current Document Path
    /// </summary>
    public string FilePath => _selectedFilePath;

    /// <summary>
    /// Whether Document or Browser Processing Is Active
    /// </summary>
    public bool IsBusy => _isBusy || PFSBrowser.IsBusy || GP4Editor.IsBusy;

    /// <summary>
    /// Whether an Editable Document Can Be Saved
    /// </summary>
    public bool CanSave => !IsBusy && (_loadedSfo is not null || _loadedGp4 is not null);

    /// <summary>
    /// Whether Closing Will Neither Interrupt Work nor Discard Changes
    /// </summary>
    public bool CanCloseImmediately => !IsBusy && !IsModified
        && (_loadedSfo is null || !SFOEditor.HasPendingEdits)
        && (_loadedGp4 is null || !GP4Editor.HasPendingChanges);

    /// <summary>
    /// Whether Applied Document Changes Have Not Been Saved
    /// </summary>
    public bool IsModified => _sfoModified || _gp4Modified;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Confirms Discarding Applied Changes and Unapplied Inputs
    /// </summary>
    /// <returns>Whether Discarding Has Been Approved</returns>
    public Task<bool> ConfirmDiscardChangesAsync()
    {
        return !(IsModified || (_loadedSfo is not null && SFOEditor.HasPendingEdits)
            || (_loadedGp4 is not null && GP4Editor.HasPendingChanges))
            ? Task.FromResult(true)
            : _owner.CurrentDialogPage.DisplayAlertAsync("Unsaved changes",
                $"Discard changes to {Path.GetFileName(FilePath)}, including unapplied editor inputs?",
                "Discard", "Cancel");
    }

    /// <summary>
    /// Reads the Source Off the UI Thread and Displays Its Document
    /// </summary>
    /// <returns>Whether The Document Loaded Successfully</returns>
    public async Task<bool> OpenAsync()
    {
        string path = FilePath;

        return await RunOperationAsync("Reading file", async () =>
        {
            FileSummaryModel summary = await Task.Run(() => ReadFile(path));

            _loadedPkg = summary.PKG;

            _loadedGp4 = summary.GP4;

            _loadedPfsPath = summary.IsPFS ? path : null;

            _loadedSfo = summary.SFO;

            _sfoModified = false;

            _gp4Modified = false;

            _pfsBrowserLoaded = false;

            _editingBrowserKeys = false;

            _previousBrowserKeys = null;

            PFSBrowser.Clear();
            ShowDocument(summary);

            if (_loadedGp4 is not null)
            {
                OutputPathEntry.Text = LastUsedPathPreference.GetGP4OutputPath();
            }

            if (_loadedPfsPath is not null)
            {
                OutputPathEntry.Text = LastUsedPathPreference.GetFolder(LastUsedPathKeys.PFS_OUTPUT);
            }
        }, showLoadFailure: true);
    }

    #endregion Public Methods

    #region Event Handlers

    /// <summary>
    /// Synchronize Browser Operations with Document Controls
    /// </summary>
    /// <param name="sender">Browser</param>
    /// <param name="e">Event Arguments</param>
    private void OnBrowserBusyChanged(object? sender, EventArgs e)
    {
        if (!_isBusy)
        {
            SetControlsEnabled(!IsBusy);
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Remembers the Completed Output Path After Editing
    /// </summary>
    /// <param name="sender">Output Path Entry</param>
    /// <param name="e">Focus Change</param>
    private void OnOutputPathUnfocused(object? sender, FocusEventArgs e)
    {
        if (_loadedGp4 is not null)
        {
            LastUsedPathPreference.RememberGP4OutputPath(OutputPathEntry.Text);
        }
        else if (_loadedPfsPath is not null && Directory.Exists(OutputPathEntry.Text))
        {
            LastUsedPathPreference.Remember(LastUsedPathKeys.PFS_OUTPUT, OutputPathEntry.Text);
        }
    }

    /// <summary>
    /// Choose the Output Folder
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnBrowseOutputClicked(object? sender, EventArgs e)
    {
        if (_isBusy)
        {
            return;
        }

        _isBusy = true;

        SetControlsEnabled(false);
        StateChanged?.Invoke(this, EventArgs.Empty);

        try
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
            {
                throw new PlatformNotSupportedException("Selecting a folder requires Windows 10 or later.");
            }

            if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
            {
                throw new InvalidOperationException("The application window is not available.");
            }

            string initialFolder = _loadedGp4 is not null
                ? LastUsedPathPreference.GetGP4OutputFolder()
                : LastUsedPathPreference.GetFolder(LastUsedPathKeys.PFS_OUTPUT);

            string? folder = await NativePathPicker.PickFolderAsync(
                WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
                initialFolder
            );

            if (folder is not null)
            {
                if (_loadedGp4 is not null)
                {
                    LastUsedPathPreference.RememberGP4OutputPath(folder);
                }
                else
                {
                    LastUsedPathPreference.Remember(LastUsedPathKeys.PFS_OUTPUT, folder);
                }

                OutputPathEntry.Text = folder;
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Could not select an output folder: {ex.Message}";
        }
        finally
        {
            _isBusy = false;

            SetControlsEnabled(true);
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Save the Current SFO
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    public async Task SaveSFOAsync()
    {
        if (_isBusy || _loadedSfo is null)
        {
            return;
        }

        if (SFOEditor.HasPendingEdits)
        {
            _isBusy = true;

            SetControlsEnabled(false);
            StateChanged?.Invoke(this, EventArgs.Empty);

            try
            {
                await _owner.DisplayAlertAsync("Unapplied changes", "Use Add or Update before saving the SFO.", "OK");
            }
            finally
            {
                _isBusy = false;

                SetControlsEnabled(true);
                StateChanged?.Invoke(this, EventArgs.Empty);
            }

            return;
        }

        ParamSFO sfo = _loadedSfo;
        string path = _selectedFilePath;

        await RunOperationAsync("Saving SFO", async () =>
        {
            await Task.Run(() => SaveSFO(sfo, path));

            _sfoModified = false;

            SelectedFileLabel.Text = path;

            StateChanged?.Invoke(this, EventArgs.Empty);
        });
    }

    /// <summary>
    /// Mark the SFO as Modified
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnSFOChanged(object? sender, EventArgs e)
    {
        _sfoModified = true;

        SelectedFileLabel.Text = $"{_selectedFilePath} *";

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Show Document Information
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnInfoTabClicked(object? sender, EventArgs e)
    {
        ShowSection("Info");
    }

    /// <summary>
    /// Show Package Entries
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnEntriesTabClicked(object? sender, EventArgs e)
    {
        ShowSection("Entries");

        EnsureEntriesDisplayed();
    }

    /// <summary>
    /// Show Project Files
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnFilesTabClicked(object? sender, EventArgs e)
    {
        ShowSection("Files");

        if (
            !_pfsBrowserLoaded
            && (
                _loadedPkg is not null
                || _loadedPfsPath is not null
            )
        )
        {
            await LoadFileBrowserAsync();
        }
    }

    /// <summary>
    /// Displays the Key Fields Instead of the File Browser
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnChangeKeysClicked(object? sender, EventArgs e)
    {
        _previousBrowserKeys = (
            PasscodeEntry.Text, EKPFSEntry.Text, XTSDataEntry.Text, XTSTweakEntry.Text, _browserKeyMethod
        );

        _editingBrowserKeys = true;

        ShowSection("Files");
    }

    /// <summary>
    /// Returns to the Previously Loaded File Browser
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnReturnToFilesClicked(object? sender, EventArgs e)
    {
        if (_pfsBrowserLoaded)
        {
            if (_previousBrowserKeys is { } previous)
            {
                PasscodeEntry.Text = previous.Passcode;

                EKPFSEntry.Text = previous.EKPFS;

                XTSDataEntry.Text = previous.Data;

                XTSTweakEntry.Text = previous.Tweak;

                _browserKeyMethod = previous.Method;

                _previousBrowserKeys = null;
            }

            _editingBrowserKeys = false;

            ShowSection("Files");
        }
    }

    /// <summary>
    /// Reload the Selected Image's File Browser
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnReloadFilesClicked(object? sender, EventArgs e)
    {
        await LoadFileBrowserAsync();
    }

    /// <summary>
    /// Open the File Browser with the Entered Passcode
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnTryPasscodeClicked(object? sender, EventArgs e)
    {
        _browserKeyMethod = "Passcode";

        await LoadFileBrowserAsync();
    }

    /// <summary>
    /// Open the File Browser with the Entered EKPFS
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnTryEKPFSClicked(object? sender, EventArgs e)
    {
        _browserKeyMethod = "EKPFS";

        await LoadFileBrowserAsync();
    }

    /// <summary>
    /// Open the File Browser with the Entered XTS Keys
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnTryXTSClicked(object? sender, EventArgs e)
    {
        _browserKeyMethod = "XTS";

        await LoadFileBrowserAsync();
    }

    /// <summary>
    /// Show Package Metadata
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnSFOTabClicked(object? sender, EventArgs e)
    {
        ShowSection("SFO");
    }

    /// <summary>
    /// Show Package Validation
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private void OnValidateTabClicked(object? sender, EventArgs e)
    {
        ShowSection("Validate");
    }

    /// <summary>
    /// Validate Package Digests
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">Event Arguments</param>
    private async void OnValidateClicked(object? sender, EventArgs e)
    {
        if (_isBusy || _loadedPkg is null)
        {
            return;
        }

        PKGData pkg = _loadedPkg;
        string path = _selectedFilePath;

        ValidationResultsList.SelectedItem = null;

        ValidationResultsList.ItemsSource = null;

        ValidationDetails.Text = string.Empty;

        await RunOperationAsync("Checking PKG digests", async () =>
        {
            await using OperationProgressDialog dialog = new(_owner.CurrentDialogPage, "Checking PKG digests");

            IProgress<(double Fraction, string Message)> progress =
                new Progress<(double Fraction, string Message)>(value =>
                    dialog.Report($"{value.Message} ({value.Fraction:P1})", value.Fraction)
                );

            List<ValidationResultModel> results = await Task.Run(() =>
                ValidatePackage(pkg, path, progress, dialog.Token)
            );

            ValidationResultsList.ItemsSource = results;
        }, showInlineProgress: false);
    }

    /// <summary>
    /// Shows the Selected Check's Metadata and Final Result as Copyable Text
    /// </summary>
    /// <param name="sender">Validation List</param>
    /// <param name="e">Selection Change</param>
    private void OnValidationSelected(object? sender, SelectionChangedEventArgs e)
    {
        ValidationDetails.Text = ValidationResultsList.SelectedItem is ValidationResultModel result
            ? result.Details
            : string.Empty;
    }

    /// <summary>
    /// On Extract Clicked
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">E</param>
    private async void OnExtractClicked(object? sender, EventArgs e)
    {
        if (_isBusy || _loadedPkg is not PKGData pkg)
        {
            return;
        }

        await RunOperationAsync("Exporting GP4 project", async () =>
        {
            string? projectPath = await PickGP4ProjectAsync() ?? throw new OperationCanceledException();

            string outputDirectory = Path.GetDirectoryName(projectPath)
                ?? throw new InvalidOperationException("The export directory is unavailable.");

            if (string.Equals(Path.GetFullPath(projectPath), Path.GetFullPath(_selectedFilePath),
                StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException("The GP4 destination must not be the source package.");
            }

            string? passcode = _browserKeyMethod == "Passcode" ? PasscodeEntry.Text : null;
            byte[]? ekpfs = null;
            byte[]? data = null;
            byte[]? tweak = null;

            if (_browserKeyMethod == "EKPFS")
            {
                ekpfs = ParseBrowserKey(EKPFSEntry.Text?.Trim(), 32, "EKPFS");
            }
            else if (_browserKeyMethod == "XTS")
            {
                data = ParseBrowserKey(XTSDataEntry.Text?.Trim(), 16, "XTS data key");

                tweak = ParseBrowserKey(XTSTweakEntry.Text?.Trim(), 16, "XTS tweak key");
            }

            await using OperationProgressDialog dialog = new(_owner.CurrentDialogPage, "Exporting GP4 project");
            IProgress<(int Completed, int Total, string Message)> progress = new Progress<(int Completed, int Total, string Message)>(
                update => dialog.Report(
                    update.Message,
                    update.Total > 0 ? (double)update.Completed / update.Total : null
                )
            );

            await Task.Run(() =>
            {
                KeyDatabaseService database = KeyDatabaseService.Load();

                if (
                    ekpfs is null
                    && data is null
                    && _browserKeyMethod == "Automatic"
                )
                {
                    passcode = database.GetPasscode(pkg.Header.ContentID);

                    string? savedEKPFS = database.GetEKPFS(pkg.Header.ContentID);

                    if (savedEKPFS is not null)
                    {
                        ekpfs = ParseBrowserKey(savedEKPFS, 32, "Stored EKPFS");
                    }
                    else if (database.GetXTS(pkg.Header.ContentID, pkg.Header.PFS_image_digest)
                        is XTSKeyModel savedXts)
                    {
                        data = ParseBrowserKey(savedXts.Data, 16, "Stored XTS data key");

                        tweak = ParseBrowserKey(savedXts.Tweak, 16, "Stored XTS tweak key");
                    }
                }

                using MemoryMappedFile pkgFile = MemoryMappedFile.CreateFromFile(
                    _selectedFilePath, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);

                GP4Creators.CreateProjectFromPKG(
                    outputDirectory,
                    pkgFile,
                    passcode,
                    progress,
                    projectPath,
                    ekpfs,
                    data,
                    tweak,
                    dialog.Token
                );
            }, dialog.Token);
        }, showInlineProgress: false);
    }

    /// <summary>
    /// On Extract PFS Clicked
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">E</param>
    private async void OnExtractPFSClicked(object? sender, EventArgs e)
    {
        if (_loadedPfsPath is null)
        {
            return;
        }

        string? outputDirectory = OutputPathEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            StatusLabel.Text = "Enter an output folder before extracting";

            return;
        }

        _ = await RunOperationAsync("Extracting PFS image", async () =>
        {
            await using OperationProgressDialog dialog = new(_owner.CurrentDialogPage, "Extracting PFS image");
            IProgress<(int Completed, int Total, string Message)> progress = new Progress<(int Completed, int Total, string Message)>(
                update => dialog.Report(
                    update.Message,
                    update.Total > 0 ? (double)update.Completed / update.Total : null
                )
            );

            await Task.Run(() =>
            {
                using MemoryMappedFile pfsFile = MemoryMappedFile.CreateFromFile(_loadedPfsPath, FileMode.Open);
                using MemoryMappedViewAccessor accessor = pfsFile.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);

                PFSReader reader = accessor.ReadInt32(0) == Constants.MAGIC_PSFC_LE
                    ? new PFSReader(new PFSCReader(accessor))
                    : new PFSReader(accessor);

                PFSReaderFile[] files = [.. reader.GetURoot().GetAllFiles()];

                _ = Directory.CreateDirectory(outputDirectory);
                LastUsedPathPreference.Remember(LastUsedPathKeys.PFS_OUTPUT, outputDirectory);
                progress.Report((0, files.Length, $"Ready to extract {files.Length} file(s)"));

                for (int index = 0; index < files.Length; index++)
                {
                    dialog.Token.ThrowIfCancellationRequested();

                    PFSReaderFile file = files[index];
                    int separator = file.FullPath.IndexOf('/');

                    string relativePath = separator >= 0
                        ? file.FullPath[(separator + 1)..]
                        : file.Name;

                    string destination = Path.Combine(
                        outputDirectory,
                        relativePath.Replace('/', Path.DirectorySeparatorChar)
                    );

                    _ = Directory.CreateDirectory(Path.GetDirectoryName(destination)
                        ?? throw new InvalidOperationException("The destination directory could not be determined."));

                    progress.Report((index, files.Length, $"Extracting file {index + 1} of {files.Length}: {relativePath}"));
                    file.Save(destination, decompress: true, cancellationToken: dialog.Token);
                    progress.Report((index + 1, files.Length, $"Extracted file {index + 1} of {files.Length}: {relativePath}"));
                }
            }, dialog.Token);
        }, showInlineProgress: false);
    }

    /// <summary>
    /// On Build Clicked
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">E</param>
    private async void OnBuildClicked(object? sender, EventArgs e)
    {
        if (_loadedGp4 is null)
        {
            return;
        }

        await BuildProjectAsync(false);
    }

    /// <summary>
    /// On Build PFS Clicked
    /// </summary>
    /// <param name="sender">Sender</param>
    /// <param name="e">E</param>
    private async void OnBuildPFSClicked(object? sender, EventArgs e)
    {
        if (_loadedGp4 is null)
        {
            return;
        }

        await BuildProjectAsync(true);
    }

    #endregion Event Handlers

    #region Private Methods

    /// <summary>
    /// Save SFO Data Without Truncating the Original File
    /// </summary>
    /// <param name="sfo">SFO Data</param>
    /// <param name="path">Destination Path</param>
    private static void SaveSFO(ParamSFO sfo, string path)
    {
        string directory = Path.GetDirectoryName(path)
            ?? throw new InvalidOperationException("The SFO directory could not be determined.");

        string temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
        bool temporaryFileCreated = false;

        try
        {
            using (FileStream output = new(temporaryPath, FileMode.CreateNew, FileAccess.Write))
            {
                temporaryFileCreated = true;

                sfo.Write(output);
            }

            File.Move(temporaryPath, path, true);
        }
        finally
        {
            if (temporaryFileCreated && File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    /// <summary>
    /// Display the Loaded Document
    /// </summary>
    /// <param name="summary">File Summary</param>
    private void ShowDocument(FileSummaryModel summary)
    {
        SelectedFileLabel.Text = _selectedFilePath;

        SectionTabs.IsVisible = summary.GP4 is null;

        InfoTabButton.IsVisible = summary.SFO is null && summary.GP4 is null;

        EntriesTabButton.IsVisible = summary.PKG is not null;

        FilesTabButton.IsVisible = summary.GP4 is not null
            || summary.PKG is not null
            || summary.IsPFS;

        SFOTabButton.IsVisible = summary.SFO is not null
            || summary.PKG?.ParamSFO?.ParamSFO is not null;

        ValidateTabButton.IsVisible = summary.PKG is not null;

        ValidationResultsList.SelectedItem = null;

        ValidationResultsList.ItemsSource = null;

        ValidationDetails.Text = string.Empty;

        DetailsLabel.Text = summary.Details;

        byte[]? artwork = summary.Artwork;

        PackageArtwork.Source = artwork is null
            ? null
            : ImageSource.FromStream(() => new MemoryStream(artwork, false));

        PackageArtworkBorder.IsVisible = artwork is not null && summary.ArtworkError is null;

        ArtworkErrorLabel.Text = summary.ArtworkError;

        ArtworkErrorLabel.IsVisible = summary.ArtworkError is not null;

        ShowPackageInfo(summary);
        MainHeaderTree.SetHeader(summary.PKG?.Header);
        OuterHeaderTree.SetHeader(summary.OuterHeader);

        _outerHeaderError = summary.OuterHeaderError;

        InnerHeaderTree.SetHeader(null);
        ShowHeaderTab("Header");

        ResetPackageSFO();

        ShowSection(
            summary.SFO is not null
                ? "SFO"
                : summary.GP4 is not null
                    ? "Files"
                    : "Info"
        );

        ExtractButton.IsVisible = summary.PKG is not null;

        ExtractPFSButton.IsVisible = summary.IsPFS;

        BuildButton.IsVisible = summary.GP4 is not null;

        BuildPFSButton.IsVisible = summary.GP4 is not null;

        ResetEntries();

        if (summary.SFO is not null)
        {
            SFOEditor.Load(summary.SFO);
        }

        if (summary.GP4 is not null)
        {
            GP4Editor.Load(summary.GP4, _selectedFilePath);
        }

        UpdateGP4Counts();
    }

    /// <summary>
    /// Show the Selected Document Section
    /// </summary>
    /// <param name="section">Section Name</param>
    private void ShowSection(string section)
    {
        PasscodeEntry.IsVisible = _loadedPkg is not null && section == "Files" && _editingBrowserKeys;

        TryPasscodeButton.IsVisible = _loadedPkg is not null;

        InfoScroll.IsVisible = section == "Info";

        InfoPanel.IsVisible = section == "Info";

        PKGEntriesPanel.IsVisible = section == "Entries" && _loadedPkg is not null;

        ProjectPanel.IsVisible = section == "Files" && _loadedGp4 is not null;

        PFSPanel.IsVisible = section == "Files" && (_loadedPkg is not null || _loadedPfsPath is not null);

        BrowserKeysPanel.IsVisible = _editingBrowserKeys;

        BrowserFilesPanel.IsVisible = !_editingBrowserKeys && _pfsBrowserLoaded;

        ReturnToFilesButton.IsVisible = _pfsBrowserLoaded;

        PKGSFOPanel.IsVisible = section == "SFO" && _loadedPkg is not null;

        SFOEditor.IsVisible = section == "SFO" && _loadedSfo is not null;

        SFOEditorScroll.IsVisible = SFOEditor.IsVisible;

        ValidatePanel.IsVisible = section == "Validate" && _loadedPkg is not null;

        PackageExportPanel.IsVisible = _loadedPkg is not null && section == "Info";

        OperationsPanel.IsVisible = (_loadedGp4 is not null && section == "Files")
            || (_loadedPfsPath is not null && section == "Info");

        PKGHeaderPanel.IsVisible = section == "Info" && _loadedPkg is not null;

        InfoTabButton.FontAttributes = section == "Info" ? FontAttributes.Bold : FontAttributes.None;

        EntriesTabButton.FontAttributes = section == "Entries" ? FontAttributes.Bold : FontAttributes.None;

        FilesTabButton.FontAttributes = section == "Files" ? FontAttributes.Bold : FontAttributes.None;

        SFOTabButton.FontAttributes = section == "SFO" ? FontAttributes.Bold : FontAttributes.None;

        ValidateTabButton.FontAttributes = section == "Validate" ? FontAttributes.Bold : FontAttributes.None;

        (Button button, string name)[] buttonObjects = [
            (InfoTabButton, "Info"), (EntriesTabButton, "Entries"), (FilesTabButton, "Files"),
            (SFOTabButton, "SFO"), (ValidateTabButton, "Validate")
        ];

        foreach ((Button button, string name) in buttonObjects)
        {
            ApplyTabTheme(button, section == name);
        }

        if (PKGSFOPanel.IsVisible)
        {
            EnsurePackageSFODisplayed();
        }
    }

    /// <summary>
    /// Load the Current Package or Image File Browser
    /// </summary>
    /// <returns>Task Result</returns>
    private async Task LoadFileBrowserAsync()
    {
        if (_isBusy)
        {
            return;
        }

        string path = _selectedFilePath;
        PKGData? pkg = _loadedPkg;
        string method = _browserKeyMethod;
        string? passcode = PasscodeEntry.Text;
        string? ekpfsText = EKPFSEntry.Text?.Trim();
        string? dataText = XTSDataEntry.Text?.Trim();
        string? tweakText = XTSTweakEntry.Text?.Trim();
        bool browserAttempted = false;
        bool hadSnapshot = _pfsBrowserLoaded;
        string? databaseError = null;
        bool saveKey = method != "Automatic";

        if (hadSnapshot && !_editingBrowserKeys)
        {
            _previousBrowserKeys = (passcode, ekpfsText, dataText, tweakText, method);
        }

        if (
            method == "Automatic"
            && pkg is not null
            && !string.IsNullOrEmpty(passcode)
        )
        {
            method = "Passcode";
            saveKey = true;
        }

        _pfsBrowserLoaded = false;

        await RunOperationAsync(
            "Reading file system",
            async () =>
            {
                byte[]? ekpfs = null;
                byte[]? data = null;
                byte[]? tweak = null;

                if (method == "Automatic" && pkg is not null)
                {
                    try
                    {
                        KeyDatabaseService database = await Task.Run(() => KeyDatabaseService.Load());
                        string contentId = pkg.Header.ContentID;
                        string? savedPasscode = database.GetPasscode(contentId);
                        string? savedEKPFS = database.GetEKPFS(contentId);
                        XTSKeyModel? savedXts = database.GetXTS(contentId, pkg.Header.PFS_image_digest);

                        if (
                            savedPasscode is not null
                            && savedPasscode.Length == 32
                            && savedPasscode.All(character => character <= 127)
                            && pkg.CheckPasscode(savedPasscode)
                        )
                        {
                            method = "Passcode";
                            passcode = savedPasscode;
                            PasscodeEntry.Text = savedPasscode;
                        }
                        else if (
                            savedEKPFS is not null
                            && savedEKPFS.Length == 64
                            && savedEKPFS.All(Uri.IsHexDigit)
                            && pkg.CheckEKPFS(Convert.FromHexString(savedEKPFS))
                        )
                        {
                            method = "EKPFS";
                            ekpfsText = savedEKPFS;
                            EKPFSEntry.Text = savedEKPFS;
                        }
                        else if (savedXts is not null)
                        {
                            method = "XTS";
                            dataText = savedXts.Data;
                            tweakText = savedXts.Tweak;
                            XTSDataEntry.Text = dataText;
                            XTSTweakEntry.Text = tweakText;
                        }
                    }
                    catch (Exception ex) when (
                        ex is IOException
                            or UnauthorizedAccessException
                            or System.Text.Json.JsonException
                            or InvalidDataException
                    )
                    {
                        databaseError = $"Could not read the key database: {ex.Message}";
                    }
                }

                if (method == "Passcode")
                {
                    if (
                        pkg is null
                        || string.IsNullOrEmpty(passcode)
                        || passcode.Length != 32
                        || passcode.Any(character => character > 127)
                    )
                    {
                        throw new ArgumentException("Enter a 32-character ASCII package passcode.");
                    }

                    if (!pkg.CheckPasscode(passcode))
                    {
                        throw new ArgumentException("The package passcode is invalid.");
                    }
                }
                else if (method == "EKPFS")
                {
                    ekpfs = ParseBrowserKey(ekpfsText, 32, "EKPFS");

                    if (pkg is not null && !pkg.CheckEKPFS(ekpfs))
                    {
                        throw new ArgumentException("The EKPFS key does not match the package.");
                    }
                }
                else if (method == "XTS")
                {
                    data = ParseBrowserKey(dataText, 16, "XTS data key");
                    tweak = ParseBrowserKey(tweakText, 16, "XTS tweak key");
                }

                browserAttempted = true;

                if (pkg is null)
                {
                    _pfsBrowserLoaded = await PFSBrowser.OpenStandaloneAsync(path, ekpfs, data, tweak);
                }
                else if (method == "Passcode")
                {
                    _pfsBrowserLoaded = await PFSBrowser.OpenPKGWithPasscodeAsync(path, passcode);
                }
                else if (method == "Automatic")
                {
                    _pfsBrowserLoaded = await PFSBrowser.OpenPKGWithPasscodeAsync(path);
                }
                else
                {
                    _pfsBrowserLoaded = await PFSBrowser.OpenPKGAsync(path, ekpfs, data, tweak);
                }

                if (
                    _pfsBrowserLoaded
                    && pkg is not null
                    && saveKey
                )
                {
                    try
                    {
                        await Task.Run(() =>
                            {
                                KeyDatabaseService database = KeyDatabaseService.Load();
                                string contentId = pkg.Header.ContentID;

                                if (method == "Passcode" && passcode is not null)
                                {
                                    database.SetPasscode(contentId, passcode);
                                }
                                else if (method == "EKPFS" && ekpfs is not null)
                                {
                                    database.SetEKPFS(contentId, Convert.ToHexString(ekpfs));
                                }
                                else if (
                                    method == "XTS"
                                    && data is not null
                                    && tweak is not null
                                )
                                {
                                    database.SetXTS(
                                        contentId,
                                        pkg.Header.PFS_image_digest,
                                        Convert.ToHexString(data),
                                        Convert.ToHexString(tweak)
                                    );
                                }

                                database.Save();
                            }
                        );
                    }
                    catch (Exception ex) when (
                        ex is IOException
                        or UnauthorizedAccessException
                        or System.Text.Json.JsonException
                        or InvalidDataException
                    )
                    {
                        databaseError = "The file system opened, but the key database could"
                            + $" not be saved: {ex.Message}";
                    }
                }
            },
            showFileSystemFailure: true
        );

        bool opened = _pfsBrowserLoaded;

        // If the file system was already loaded, keep it loaded even if the new attempt failed.
        _pfsBrowserLoaded |= hadSnapshot;
        
        _editingBrowserKeys = !opened;

        if (opened)
        {
            _previousBrowserKeys = null;
        }

        ShowSection("Files");

        if (browserAttempted && PFSBrowser.ErrorMessage is string error)
        {
            StatusLabel.Text = $"Reading file system failed: {error}";
        }

        if (databaseError is not null)
        {
            StatusLabel.Text = $"{StatusLabel.Text} {databaseError}";
        }
    }

    /// <summary>
    /// Parse a Hexadecimal File Browser Key
    /// </summary>
    /// <param name="text">Hexadecimal Key</param>
    /// <param name="byteCount">Required Key Length In Bytes</param>
    /// <param name="name">Key Name</param>
    /// <returns>Decoded Key</returns>
    private static byte[] ParseBrowserKey(
        string? text,
        int byteCount,
        string name
    )
    {
        if (
            string.IsNullOrWhiteSpace(text)
            || text.Length != byteCount * 2
            || text.Any(character => !Uri.IsHexDigit(character))
        )
        {
            throw new ArgumentException($"{name} must contain exactly {byteCount * 2} hexadecimal characters.");
        }

        return Convert.FromHexString(text);
    }

    /// <summary>
    /// Validate Package Digests on a Worker Thread
    /// </summary>
    /// <param name="pkg">Package</param>
    /// <param name="path">Package Path</param>
    /// <param name="progress">Progress Reporter</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>Validation Results</returns>
    private static List<ValidationResultModel> ValidatePackage(
        PKGData pkg,
        string path,
        IProgress<(double Fraction, string Message)> progress,
        CancellationToken cancellationToken
    )
    {
        long completedBytes = 0;
        long totalWork = 1;
        long nextReport = 0;
        string message = "Preparing digest checks";

        using ProgressReadStream stream = new(
            path,
            count =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                completedBytes += count;

                long now = Environment.TickCount64;

                if (now < nextReport)
                {
                    return;
                }

                nextReport = now + 100;

                progress.Report((Math.Min((double)completedBytes / totalWork, 0.999), message));
            }
        );

        List<Validation> validations = [..
            new PKGValidator(pkg).Validations(stream).OrderBy(item => item.Location)
        ];

        List<ValidationResultModel> results = [];

        totalWork = validations.Sum(validation => checked(validation.ReadBytes + 1));

        progress.Report((0, message));

        foreach (Validation validation in validations)
        {
            cancellationToken.ThrowIfCancellationRequested();

            message = $"Checking {validation.Name}";

            Func<PKG.Enums.VALIDATION_RESULT> validate = validation.Validate
                ?? throw new InvalidOperationException($"Validation '{validation.Name}' has no callback.");

            results.Add(new ValidationResultModel(validation, validate()));

            completedBytes++;
        }

        progress.Report((1, "Digest checks finished"));

        return results;
    }

    /// <summary>
    /// Resolve Output File Path
    /// </summary>
    /// <param name="configuredPath">Configured Path</param>
    /// <param name="inputPath">Input Path</param>
    /// <param name="defaultFileName">Default File Name</param>
    /// <param name="extension">Extension</param>
    /// <returns>Resolved Output File Path</returns>
    private static string ResolveOutputFilePath(
        string? configuredPath,
        string inputPath,
        string defaultFileName,
        string extension
    )
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            return Path.Combine(Path.GetDirectoryName(inputPath) ?? Environment.CurrentDirectory, defaultFileName);
        }

        string path = configuredPath.Trim();

        if (Directory.Exists(path) || !Path.HasExtension(path))
        {
            return Path.Combine(path, defaultFileName);
        }

        return string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase)
            ? path
            : Path.ChangeExtension(path, extension);
    }

    /// <summary>
    /// Run Operation Async
    /// </summary>
    /// <param name="operation">Operation</param>
    /// <param name="work">Work</param>
    /// <param name="showLoadFailure">Whether To Show A File Loading Failure Dialog</param>
    /// <returns>Whether The Operation Completed Successfully</returns>
    private async Task<bool> RunOperationAsync(
        string operation,
        Func<Task> work,
        bool showLoadFailure = false,
        bool showFileSystemFailure = false,
        bool showInlineProgress = true
    )
    {
        if (_isBusy)
        {
            return false;
        }

        _isBusy = true;

        StateChanged?.Invoke(this, EventArgs.Empty);
        SetControlsEnabled(false);

        StatusLabel.Text = operation;
        ProgressPanel.IsVisible = showInlineProgress;
        ProgressLabel.Text = operation;
        WorkActivityIndicator.IsRunning = showInlineProgress;
        WorkActivityIndicator.IsVisible = showInlineProgress;
        WorkProgressBar.IsVisible = false;
        WorkProgressBar.Progress = 0;

        try
        {
            await work();

            WorkActivityIndicator.IsRunning = false;
            WorkActivityIndicator.IsVisible = false;
            WorkProgressBar.IsVisible = true;
            WorkProgressBar.Progress = 1;
            StatusLabel.Text = $"{operation} completed";

            return true;
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = $"{operation} cancelled";

            return false;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"{operation} failed: {ex.GetType().Name}: {ex.Message}";

            if (showLoadFailure)
            {
                await _owner.CurrentDialogPage.DisplayAlertAsync(
                    "File loading failed",
                    $"Could not open {Path.GetFileName(FilePath)}.\n\n{ex.Message}",
                    "OK"
                );
            }
            else if (showFileSystemFailure)
            {
                await _owner.CurrentDialogPage.DisplayAlertAsync(
                    "File system opening failed",
                    $"Could not open the file system in {Path.GetFileName(FilePath)}.\n\n{ex.Message}"
                        + "\n\nVerify that the passcode or keys match this image. XTS keys can have the correct"
                        + " format but still be incorrect. The image may also be damaged or unsupported."
                        + " You can change the keys and try again.",
                    "OK"
                );
            }

            return false;
        }
        finally
        {
            ProgressPanel.IsVisible = false;
            WorkActivityIndicator.IsRunning = false;
            WorkActivityIndicator.IsVisible = false;
            _isBusy = false;

            SetControlsEnabled(true);
            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Set Controls Enabled
    /// </summary>
    /// <param name="enabled">Enabled</param>
    private void SetControlsEnabled(bool enabled)
    {
        SectionTabs.IsEnabled = enabled;
        SFOEditor.IsEnabled = enabled;
        ProjectPanel.IsEnabled = enabled;
        PKGEntriesList.IsEnabled = enabled;

        OnPackageEntrySelected(PKGEntriesList, EventArgs.Empty);

        PFSBrowser.IsEnabled = enabled;
        ReloadFilesButton.IsEnabled = enabled;
        ChangeKeysButton.IsEnabled = enabled;
        ReturnToFilesButton.IsEnabled = enabled;
        TryPasscodeButton.IsEnabled = enabled;
        TryEKPFSButton.IsEnabled = enabled;
        TryXTSButton.IsEnabled = enabled;
        EKPFSEntry.IsEnabled = enabled;
        XTSDataEntry.IsEnabled = enabled;
        XTSTweakEntry.IsEnabled = enabled;
        ValidateButton.IsEnabled = enabled && _loadedPkg is not null;
        ValidationResultsList.IsEnabled = enabled;
        OutputPathEntry.IsEnabled = enabled;
        BrowseOutputButton.IsEnabled = enabled;
        PasscodeEntry.IsEnabled = enabled;
        ExtractButton.IsEnabled = enabled && _loadedPkg is not null;
        ExtractPFSButton.IsEnabled = enabled && _loadedPfsPath is not null;
        BuildButton.IsEnabled = enabled && _loadedGp4 is not null;
        BuildPFSButton.IsEnabled = enabled && _loadedGp4 is not null;
    }

    /// <summary>
    /// Read File
    /// </summary>
    /// <param name="path">Path</param>
    /// <returns>File Summary Result</returns>
    private static FileSummaryModel ReadFile(string path)
    {
        string extension = Path.GetExtension(path).ToLowerInvariant();
        using FileStream stream = File.OpenRead(path);

        switch (extension)
        {
            case ".pkg":
                {
                    PKGData pkg = new PKGReader(stream).ReadPKG();

                    ParamSFO sfo = pkg.ParamSFO?.ParamSFO
                        ?? throw new InvalidDataException("The package is missing param.sfo.");

                    string details = string.Empty;
                    PFSHeaderModel? outerHeader = null;
                    string? outerHeaderError = null;

                    try
                    {
                        if (
                            pkg.Header.PFS_image_size < Constants.HEX_400
                            || pkg.Header.PFS_image_offset > (ulong)stream.Length
                            || pkg.Header.PFS_image_size > (ulong)stream.Length - pkg.Header.PFS_image_offset
                        )
                        {
                            throw new InvalidDataException("The outer PFS header range is invalid.");
                        }

                        stream.Position = checked((long)pkg.Header.PFS_image_offset);

                        outerHeader = PFSHeaderModel.ReadFromStream(stream);
                    }
                    catch (Exception ex) when (ex is IOException or ArgumentException or OverflowException)
                    {
                        outerHeaderError = $"Could not read the outer PFS header: {ex.Message}";
                    }

                    byte[]? artwork = null;
                    string? artworkError = null;

                    try
                    {
                        artwork = PKGArtworkHelper.LoadIcon0(pkg, stream);
                    }
                    catch (Exception ex) when (ex is InvalidDataException or IOException or ArgumentException)
                    {
                        artworkError = $"Could not display package artwork: {ex.Message}";
                    }

                    return new FileSummaryModel(
                        details,
                        pkg,
                        null,
                        artwork: artwork,
                        artworkError: artworkError,
                        outerHeader: outerHeader,
                        outerHeaderError: outerHeaderError
                    );
                }
            case ".gp4":
                {
                    GP4Project project = GP4Project.ReadFrom(stream);

                    return new FileSummaryModel("GP4 project", null, project);
                }
            case ".sfo":
                {
                    if (stream.Length < 4)
                    {
                        throw new InvalidDataException("The SFO file is incomplete: its signature is missing or truncated.");
                    }

                    byte[] signature = new byte[4];

                    stream.ReadExactly(signature);

                    stream.Position = 0;

                    bool isSigned = signature.AsSpan().SequenceEqual("SCEC"u8);
                    ParamSFO sfo = ParamSFO.FromStream(stream);

                    string details = $"SFO metadata\n{string.Join(
                        "\n",
                        sfo.Values.Select(value => $"{value.Name}: {value}")
                    )}";

                    bool canEdit = !isSigned && CanSafelyEditSFO(stream, sfo);

                    if (isSigned)
                    {
                        details += "\n\nSigned SFO containers are read-only.";
                    }
                    else if (!canEdit)
                    {
                        details += "\n\nThis SFO contains data that cannot be preserved by the editor and is read-only.";
                    }

                    return new FileSummaryModel(details, null, null, sfo: canEdit ? sfo : null);
                }
            case ".pfs":
            case ".dat":
                {
                    byte[] signature = new byte[4];

                    stream.ReadExactly(signature);

                    stream.Position = 0;

                    if (signature.AsSpan().SequenceEqual("PFSC"u8))
                    {
                        return new FileSummaryModel("PFSC-compressed PFS image", null, null, true);
                    }

                    PFSHeaderModel header = PFSHeaderModel.ReadFromStream(stream);
                    string details = FormatFields("PFS image", header);

                    return new FileSummaryModel(details, null, null, true);
                }
            default:
                throw new NotSupportedException("Supported formats are PKG, GP4, SFO, PFS, and DAT.");
        }
    }

    /// <summary>
    /// Check Whether SFO Keys and Values Can Be Written Without Changing Their Bytes
    /// </summary>
    /// <param name="stream">Original SFO Stream</param>
    /// <param name="sfo">Parsed SFO</param>
    /// <returns>Whether The SFO Can Be Edited Safely</returns>
    private static bool CanSafelyEditSFO(Stream stream, ParamSFO sfo)
    {
        using BinaryReader reader = new(stream, Encoding.UTF8, leaveOpen: true);

        stream.Position = 8;

        int keyTableOffset = reader.ReadInt32();
        int dataTableOffset = reader.ReadInt32();
        int entryCount = reader.ReadInt32();

        if (
            keyTableOffset < 0
            || dataTableOffset < 0
            || entryCount != sfo.Values.Count
        )
        {
            return false;
        }

        for (int index = 0; index < entryCount; index++)
        {
            stream.Position = 0x14L + (0x10L * index);
            ushort keyOffset = reader.ReadUInt16();
            stream.Position += 2;

            int length = reader.ReadInt32();
            int maxLength = reader.ReadInt32();
            uint dataOffset = reader.ReadUInt32();
            ValueModel value = sfo.Values[index];
            byte[] key = Encoding.ASCII.GetBytes(value.Name);
            byte[] data = value.ToByteArray();
            long keyPosition = (long)keyTableOffset + keyOffset;
            long dataPosition = dataTableOffset + dataOffset;

            if (
                length != data.Length
                || maxLength < length
                || keyPosition + key.Length >= stream.Length
                || dataPosition > stream.Length
                || maxLength > stream.Length - dataPosition
            )
            {
                return false;
            }

            stream.Position = keyPosition;

            byte[] originalKey = reader.ReadBytes(key.Length);

            if (!originalKey.AsSpan().SequenceEqual(key) || reader.ReadByte() != 0)
            {
                return false;
            }

            stream.Position = dataPosition;

            byte[] originalData = reader.ReadBytes(length);

            if (!originalData.AsSpan().SequenceEqual(data))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Format Fields
    /// </summary>
    /// <param name="title">Title</param>
    /// <param name="value">Value</param>
    /// <returns>String Result</returns>
    private static string FormatFields(string title, object value)
    {
        IEnumerable<string> fields = value
            .GetType()
            .GetFields(BindingFlags.Instance | BindingFlags.Public)
            .Select(field => $"{field.Name}: {FormatValue(field.GetValue(value))}");

        return title + Environment.NewLine + string.Join(Environment.NewLine, fields);
    }

    /// <summary>
    /// Format Value
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>String Result</returns>
    private static string FormatValue(object? value)
    {
        return value is byte[] bytes
            ? Convert.ToHexString(bytes)
            : value?.ToString() ?? "(none)";
    }

    #endregion Private Methods

}
