using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using System.IO.MemoryMappedFiles;
using System.Reflection;
using System.Text;

namespace PKGEditorRemastered.PKGEditor.Views.Tools;

/// <summary>Interactive standalone PFS key derivation and first-block XTS debugger.</summary>
public partial class CryptoDebugView : ContentView
{

    #region Fields

    /// <summary>Current source file.</summary>
    private string? _path;

    /// <summary>Whether an image operation is running.</summary>
    private bool _busy;

    /// <summary>Prevents initialization events from reading uninitialized controls.</summary>
    private readonly bool _initialized;

    #endregion Fields

    #region Constructors

    /// <summary>Creates an initially empty crypto debugger.</summary>
    public CryptoDebugView()
    {
        InitializeComponent();

        _initialized = true;
    }

    #endregion Constructors

    #region Properties

    /// <summary>Whether an image operation is in progress.</summary>
    public bool IsBusy => _busy;

    #endregion Properties

    #region Events

    /// <summary>Raised when the operation state changes.</summary>
    public event EventHandler? BusyChanged;

    #endregion Events

    #region Private Methods

    /// <summary>
    /// Returns To The Main Workspace When No Operation Is Running
    /// </summary>
    /// <param name="sender">Close Button</param>
    /// <param name="e">Click Event</param>
    private async void OnCloseClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_busy)
        {
            return;
        }

        SetBusy(true);

        try
        {
            await Navigation.PopAsync(true);
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Close crypto debugger failed", ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Opens a standalone PFS image and displays its header and raw first block.</summary>
    /// <param name="sender">Open Button</param>
    /// <param name="e">Click Event</param>
    private async void OnOpenPFSClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_busy)
        {
            return;
        }

        SetBusy(true);

        try
        {
            FileResult? file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Open a PFS image" });

            if (file is null)
            {
                return;
            }

            (PFSHeaderModel header, string preview) = await Task.Run(() => ReadPreview(file.FullPath, null, null, 0, 0));

            _path = file.FullPath;

            FileLabel.Text = _path;

            HeaderPreview.Text = FormatHeader(header);

            SectorPreview.Text = preview;

            SeedEntry.Text = header.Seed is null ? string.Empty : Convert.ToHexString(header.Seed);

            ReloadButton.IsEnabled = true;

            await ResetPreviewScrollAsync();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Open PFS failed", ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Derives tweak and data keys whenever complete valid inputs are supplied.</summary>
    /// <param name="sender">Changed Entry</param>
    /// <param name="e">Text Change</param>
    private void OnDerivationInputChanged(
        object? sender,
        TextChangedEventArgs e
    )
    {
        if (!_initialized)
        {
            return;
        }

        try
        {
            byte[] seed = Convert.FromHexString(SeedEntry.Text?.Trim() ?? string.Empty);
            byte[] ekpfs = Convert.FromHexString(EKPFSEntry.Text?.Trim() ?? string.Empty);

            if (
                seed.Length != 16
                || ekpfs.Length != 32
                || !uint.TryParse(IndexEntry.Text, out uint index)
            )
            {
                DerivationStatus.Text = "Enter a 16-byte seed, 32-byte EKPFS, and unsigned index";

                return;
            }

            byte[] keys = Crypto.PFSGenCryptoKey(ekpfs, seed, index);

            TweakKeyEntry.Text = Convert.ToHexString(keys.AsSpan(0, 16));

            DataKeyEntry.Text = Convert.ToHexString(keys.AsSpan(16, 16));

            DerivationStatus.Text = "Keys derived. Reload to apply them";
        }
        catch (FormatException)
        {
            DerivationStatus.Text = "Keys and seed must contain complete hexadecimal bytes";
        }
    }

    /// <summary>Marks the sector preview as requiring reload.</summary>
    /// <param name="sender">Changed Entry</param>
    /// <param name="e">Text Change</param>
    private void OnXTSInputChanged(
        object? sender,
        TextChangedEventArgs e
    )
    {
        if (
            _initialized
            && _path is not null
            && !_busy
        )
        {
            ReloadButton.IsEnabled = true;
        }
    }

    /// <summary>Reloads the first PFS block using the supplied XTS parameters.</summary>
    /// <param name="sender">Reload Button</param>
    /// <param name="e">Click Event</param>
    private async void OnReloadClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_busy || _path is null)
        {
            return;
        }

        SetBusy(true);

        try
        {
            byte[] data = Convert.FromHexString(DataKeyEntry.Text?.Trim() ?? string.Empty);
            byte[] tweak = Convert.FromHexString(TweakKeyEntry.Text?.Trim() ?? string.Empty);

            if (data.Length != 16 || tweak.Length != 16)
            {
                throw new InvalidDataException("Data and tweak keys must each be 16 bytes of hexadecimal.");
            }

            if (
                !uint.TryParse(StartEntry.Text, out uint start)
                || !uint.TryParse(SectorSizeEntry.Text, out uint size)
                || size < 16
                || size > 1024 * 1024
                || size % 16 != 0
            )
            {
                throw new InvalidDataException(
                    "Enter an unsigned start sector and a sector size from 16 to 1048576, divisible by 16."
                );
            }

            string path = _path;

            (PFSHeaderModel header, string preview) = await Task.Run(() => ReadPreview(path, data, tweak, start, size));

            HeaderPreview.Text = FormatHeader(header);

            SectorPreview.Text = preview;

            ReloadButton.IsEnabled = false;

            await ResetPreviewScrollAsync();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Reload failed", ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>Reads a validated header and first PFS block without retaining file handles.</summary>
    /// <param name="path">PFS Path</param>
    /// <param name="data">Optional Data Key</param>
    /// <param name="tweak">Optional Tweak Key</param>
    /// <param name="start">XTS Start Sector</param>
    /// <param name="sectorSize">XTS Sector Size</param>
    /// <returns>Header And Hex Preview</returns>
    private static (PFSHeaderModel Header, string Preview) ReadPreview(
        string path,
        byte[]? data,
        byte[]? tweak,
        uint start,
        uint sectorSize
    )
    {
        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);

        if (file.Length < 0x380)
        {
            throw new InvalidDataException("The PFS header is truncated.");
        }

        PFSHeaderModel header = PFSHeaderModel.ReadFromStream(file);

        if (
            header.BlockSize == 0
            || header.BlockSize > 16 * 1024 * 1024
            || (long)header.BlockSize * 2 > file.Length
        )
        {
            throw new InvalidDataException("The first PFS block is outside the file or is too large to preview.");
        }

        byte[] buffer = new byte[header.BlockSize];

        if (data is null || tweak is null)
        {
            file.Position = header.BlockSize;

            file.ReadExactly(buffer);
        }
        else
        {
            long end = (long)header.BlockSize * 2;
            long roundedEnd = checked((end + sectorSize - 1) / sectorSize * sectorSize);

            if (roundedEnd > file.Length)
            {
                throw new InvalidDataException("The XTS sectors required by this preview extend beyond the file.");
            }

            using MemoryMappedFile mapping = MemoryMappedFile.CreateFromFile(file, null, 0, MemoryMappedFileAccess.Read,
                HandleInheritability.None, true);

            using MemoryMappedViewAccessorExtended accessor = new(
                mapping.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read), true
            );

            using XTSDecryptReader reader = new(accessor, data, tweak, start, sectorSize);

            reader.Read(header.BlockSize, buffer, 0, buffer.Length);
        }

        StringBuilder text = new(buffer.Length * 3);

        for (int index = 0; index < buffer.Length; index++)
        {
            if (index > 0 && index % 16 == 0)
            {
                text.AppendLine();
            }

            text.Append(buffer[index].ToString("X2"));
            text.Append(' ');
        }

        return (header, text.ToString());
    }

    /// <summary>Formats the public PFS header fields for inspection.</summary>
    /// <param name="header">PFS Header</param>
    /// <returns>Formatted Header</returns>
    private static string FormatHeader(
        PFSHeaderModel header
    )
    {
        StringBuilder text = new();

        AppendFields(text, header, string.Empty);

        return text.ToString();
    }

    /// <summary>Formats nested header fields and array entries.</summary>
    /// <param name="text">Output Builder</param>
    /// <param name="value">Object To Format</param>
    /// <param name="indent">Indentation</param>
    private static void AppendFields(
        StringBuilder text,
        object value,
        string indent
    )
    {
        foreach (FieldInfo field in value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            object? item = field.GetValue(value);

            if (item is byte[] bytes)
            {
                text.AppendLine($"{indent}{field.Name}: {Convert.ToHexString(bytes)}");
            }
            else if (item is Array array)
            {
                text.AppendLine($"{indent}{field.Name} ({array.Length}):");

                for (int index = 0; index < array.Length; index++)
                {
                    object? element = array.GetValue(index);

                    if (element is null)
                    {
                        continue;
                    }

                    text.AppendLine($"{indent}  [{index}]:");
                    AppendFields(text, element, $"{indent}    ");
                }
            }
            else if (
                item is not null
                && !field.FieldType.IsPrimitive
                && !field.FieldType.IsEnum
                && item is not string
            )
            {
                text.AppendLine($"{indent}{field.Name}:");
                AppendFields(text, item, $"{indent}  ");
            }
            else
            {
                text.AppendLine($"{indent}{field.Name}: {item}");
            }
        }
    }

    /// <summary>Enables native text selection, copying, and scrolling for a read-only preview.</summary>
    /// <param name="sender">Preview Editor</param>
    /// <param name="e">Event Arguments</param>
    private void OnPreviewHandlerChanged(
        object? sender,
        EventArgs e
    )
    {
        if (sender is Editor { Handler.PlatformView: Microsoft.UI.Xaml.Controls.TextBox textBox })
        {
            textBox.IsReadOnly = true;

            textBox.IsEnabled = true;

            textBox.IsTabStop = true;

            Microsoft.UI.Xaml.Controls.ScrollViewer.SetVerticalScrollMode(
                textBox,
                Microsoft.UI.Xaml.Controls.ScrollMode.Enabled
            );

            Microsoft.UI.Xaml.Controls.ScrollViewer.SetVerticalScrollBarVisibility(
                textBox,
                Microsoft.UI.Xaml.Controls.ScrollBarVisibility.Visible
            );
        }
    }

    /// <summary>Resets both previews after their updated text is laid out.</summary>
    private async Task ResetPreviewScrollAsync()
    {
        await Task.Yield();

        ResetPreviewScroll(SectorPreview);

        ResetPreviewScroll(HeaderPreview);
    }

    /// <summary>Scrolls a native preview to its first line without moving the page.</summary>
    /// <param name="preview">Preview Editor</param>
    private static void ResetPreviewScroll(Editor preview)
    {
        preview.CursorPosition = 0;

        preview.SelectionLength = 0;

        if (preview.Handler?.PlatformView is not Microsoft.UI.Xaml.Controls.TextBox textBox)
        {
            throw new InvalidOperationException("The preview control is not available.");
        }

        textBox.UpdateLayout();

        Queue<Microsoft.UI.Xaml.DependencyObject> elements = new();

        elements.Enqueue(textBox);

        while (elements.Count > 0)
        {
            Microsoft.UI.Xaml.DependencyObject element = elements.Dequeue();

            if (element is Microsoft.UI.Xaml.Controls.ScrollViewer scrollViewer)
            {
                scrollViewer.ChangeView(0, 0, null, true);

                return;
            }

            int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(element);

            for (int index = 0; index < count; index++)
            {
                elements.Enqueue(Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(element, index));
            }
        }

        throw new InvalidOperationException("The preview scroll control is not available.");
    }

    /// <summary>Updates the UI and notifies the host about operation state.</summary>
    /// <param name="busy">Busy State</param>
    private void SetBusy(
        bool busy
    )
    {
        _busy = busy;

        CloseButton.IsEnabled = !busy;

        OpenButton.IsEnabled = !busy;

        SeedEntry.IsEnabled = !busy;

        EKPFSEntry.IsEnabled = !busy;

        IndexEntry.IsEnabled = !busy;

        DataKeyEntry.IsEnabled = !busy;

        TweakKeyEntry.IsEnabled = !busy;

        StartEntry.IsEnabled = !busy;

        SectorSizeEntry.IsEnabled = !busy;

        BusyIndicator.IsVisible = busy;

        BusyIndicator.IsRunning = busy;

        if (busy)
        {
            ReloadButton.IsEnabled = false;
        }
        else if (_path is not null)
        {
            ReloadButton.IsEnabled = true;
        }

        BusyChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Displays an error in the containing page.</summary>
    /// <param name="title">Error Title</param>
    /// <param name="message">Error Message</param>
    /// <returns>Dialog Task</returns>
    private async Task ShowErrorAsync(
        string title,
        string message
    )
    {
        if (Window?.Page is Page page)
        {
            await page.DisplayAlertAsync(title, message, "OK");
        }
        else
        {
            DerivationStatus.Text = $"{title}: {message}".TrimEnd('.', '?', '!');
        }
    }

    #endregion Private Methods

}
