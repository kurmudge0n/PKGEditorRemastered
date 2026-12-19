using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PFS.Readers;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Models;
using System.IO.MemoryMappedFiles;
using PKGData = PKGEditorRemastered.PKG.PKG;

namespace PKGEditorRemastered.PKGEditor.Views.PFSBrowser;

/// <summary>
/// Browses a read-only snapshot of a standalone PFS/PFSC image or a PKG's PFS images.
/// </summary>
/// <remarks>
/// Create and call this view on the MAUI UI thread. Await each open before opening or clearing
/// again. Reads and tree construction run on a worker; the busy indicator is indeterminate because
/// the underlying reader has no progress callbacks. Errors appear in the view and are rethrown.
/// The file and mapping are closed before an open completes; the displayed snapshot does not
/// track later file changes. On failure the previous snapshot remains visible. The view owns no
/// resources requiring disposal. Table sizes are raw inode size and compressed-size fields in bytes.
/// Selected-file exports reopen the snapshot source. This is a browser, not a validator; use only trusted
/// images with the existing readers.
/// </remarks>
public partial class PFSBrowserView : ContentView
{

    #region Fields

    /// <summary>
    /// Whether an open operation is in progress.
    /// </summary>
    private bool _busy;

    /// <summary>
    /// Root Directories In The Current Snapshot
    /// </summary>
    private List<PFSBrowserDirectoryModel> _roots = [];

