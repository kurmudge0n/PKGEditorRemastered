using Microsoft.Maui.Controls;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Tools;

/// <summary>
/// Interactive Standalone PFS Key Derivation and First-Block XTS Debugger
/// </summary>
public partial class CryptoDebugView : ContentView
{

    #region Fields

    /// <summary>
    /// Current Source File
    /// </summary>
    private string? _path;

    /// <summary>
    /// Whether an Image Operation Is Running
    /// </summary>
    private bool _busy;

    /// <summary>
    /// Prevents Initialization Events From Reading Uninitialized Controls
    /// </summary>
    private readonly bool _initialized;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates an Initially Empty Crypto Debugger
    /// </summary>
    public CryptoDebugView()
    {
        InitializeComponent();

        _initialized = true;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Whether an Image Operation Is in Progress
    /// </summary>
    public bool IsBusy => _busy;

    #endregion Properties

    #region Events

    /// <summary>
    /// Raised When the Operation State Changes
    /// </summary>
    public event EventHandler? BusyChanged;

    #endregion Events

    #region Private Methods

    /// <summary>
    /// Returns to the Main Workspace When No Operation Is Running
    /// </summary>
    /// <param name="sender">Close Button</param>
    /// <param name="e">Click Event</param>
    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        if (_busy)
        {
            return;
        }

        SetBusy(true);

        try
        {
            _ = await Navigation.PopAsync(true);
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

    /// <summary>
    /// Opens a Standalone PFS Image and Displays Its Header and Raw First Block
    /// </summary>
    /// <param name="sender">Open Button</param>
    /// <param name="e">Click Event</param>
    private async void OnOpenPFSClicked(object? sender, EventArgs e)
    {
        if (_busy)
        {
            return;
        }

        SetBusy(true);

        try
        {
            if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
            {
                throw new InvalidOperationException("The application window is not available.");
            }

            List<string> files = await PackagePartsPicker.PickFilesAsync(
                WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
                "All files\0*.*\0\0",
                "Open a PFS image",
                LastUsedPathKeys.CRYPTO_INPUT,
                false
            );

            string? file = files.FirstOrDefault();

            if (file is null)
            {
                return;
            }

            (PFSHeaderModel header, string preview) = await Task.Run(() => ReadPreview(file, null, null, 0, 0));

            _path = file;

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

    /// <summary>
    /// Derives Tweak and Data Keys Whenever Complete Valid Inputs Are Supplied
    /// </summary>
    /// <param name="sender">Changed Entry</param>
    /// <param name="e">Text Change</param>
    private void OnDerivationInputChanged(object? sender, TextChangedEventArgs e)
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

            byte[] keys = Utilities.GeneratePFSCryptoKey(ekpfs, seed, index);

            TweakKeyEntry.Text = Convert.ToHexString(keys.AsSpan(0, 16));

            DataKeyEntry.Text = Convert.ToHexString(keys.AsSpan(16, 16));

            DerivationStatus.Text = "Keys derived. Reload to apply them";
        }
        catch (FormatException)
        {
            DerivationStatus.Text = "Keys and seed must contain complete hexadecimal bytes";
        }
    }

    /// <summary>
    /// Marks the Sector Preview as Requiring Reload
    /// </summary>
    /// <param name="sender">Changed Entry</param>
    /// <param name="e">Text Change</param>
    private void OnXTSInputChanged(object? sender, TextChangedEventArgs e)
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

    /// <summary>
    /// Reloads the First PFS Block Using the Supplied XTS Parameters
    /// </summary>
    /// <param name="sender">Reload Button</param>
    /// <param name="e">Click Event</param>
    private async void OnReloadClicked(object? sender, EventArgs e)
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

    /// <summary>
    /// Reads a Validated Header and First PFS Block Without Retaining File Handles
    /// </summary>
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
                _ = text.AppendLine();
            }

            _ = text.Append(buffer[index].ToString("X2"));
            _ = text.Append(' ');
        }

        return (header, text.ToString());
    }

    /// <summary>
    /// Formats the Public PFS Header Fields for Inspection
    /// </summary>
    /// <param name="header">PFS Header</param>
    /// <returns>Formatted Header</returns>
    private static string FormatHeader(PFSHeaderModel header)
    {
        StringBuilder text = new();

        AppendFields(text, header, string.Empty);

        return text.ToString();
    }

    /// <summary>
    /// Formats Nested Header Fields and Array Entries
    /// </summary>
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
                _ = text.AppendLine($"{indent}{field.Name}: {Convert.ToHexString(bytes)}");
            }
            else if (item is Array array)
            {
                _ = text.AppendLine($"{indent}{field.Name} ({array.Length}):");

                for (int index = 0; index < array.Length; index++)
                {
                    object? element = array.GetValue(index);

                    if (element is null)
                    {
                        continue;
                    }

                    _ = text.AppendLine($"{indent}  [{index}]:");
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
                _ = text.AppendLine($"{indent}{field.Name}:");
                AppendFields(text, item, $"{indent}  ");
            }
            else
            {
                _ = text.AppendLine($"{indent}{field.Name}: {item}");
            }
        }
    }

    /// <summary>
    /// Enables Native Text Selection, Copying, and Scrolling for a Read-Only Preview
    /// </summary>
    /// <param name="sender">Preview Editor</param>
    /// <param name="e">Event Arguments</param>
    private void OnPreviewHandlerChanged(object? sender, EventArgs e)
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

    /// <summary>
    /// Resets Both Previews After Their Updated Text Is Laid Out
    /// </summary>
    private async Task ResetPreviewScrollAsync()
    {
        await Task.Yield();

        ResetPreviewScroll(SectorPreview);

        ResetPreviewScroll(HeaderPreview);
    }

    /// <summary>
    /// Scrolls a Native Preview to Its First Line Without Moving the Page
    /// </summary>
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
                _ = scrollViewer.ChangeView(0, 0, null, true);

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

    /// <summary>
    /// Updates the UI and Notifies the Host About Operation State
    /// </summary>
    /// <param name="busy">Busy State</param>
    private void SetBusy(bool busy)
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

    /// <summary>
    /// Displays an Error in the Containing Page
    /// </summary>
    /// <param name="title">Error Title</param>
    /// <param name="message">Error Message</param>
    /// <returns>Dialog Task</returns>
    private async Task ShowErrorAsync(string title, string message)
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
