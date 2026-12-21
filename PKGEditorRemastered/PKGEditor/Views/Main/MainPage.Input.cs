using Microsoft.Maui.Controls;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Views.Documents;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Main;

/// <summary>
/// Command-Line Opening and Native File Drag-and-Drop
/// </summary>
public partial class MainPage
{

    #region Fields

    /// <summary>
    /// Extensions Accepted by the Document Reader
    /// </summary>
    private static readonly string[] s_supportedDocumentExtensions = [".pkg", ".gp4", ".sfo", ".pfs", ".dat"];

    /// <summary>
    /// Whether Startup Arguments Have Been Processed
    /// </summary>
    private bool _startupOpened;

    #endregion Fields

    #region Protected Methods

    /// <summary>
    /// Opens Supported Files Passed on the Command Line Once the Window Is Ready
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_startupOpened)
        {
            return;
        }

        _startupOpened = true;

        foreach (string path in Environment.GetCommandLineArgs().Skip(1))
        {
            if (File.Exists(path))
            {
                await OpenDocumentPathAsync(path);
            }
        }
    }

    /// <summary>
    /// Hooks Native Windows File Drop Events After Page Creation
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        if (Handler?.PlatformView is Microsoft.UI.Xaml.FrameworkElement native)
        {
            native.AllowDrop = true;

            native.DragOver += OnNativeDragOver;

            native.Drop += OnNativeDrop;
        }
    }

    /// <summary>
    /// Removes Native File Drop Subscriptions Before Disconnecting the Page
    /// </summary>
    /// <param name="args">Handler Change</param>
    protected override void OnHandlerChanging(HandlerChangingEventArgs args)
    {
        if (args.OldHandler?.PlatformView is Microsoft.UI.Xaml.FrameworkElement native)
        {
            native.DragOver -= OnNativeDragOver;

            native.Drop -= OnNativeDrop;
        }

        base.OnHandlerChanging(args);
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Accepts Local File Drops While No Shell Operation Is Active
    /// </summary>
    /// <param name="sender">Native Page</param>
    /// <param name="e">Drag Event</param>
    private void OnNativeDragOver(object sender, Microsoft.UI.Xaml.DragEventArgs e)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            return;
        }

        e.AcceptedOperation = !_interactionBusy
            && e.DataView.Contains(Windows.ApplicationModel.DataTransfer.StandardDataFormats.StorageItems)
                ? Windows.ApplicationModel.DataTransfer.DataPackageOperation.Copy
                : Windows.ApplicationModel.DataTransfer.DataPackageOperation.None;
    }

    /// <summary>
    /// Opens Dropped Supported Files as Independent Documents
    /// </summary>
    /// <param name="sender">Native Page</param>
    /// <param name="e">Drop Event</param>
    private async void OnNativeDrop(object sender, Microsoft.UI.Xaml.DragEventArgs e)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            await DisplayAlertAsync("Unsupported platform", "File drops require Windows 10 or later.", "OK");

            return;
        }

        if (
            _interactionBusy
            || !e.DataView.Contains(Windows.ApplicationModel.DataTransfer.StandardDataFormats.StorageItems)
        )
        {
            return;
        }

        Microsoft.UI.Xaml.DragOperationDeferral deferral = e.GetDeferral();

        try
        {
            IReadOnlyList<Windows.Storage.IStorageItem> items = await e.DataView.GetStorageItemsAsync();

            foreach (Windows.Storage.IStorageItem item in items)
            {
                if (item is Windows.Storage.StorageFile file)
                {
                    await OpenDocumentPathAsync(file.Path);
                }
            }

            e.AcceptedOperation = Windows.ApplicationModel.DataTransfer.DataPackageOperation.Copy;
        }
        catch (Exception ex)
        {
            e.AcceptedOperation = Windows.ApplicationModel.DataTransfer.DataPackageOperation.None;

            await DisplayAlertAsync("Open dropped files failed", ex.Message, "OK");
        }
        finally
        {
            deferral.Complete();
        }
    }

    /// <summary>
    /// Opens a Supported Local Document or Focuses Its Existing Tab
    /// </summary>
    /// <param name="path">Local Document Path</param>
    private async Task OpenDocumentPathAsync(string path)
    {
        string fullPath = Path.GetFullPath(path);
        string extension = Path.GetExtension(fullPath);

        if (!s_supportedDocumentExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
        {
            await DisplayAlertAsync("Unsupported file", "Choose a PKG, GP4, SFO, PFS, or DAT file.", "OK");

            return;
        }

        LastUsedPathPreference.Remember(LastUsedPathKeys.DOCUMENT_OPEN, fullPath);

        DocumentView? existing = _documents.FirstOrDefault(document =>
            string.Equals(document.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)
        );

        if (existing is not null)
        {
            SelectDocument(existing);

            return;
        }

        DocumentView document = AddDocument(fullPath);

        if (!await document.OpenAsync())
        {
            RemoveDocument(document);
        }
    }

    #endregion Private Methods

}
