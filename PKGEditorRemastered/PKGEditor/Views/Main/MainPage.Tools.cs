using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Views.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Main;

/// <summary>
/// Provides the Original Package Tools
/// </summary>
public partial class MainPage
{
    /// <summary>
    /// Opens the Merge Workspace Without Starting a File Picker
    /// </summary>
    /// <param name="sender">Menu Item</param>
    /// <param name="e">Click Event</param>
    private async void OnCombinePKGPartsClicked(object? sender, EventArgs e)
    {
        if (_interactionBusy || _mergeOpen)
        {
            return;
        }

        SetInteractionBusy(true);

        try
        {
            MergePKGPartsView view = new(
                output => _documents.Any(document => string.Equals(
                    Path.GetFullPath(document.FilePath), output, StringComparison.OrdinalIgnoreCase
                ))
            );

            view.Closed += OnMergeClosed;

            view.IsEnabled = false;

            _mergeView = view;

            await Navigation.PushAsync(new ToolPage(view), true);

            _mergeOpen = true;

            view.IsEnabled = true;
        }
        catch (Exception ex)
        {
            _mergeView = null;

            _mergeOpen = false;

            SetInteractionBusy(false);
            await CurrentDialogPage.DisplayAlertAsync("Open merge failed", ex.Message, "OK");
        }
    }

    /// <summary>
    /// Restores Shell Interaction After the Merge Tool Closes
    /// </summary>
    /// <param name="sender">Merge View</param>
    /// <param name="e">Event Arguments</param>
    private void OnMergeClosed(object? sender, EventArgs e)
    {
        if (sender is MergePKGPartsView view)
        {
            view.Closed -= OnMergeClosed;
        }

        _mergeView = null;

        _mergeOpen = false;

        SetInteractionBusy(false);
    }

    /// <summary>
    /// Gets the Window Handle for Native File Pickers
    /// </summary>
    /// <returns>Window Handle</returns>
    private nint GetToolsWindowHandle()
    {
        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw new InvalidOperationException("The application window is not available.");
        }

        return WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
    }

    /// <summary>
    /// Applies PFS Creation Timestamps to Selected PKG and DAT Files
    /// </summary>
    /// <param name="sender">Menu Item</param>
    /// <param name="e">Click Event</param>
    private async void OnSetFileMetadataClicked(object? sender, EventArgs e)
    {
        if (_interactionBusy)
        {
            return;
        }

        SetInteractionBusy(true);

        Grid? overlay = null;

        try
        {
            List<string> selected = await PackagePartsPicker.PickFilesAsync(
                GetToolsWindowHandle(),
                "PKG/PFS Files (*.pkg, *.dat)\0*.pkg;*.dat\0\0",
                "Select files",
                LastUsedPathKeys.METADATA_INPUT
            );

            string[] paths = [.. selected];

            if (paths.Length == 0)
            {
                return;
            }

            ProgressBar bar = new()
            {
                Progress = 0,
                WidthRequest = 360
            };

            Label status = new()
            {
                Text = "Updating file metadata",
                TextColor = Colors.Black
            };

            overlay = CreateToolsProgress(status, bar);

            Progress<(int Done, string Path)> progress = new(
                value =>
                {
                    bar.Progress = (double)value.Done / paths.Length;

                    status.Text = $"Processed {value.Done} of {paths.Length}: {Path.GetFileName(value.Path)}";
                }
            );

            List<string> errors = await Task.Run(() => SetMetadata(paths, progress));

            if (errors.Count > 0)
            {
                string message = $"Updated {paths.Length - errors.Count} of {paths.Length}."
                    + $"\n\n{string.Join("\n", errors)}";

                await DisplayAlertAsync("Metadata results", message, "OK");
            }
            else
            {
                await DisplayAlertAsync("Metadata complete", $"Updated {paths.Length} file(s).", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Metadata failed", ex.Message, "OK");
        }
        finally
        {
            if (overlay is not null && Content is Grid root)
            {
                _ = root.Children.Remove(overlay);
            }

            SetInteractionBusy(false);
        }
    }

    /// <summary>
    /// Shows a Progress Overlay Independent of the Document Host
    /// </summary>
    /// <param name="status">Status Label</param>
    /// <param name="bar">Progress Bar</param>
    /// <returns>Overlay</returns>
    private Grid CreateToolsProgress(Label status, ProgressBar bar)
    {
        if (Content is not Grid root)
        {
            throw new InvalidOperationException("The application content is not available.");
        }

        VerticalStackLayout panel = new()
        {
            Padding = 24,
            Spacing = 12,
            BackgroundColor = Colors.White
        };

        panel.Children.Add(status);
        panel.Children.Add(bar);

        Grid overlay = new()
        {
            BackgroundColor = Color.FromRgba(0, 0, 0, 120)
        };

        panel.HorizontalOptions = LayoutOptions.Center;
        panel.VerticalOptions = LayoutOptions.Center;

        overlay.Children.Add(panel);
        Grid.SetRowSpan(overlay, 2);
        root.Children.Add(overlay);

        return overlay;
    }

    /// <summary>
    /// Updates Each File Separately and Records Every Failure
    /// </summary>
    /// <param name="paths">Selected Paths</param>
    /// <param name="progress">Progress Callback</param>
    /// <returns>Per-File Failures</returns>
    private static List<string> SetMetadata(string[] paths, IProgress<(int Done, string Path)> progress)
    {
        List<string> errors = [];

        for (int index = 0; index < paths.Length; index++)
        {
            string path = paths[index];

            try
            {
                DateTime timestamp;

                using (FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    string extension = Path.GetExtension(path);

                    if (extension.Equals(".pkg", StringComparison.OrdinalIgnoreCase))
                    {
                        HeaderModel pkg = new PKGReader(stream).ReadHeader();

                        if (
                            pkg.PFS_image_offset > (ulong)stream.Length
                            || (ulong)stream.Length - pkg.PFS_image_offset < 0x380
                        )
                        {
                            throw new InvalidDataException("The outer PFS header is outside the file.");
                        }

                        stream.Position = checked((long)pkg.PFS_image_offset);
                    }
                    else if (!extension.Equals(".dat", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException("Only PKG and DAT files are supported.");
                    }

                    if (stream.Length - stream.Position < 0x380)
                    {
                        throw new InvalidDataException("The PFS header is truncated.");
                    }

                    PFSHeaderModel header = PFSHeaderModel.ReadFromStream(stream);

                    timestamp = DateTimeOffset.FromUnixTimeSeconds(header.InodeBlockSignature.Time1Seconds).UtcDateTime;
                }

                File.SetCreationTimeUtc(path, timestamp);
                File.SetLastWriteTimeUtc(path, timestamp);
            }
            catch (Exception ex)
            {
                errors.Add($"{path}: {ex.Message} (timestamps may be partially updated)");
            }

            progress.Report((index + 1, path));
        }

        return errors;
    }
}