    /// <summary>
    /// Source Of The Current Snapshot
    /// </summary>
    private PFSBrowserSourceModel? _source;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates an initially empty browser.
    /// </summary>
    public PFSBrowserView()
    {
        InitializeComponent();

        EntriesList.Configure(
            [
                new(
                    "Name",
                    nameof(PFSBrowserEntryModel.Name),
                    GridLength.Star,
                    nameof(PFSBrowserEntryModel.Name)
                ),

                new(
                    "Size",
                    nameof(PFSBrowserEntryModel.Size),
                    new GridLength(110),
                    nameof(PFSBrowserEntryModel.SizeBytes)
                ),

                new(
                    "Comp. Size",
                    nameof(PFSBrowserEntryModel.CompressedSize),
                    new GridLength(110),
                    nameof(PFSBrowserEntryModel.CompressedSizeBytes)
                )
            ],
            true
        );
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Expected error from the most recent image open, if any.
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// Whether The Browser Is Opening Or Exporting
    /// </summary>
    public bool IsBusy => _busy;

    /// <summary>
    /// Inner Header Of The Active Browser Snapshot
    /// </summary>
    internal PFSHeaderModel? InnerHeader { get; private set; }

    /// <summary>
    /// Browser Operation State Changed
    /// </summary>
    public event EventHandler? BusyChanged;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Reads a standalone PFS or PFSC-compressed PFS (including pfs_image.dat).
    /// </summary>
    /// <param name="path">Local image path.</param>
    /// <param name="ekpfs">Optional EKPFS key for encrypted images.</param>
    /// <param name="dataKey">Optional XTS data key; supply together with <paramref name="tweakKey"/> instead of EKPFS.</param>
    /// <param name="tweakKey">Optional XTS tweak key.</param>
    /// <returns>Whether the image was loaded.</returns>
    /// <remarks>
    /// Key inputs are copied. The reader does not authenticate keys or validate all file contents.
    /// </remarks>
    public Task<bool> OpenStandaloneAsync(
        string path,
        byte[]? ekpfs = null,
        byte[]? dataKey = null,
        byte[]? tweakKey = null
    ) => OpenAsync(path, false, ekpfs, dataKey, tweakKey, null);

    /// <summary>
    /// Reads the outer PFS in a PKG, and, when available, the inner PFSC image in pfs_image.dat.
    /// </summary>
    /// <param name="path">Local PKG path.</param>
    /// <param name="ekpfs">Optional EKPFS key for the outer PFS.</param>
    /// <param name="dataKey">Optional XTS data key; supply together with <paramref name="tweakKey"/> instead of EKPFS.</param>
    /// <param name="tweakKey">Optional XTS tweak key.</param>
    /// <returns>Whether the image was loaded.</returns>
    /// <remarks>
    /// Without explicit keys, encrypted images try the all-zero passcode and then the embedded
    /// fake-package key. Explicit keys are copied but not authenticated. Inner-image and fallback
    /// warnings are shown in the status label.
    /// </remarks>
    public Task<bool> OpenPKGAsync(
        string path,
        byte[]? ekpfs = null,
        byte[]? dataKey = null,
        byte[]? tweakKey = null
    ) => OpenAsync(path, true, ekpfs, dataKey, tweakKey, null);

    /// <summary>
    /// Reads a PKG using a passcode rather than explicit keys.
    /// </summary>
    /// <param name="path">Local PKG path.</param>
    /// <param name="passcode">A 32-character ASCII passcode, or null for the all-zero default.</param>
    /// <returns>Whether the image was loaded.</returns>
    /// <remarks>
    /// If the passcode does not match, the embedded fake-package EKPFS is tried and the fallback is
    /// reported. Failure to open an inner image is reported while the outer image remains browsable.
    /// An unencrypted outer image does not use or validate the supplied passcode.
    /// </remarks>
    public Task<bool> OpenPKGWithPasscodeAsync(
        string path,
        string? passcode = null
    ) => OpenAsync(path, true, null, null, null, passcode);

    /// <summary>
    /// Clears the snapshot. Must be called on the UI thread when no open is in progress.
    /// </summary>
    public void Clear()
    {
        EnsureAvailable();
        _roots.Clear();
        DirectoriesList.SetRoots(_roots);

        _source = null;

        EntriesList.SetItems([]);

        PathLabel.Text = string.Empty;

        StatusLabel.Text = string.Empty;

        ErrorMessage = null;

        InnerHeader = null;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Validates inputs, builds a snapshot off-thread, and publishes it on the UI thread.
    /// </summary>
    /// <param name="path">Local image path.</param>
    /// <param name="pkg">Whether the path identifies a PKG.</param>
    /// <param name="ekpfs">Optional EKPFS key.</param>
    /// <param name="dataKey">Optional XTS data key.</param>
    /// <param name="tweakKey">Optional XTS tweak key.</param>
    /// <param name="passcode">Optional PKG passcode.</param>
    /// <returns>Whether the snapshot was published.</returns>
    private async Task<bool> OpenAsync(
        string path,
        bool pkg,
        byte[]? ekpfs,
        byte[]? dataKey,
        byte[]? tweakKey,
        string? passcode
    )
    {
        EnsureAvailable();

        _busy = true;

        ErrorMessage = null;

        SetBusy(true);

        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            if (
                (dataKey is null) != (tweakKey is null)
                || (
                    ekpfs is not null
                    && dataKey is not null
                )
            )
            {
                throw new ArgumentException("Supply either EKPFS or both XTS data and tweak keys, not both.");
            }

            if (
                passcode is not null
                && (
                    passcode.Length != 32
                    || passcode.Any(character => character > 127)
                )
            )
            {
                throw new ArgumentException("The passcode must contain exactly 32 ASCII characters.", nameof(passcode));
            }

            if (
                passcode is not null
                && (
                    ekpfs is not null
                    || dataKey is not null
                )
            )
            {
                throw new ArgumentException("Supply a passcode or explicit keys, not both.");
            }

            byte[]? ekpfsCopy = ekpfs?.ToArray();
            byte[]? dataCopy = dataKey?.ToArray();
            byte[]? tweakCopy = tweakKey?.ToArray();
            FileInfo sourceFile = new(path);
            long sourceLength = sourceFile.Length;
            DateTime lastWriteTimeUtc = sourceFile.LastWriteTimeUtc;

            PFSBrowserResultModel result = await Task.Run(() =>
                ReadImages(path, pkg, ekpfsCopy, dataCopy, tweakCopy, passcode));

            sourceFile.Refresh();

            if (
                !sourceFile.Exists
                || sourceFile.Length != sourceLength
                || sourceFile.LastWriteTimeUtc != lastWriteTimeUtc
            )
            {
                throw new IOException("The source file changed while the file system was being loaded. Reload files.");
            }

            if (result.Error is not null)
            {
                ErrorMessage = result.Error;

                StatusLabel.Text = $"Could not open image: {result.Error}";

                return false;
            }

            if (result.Directories.Count == 0)
            {
                throw new InvalidDataException("The image did not contain a browsable directory.");
            }

            PFSBrowserDirectoryModel root = result.Directories[0];

            _source = new PFSBrowserSourceModel(
                path, pkg, ekpfsCopy, dataCopy, tweakCopy, passcode, sourceLength, lastWriteTimeUtc);

            InnerHeader = result.InnerHeader;

            _roots = [.. result.Directories.Where(directory => directory.Parent is null)];

            foreach (PFSBrowserDirectoryModel imageRoot in _roots)
            {
                imageRoot.IsExpanded = true;
            }

            DirectoriesList.SetRoots(_roots, pkg);
            RefreshDirectories(root);
            ShowDirectory(root);

            StatusLabel.Text = result.Warning ?? "Image loaded";

            return true;
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Could not open image: {ex.Message}";

            throw;
        }
        finally
        {
            _busy = false;

            SetBusy(false);
        }
    }

    /// <summary>
    /// Checks UI thread affinity and rejects overlapping operations.
    /// </summary>
    private void EnsureAvailable()
    {
        if (!MainThread.IsMainThread)
        {
            throw new InvalidOperationException("PFSBrowserView must be used on the UI thread.");
        }

        if (_busy)
        {
            throw new InvalidOperationException("An image is already being opened.");
        }
    }

    /// <summary>
    /// Updates the indeterminate progress indicator and interaction state.
    /// </summary>
    /// <param name="busy">Whether an open operation is in progress.</param>
    private void SetBusy(bool busy)
    {
        BusyIndicator.IsVisible = busy;

        BusyIndicator.IsRunning = busy;

        BusyChanged?.Invoke(this, EventArgs.Empty);

        DirectoriesList.IsEnabled = !busy;

        EntriesList.IsEnabled = !busy;

        UpdateEntryActions();

        if (busy)
        {
            StatusLabel.Text = "Reading image";
        }
    }

    /// <summary>
    /// Reads the image and creates detached rows on a worker thread.
    /// </summary>
    /// <param name="path">Local image path.</param>
    /// <param name="pkg">Whether the path identifies a PKG.</param>
    /// <param name="ekpfs">Optional EKPFS key.</param>
    /// <param name="data">Optional XTS data key.</param>
    /// <param name="tweak">Optional XTS tweak key.</param>
    /// <param name="passcode">Optional PKG passcode.</param>
    /// <returns>The detached directory snapshot and any warning.</returns>
    private static PFSBrowserResultModel ReadImages(
        string path,
        bool pkg,
        byte[]? ekpfs,
        byte[]? data,
        byte[]? tweak,
        string? passcode
    )
    {
        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        long length = file.Length;
        long offset = 0;
        long size = length;
        ulong flags = 0;

        if (pkg)
        {
            HeaderModel header = new PKGReader(file).ReadHeader();

            if (
                header.PFS_image_size == 0
                || header.PFS_image_offset > (ulong)length
                || header.PFS_image_size > (ulong)length - header.PFS_image_offset
            )
            {
                throw new InvalidDataException("The PKG outer PFS range is outside the file or empty.");
            }

            offset = checked((long)header.PFS_image_offset);

            size = checked((long)header.PFS_image_size);

            flags = header.PFS_flags;
        }

        if (size < Constants.HEX_30)
        {
            throw new InvalidDataException("The image is too small to contain a PFS or PFSC header.");
        }

        using MemoryMappedFile map = MemoryMappedFile.CreateFromFile(file, null, 0, MemoryMappedFileAccess.Read,
            HandleInheritability.None, leaveOpen: true);

        using MemoryMappedViewAccessor view = map.CreateViewAccessor(offset, size, MemoryMappedFileAccess.Read);
        bool pfsc = view.ReadInt32(0) == Constants.MAGIC_PSFC_LE;

        if (!pfsc && size < Constants.HEX_400)
        {
            throw new InvalidDataException("The image is too small to contain a PFS header.");
        }

        IMemoryReader image = pfsc ? new PFSCReader(view) : new MemoryMappedViewAccessorExtended(view);
        string? warning = null;

        if (
            pkg
            && ekpfs is null
            && data is null
        )
        {
            byte[] headerBytes = new byte[Constants.HEX_400];

            image.Read(0, headerBytes, 0, headerBytes.Length);

            using MemoryStream headerStream = new(headerBytes, writable: false);
            PFSHeaderModel pfsHeader = PFSHeaderModel.ReadFromStream(headerStream);

            if (pfsHeader.Mode.HasFlag(PFS_MODE.Encrypted))
            {
                PKGData package = new PKGReader(file).ReadPKG();
                string candidate = passcode ?? Constants.DEFAULT_CODE_KEY;

                if (package.CheckPasscode(candidate))
                {
                    ekpfs = Crypto.ComputeKeys(package.Header.content_id, candidate, 1);
                }
                else
                {
                    ekpfs = package.GetEKPFS();

                    if (ekpfs is null || !package.CheckEKPFS(ekpfs))
                    {
                        return new PFSBrowserResultModel([], null,
                            "No valid embedded key was recovered. Try the package passcode, EKPFS, or XTS keys");
                    }

                    warning = "The passcode did not match; the embedded EKPFS key was used";
                }
            }
            else if (passcode is not null)
            {
                warning = "The outer PFS is not encrypted; the supplied passcode was not used";
            }
        }

        PFSReader reader = new(image, flags, ekpfs, tweak, data);
        List<PFSBrowserDirectoryModel> directories = [];

        AddSnapshot(reader.GetURoot(), pkg ? "Outer PFS Image" : Path.GetFileName(path), directories, false);

        PFSHeaderModel? innerHeader = null;

        if (pkg && reader.GetFile(Constants.FILE_PFS_IMAGE_DAT) is PFSReaderFile innerFile)
        {
            try
            {
                PFSReader inner = new(new PFSCReader(innerFile.GetView()));

                innerHeader = inner.Header;

                List<PFSBrowserDirectoryModel> innerDirectories = [];

                AddSnapshot(inner.GetURoot(), "Inner PFS Image", innerDirectories, true);
                directories.AddRange(innerDirectories);
            }
            catch (Exception ex)
            {
                warning = JoinWarnings(warning, $"Outer PFS loaded; inner PFS could not be opened: {ex.Message}");
            }
        }
        else if (pkg)
        {
            warning = JoinWarnings(warning, $"Outer PFS loaded; no inner {Constants.FILE_PFS_IMAGE_DAT} was found");
        }

        return new PFSBrowserResultModel(directories, warning, innerHeader: innerHeader);
    }

    /// <summary>
    /// Combines independent warnings without hiding either.
    /// </summary>
    /// <param name="first">The existing warning, if any.</param>
    /// <param name="second">The additional warning.</param>
    /// <returns>The combined warning text.</returns>
    private static string JoinWarnings(string? first, string second) => first is null ? second : first + " " + second;

    /// <summary>
    /// Builds a sorted, depth-first directory list and immediate child rows.
    /// </summary>
    /// <param name="source">The source PFS root.</param>
    /// <param name="name">The displayed image name.</param>
    /// <param name="directories">The destination directory list.</param>
    /// <param name="isInnerImage">Whether This Is The Inner Image</param>
    private static void AddSnapshot(
        PFSReaderDir source,
        string name,
        List<PFSBrowserDirectoryModel> directories,
        bool isInnerImage
    )
    {
        PFSBrowserDirectoryModel root = new(name, name + "/", 0, isInnerImage, string.Empty);
        Stack<(PFSReaderDir Source, PFSBrowserDirectoryModel Target, int Depth)> pending = new();

        pending.Push((source, root, 0));

        while (pending.TryPop(out (PFSReaderDir Source, PFSBrowserDirectoryModel Target, int Depth) item))
        {
            directories.Add(item.Target);

            List<(PFSReaderDir Source, PFSBrowserDirectoryModel Target, int Depth)> children = [];

            foreach (PFSReaderNode child in item.Source.Children.OrderBy(node => node is PFSReaderFile)
                .ThenBy(node => node.Name, StringComparer.OrdinalIgnoreCase))
            {
                if (child is PFSReaderDir dir)
                {
                    string relativePath = item.Target.RelativePath + child.Name + "/";

                    PFSBrowserDirectoryModel directory = new(
                        child.Name, item.Target.Path + child.Name + "/", item.Depth + 1,
                        isInnerImage, relativePath, item.Target);

                    item.Target.Children.Add(directory);

                    item.Target.Entries.Add(new PFSBrowserEntryModel(
                        "[DIR] " + child.Name, string.Empty, string.Empty, directory, isInnerImage, relativePath));

                    children.Add((dir, directory, item.Depth + 1));
                }
                else if (child is PFSReaderFile)
                {
                    item.Target.Entries.Add(new PFSBrowserEntryModel(child.Name,
                        child.Size.ToString("N0"), child.CompressedSize.ToString("N0"), null,
                        isInnerImage, item.Target.RelativePath + child.Name, child.Size, child.CompressedSize));
                }
            }

            for (int index = children.Count - 1; index >= 0; index--)
            {
                pending.Push(children[index]);
            }
        }
    }

    /// <summary>
    /// Rebuilds The Visible Directory Rows And Restores Selection
    /// </summary>
    /// <param name="selected">Directory To Select</param>
    private void RefreshDirectories(PFSBrowserDirectoryModel selected)
    {
        DirectoriesList.SelectDirectory(selected);
    }

    /// <summary>
    /// Displays Only The Immediate Files Of The Selected Directory
    /// </summary>
    /// <param name="directory">The directory to display.</param>
    private void ShowDirectory(PFSBrowserDirectoryModel directory)
    {
        EntriesList.SetItems(directory.Entries.Where(entry => entry.Directory is null));

        PathLabel.Text = directory.Path;

        UpdateEntryActions();
    }

    /// <summary>
    /// Displays the directory selected in the hierarchy.
    /// </summary>
    /// <param name="sender">The directory list.</param>
    /// <param name="e">The selection change.</param>
    private void OnDirectorySelected(object? sender, EventArgs e)
    {
        if (DirectoriesList.SelectedDirectory is PFSBrowserDirectoryModel directory)
        {
            ShowDirectory(directory);
        }
    }

    /// <summary>
    /// Updates Export Availability When File Selection Changes
    /// </summary>
    /// <param name="sender">The entry list.</param>
    /// <param name="e">The selection change.</param>
    private void OnEntrySelected(object? sender, EventArgs e)
    {
        UpdateEntryActions();
    }

    /// <summary>
    /// Updates actions for the current entry selection.
    /// </summary>
    private void UpdateEntryActions()
    {
        IList<object> selection = EntriesList.SelectedItems;

        ExportButton.IsEnabled = !_busy && _source is not null
            && selection.Any(item => item is PFSBrowserEntryModel { Directory: null });

        ExportRawButton.IsEnabled = ExportButton.IsEnabled;

        ExportDirectoryButton.IsEnabled = !_busy && _source is not null && DirectoriesList.SelectedDirectory is not null;
    }

    /// <summary>
    /// Exports the selected files on a worker thread.
    /// </summary>
    /// <param name="sender">The export button.</param>
    /// <param name="e">The click event arguments.</param>
    private async void OnExportClicked(object? sender, EventArgs e)
    {
        List<PFSBrowserEntryModel> entries = [.. EntriesList.SelectedItems
            .OfType<PFSBrowserEntryModel>()
            .Where(entry => entry.Directory is null)];

        await ExportFileEntriesAsync(entries, true);
    }

    /// <summary>
    /// Exports Selected File Snapshots In Decoded Or Stored Form
    /// </summary>
    /// <param name="entries">Selected Files</param>
    /// <param name="decompress">Whether To Decode Compressed Files</param>
    private async Task ExportFileEntriesAsync(List<PFSBrowserEntryModel> entries, bool decompress)
    {
        if (
            _busy
            || _source is not PFSBrowserSourceModel source
            || entries.Count == 0
        )
        {
            return;
        }

        string? previousStatus = StatusLabel.Text;
        int completed = 0;
        string? currentFile = null;

        _busy = true;

        SetBusy(true);

        StatusLabel.Text = "Choose an export destination";

        try
        {
            List<(string Path, bool Overwrite)>? destinations = await ChooseExportDestinationsAsync(entries, source);

            if (destinations is null)
            {
                StatusLabel.Text = previousStatus;

                return;
            }

            PFSSourceModel identity = new(Path.GetFullPath(source.Path), source.Length, source.LastWriteTimeUtc);
            string? warning = null;

            for (int index = 0; index < entries.Count; index++)
            {
                PFSBrowserEntryModel entry = entries[index];

                currentFile = entry.Name;

                StatusLabel.Text = $"Exporting {index + 1} of {entries.Count}: {entry.Name}";

                string? fileWarning = await PFSFileExporter.ExportAsync(
                    source.Path,
                    source.IsPackage,
                    source.EKPFS,
                    source.DataKey,
                    source.TweakKey,
                    source.Passcode,
                    entry.IsInnerImage,
                    entry.RelativePath,
                    destinations[index].Path,
                    decompress,
                    destinations[index].Overwrite,
                    identity
                );

                completed++;

                warning ??= fileWarning;
            }

            StatusLabel.Text = $"Exported {completed} file(s)";

            if (warning is not null)
            {
                StatusLabel.Text += $" {warning.TrimEnd('.', '?', '!')}";
            }
        }
        catch (Exception ex)
        {
            string detail = currentFile is null ? string.Empty : $" '{currentFile}'";

            StatusLabel.Text = $"Could not export{detail}: {ex.Message} ({completed} of {entries.Count} completed)";
        }
        finally
        {
            _busy = false;

            SetBusy(false);
        }
    }

    /// <summary>
    /// Chooses and validates destinations for all selected files before writing any output.
    /// </summary>
    /// <param name="entries">Selected Files</param>
    /// <param name="source">Snapshot Source</param>
    /// <returns>Destinations And Overwrite Approvals, Or Null When Cancelled</returns>
    private async Task<List<(string Path, bool Overwrite)>?> ChooseExportDestinationsAsync(
        List<PFSBrowserEntryModel> entries,
        PFSBrowserSourceModel source
    )
    {
        if (entries.Count == 1)
        {
            (string Path, bool Overwrite)? destination = await ChooseExportDestinationAsync(entries[0], source);

            return destination is null ? null : [destination.Value];
        }

        Element? element = this;

        while (element is not null && element is not Page)
        {
            element = element.Parent;
        }

        Page page = element as Page ?? throw new InvalidOperationException("The application page is not available.");
        string? folder = await ChooseExportFolderAsync();

        if (folder is null)
        {
            return null;
        }

        List<(string Path, bool Overwrite)> destinations = [];
        HashSet<string> paths = new(StringComparer.OrdinalIgnoreCase);
        int existing = 0;

        foreach (PFSBrowserEntryModel entry in entries)
        {
            string name = entry.Name;

            if (
                string.IsNullOrWhiteSpace(name)
                || name is Constants.DOT or Constants.DOT_DOT
                || name.EndsWith(' ')
                || name.EndsWith('.')
                || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
            )
            {
                throw new IOException($"'{name}' is not a valid Windows file name.");
            }

            string destination = Path.GetFullPath(Path.Combine(folder, name));

            if (string.Equals(destination, Path.GetFullPath(source.Path), StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException("A destination cannot be the source package or image.");
            }

            if (!paths.Add(destination))
            {
                throw new IOException($"More than one selected file maps to '{name}'.");
            }

            if (Directory.Exists(destination))
            {
                throw new IOException($"A directory named '{name}' already exists in the destination.");
            }

            bool overwrite = File.Exists(destination);

            existing += overwrite ? 1 : 0;

            destinations.Add((destination, overwrite));
        }

        if (
            existing > 0
            && !await page.DisplayAlertAsync(
                "Replace files?",
                $"{existing} selected file(s) already exist in the destination. Replace them?",
                "Replace",
                "Cancel"
            )
        )
        {
            return null;
        }

        return destinations;
    }

    /// <summary>
    /// Choose A Destination Without Creating Or Replacing A File
    /// </summary>
    /// <param name="entry">Selected File</param>
    /// <param name="source">Snapshot Source</param>
    /// <returns>Destination And Overwrite Approval, Or Null When Cancelled</returns>
    private async Task<(string Path, bool Overwrite)?> ChooseExportDestinationAsync(
        PFSBrowserEntryModel entry,
        PFSBrowserSourceModel source
    )
    {
        Element? element = this;

        while (element is not null && element is not Page)
        {
            element = element.Parent;
        }

        Page page = element as Page ?? throw new InvalidOperationException("The application page is not available.");

        string? fileName = await page.DisplayPromptAsync(
            "Export file", "Save file as:", "Choose folder", "Cancel", initialValue: entry.Name);

        if (fileName is null)
        {
            return null;
        }

        if (
            string.IsNullOrWhiteSpace(fileName)
            || fileName is Constants.DOT or Constants.DOT_DOT
            || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
        )
        {
            throw new ArgumentException("Enter a valid file name without a path.");
        }

        string? folder = await ChooseExportFolderAsync();

        if (folder is null)
        {
            return null;
        }

        string destination = Path.GetFullPath(Path.Combine(folder, fileName));

        if (string.Equals(destination, Path.GetFullPath(source.Path), StringComparison.OrdinalIgnoreCase))
        {
            throw new IOException("The destination cannot be the source package or image.");
        }

        bool overwrite = File.Exists(destination);

        if (
            overwrite
            && !await page.DisplayAlertAsync(
                "Replace file?",
                $"A file named '{fileName}' already exists. Replace it?",
                "Replace",
                "Cancel"
            )
        )
        {
            return null;
        }

        return (destination, overwrite);
    }

    /// <summary>
    /// Prompts for an existing output folder without creating files.
    /// </summary>
    /// <returns>Folder Path, Or Null When Cancelled</returns>
    private async Task<string?> ChooseExportFolderAsync()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            throw new PlatformNotSupportedException("Selecting a folder requires Windows 10 or later.");
        }

        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw new InvalidOperationException("The application window is not available.");
        }

        Windows.Storage.Pickers.FolderPicker picker = new();

        picker.FileTypeFilter.Add("*");

        WinRT.Interop.InitializeWithWindow.Initialize(
            picker,
            WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow)
        );

        Windows.Storage.StorageFolder? folder = await picker.PickSingleFolderAsync();

        return folder?.Path;
    }

    #endregion Private Methods

}
