using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Views.Documents;
using PKGEditorRemastered.PKGEditor.Views.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Main;

/// <summary>
/// Hosts Independent Open Documents and Their File Menu
/// </summary>
public partial class MainPage : ContentPage
{

    #region Fields

    /// <summary>
    /// Open Documents
    /// </summary>
    private readonly List<DocumentView> _documents = [];

    /// <summary>
    /// Document Tab Buttons
    /// </summary>
    private readonly Dictionary<DocumentView, Button> _tabs = [];

    /// <summary>
    /// Active Document
    /// </summary>
    private DocumentView? _activeDocument;

    /// <summary>
    /// Whether a Shell or Crypto Operation Is Active
    /// </summary>
    private bool _interactionBusy;

    /// <summary>
    /// Most Recently Opened Crypto Tool
    /// </summary>
    private CryptoDebugView? _cryptoDebugger;

    /// <summary>
    /// Currently Open Merge Tool
    /// </summary>
    private MergePKGPartsView? _mergeView;

    /// <summary>
    /// Whether the Merge Tool Is Open
    /// </summary>
    private bool _mergeOpen;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates the Document Shell and Original Menu Commands
    /// </summary>
    public MainPage()
    {
        InitializeComponent();
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Whether the Window Can Close Without Interrupting Work or Discarding Edits
    /// </summary>
    public bool CanCloseImmediately => (!_interactionBusy || _mergeOpen && _mergeView is { IsBusy: false })
        && _documents.All(document => document.CanCloseImmediately);

    /// <summary>
    /// The Visible Page That Owns Application Dialogs
    /// </summary>
    internal Page CurrentDialogPage => Navigation.NavigationStack.Count > 0 ? Navigation.NavigationStack[^1] : this;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Confirms Discarding Unsaved Changes Before Closing the Window
    /// </summary>
    /// <returns>Whether Every Document Has Approved Closing</returns>
    public async Task<bool> ConfirmWindowCloseAsync()
    {
        if (
            (
                _interactionBusy
                && !(_mergeOpen && _mergeView is { IsBusy: false })
            )
            || _documents.Any(document => document.IsBusy)
        )
        {
            await CurrentDialogPage.DisplayAlertAsync("Operation in progress", "Wait for the current operation to finish.", "OK");

            return false;
        }

        bool mergeWasOpen = _mergeOpen;

        SetInteractionBusy(true);

        bool approved = false;

        try
        {
            foreach (DocumentView document in _documents)
            {
                if (!await document.ConfirmDiscardChangesAsync())
                {
                    return false;
                }
            }

            approved = !_documents.Any(document => document.IsBusy);

            return approved;
        }
        finally
        {
            if (!approved)
            {
                SetInteractionBusy(mergeWasOpen);
            }
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Chooses and Opens a Supported Document
    /// </summary>
    /// <param name="sender">Open Command</param>
    /// <param name="e">Click Event</param>
    private async void OnOpenFileClicked(object? sender, EventArgs e)
    {
        if (_interactionBusy)
        {
            return;
        }

        string? file;

        SetInteractionBusy(true);

        try
        {
            List<string> selected = await PackagePartsPicker.PickFilesAsync(
                GetToolsWindowHandle(),
                "Supported files\0*.pkg;*.gp4;*.sfo;*.pfs;*.dat\0\0",
                "Open a supported file",
                LastUsedPathKeys.DOCUMENT_OPEN,
                false
            );

            file = selected.FirstOrDefault();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Open failed", ex.Message, "OK");

            return;
        }
        finally
        {
            SetInteractionBusy(false);
        }

        if (file is null)
        {
            return;
        }

        await OpenDocumentPathAsync(file);
    }

    /// <summary>
    /// Saves the Current Editable Document
    /// </summary>
    /// <param name="sender">Save Command</param>
    /// <param name="e">Click Event</param>
    private async void OnSaveSFOClicked(object? sender, EventArgs e)
    {
        if (!_interactionBusy && _activeDocument is { CanSave: true } document)
        {
            await document.SaveDocumentAsync();
        }
    }

    /// <summary>
    /// Closes the Active Document After Confirming Unsaved Changes
    /// </summary>
    /// <param name="sender">Close Command</param>
    /// <param name="e">Click Event</param>
    private async void OnCloseFileClicked(object? sender, EventArgs e)
    {
        if (_interactionBusy || _activeDocument is not { IsBusy: false } document)
        {
            return;
        }

        SetInteractionBusy(true);

        try
        {
            if (!await document.ConfirmDiscardChangesAsync())
            {
                return;
            }

            RemoveDocument(document);
        }
        finally
        {
            SetInteractionBusy(false);
        }
    }

    /// <summary>
    /// Removes a Document and Selects a Remaining Tab When Necessary
    /// </summary>
    /// <param name="document">Document To Remove</param>
    private void RemoveDocument(DocumentView document)
    {
        int index = _documents.IndexOf(document);

        document.StateChanged -= OnDocumentStateChanged;

        DocumentHost.Children.Remove(document);

        DocumentTabs.Children.Remove(_tabs[document]);

        _ = _tabs.Remove(document);

        _documents.RemoveAt(index);

        if (_activeDocument == document)
        {
            SelectDocument(_documents.Count == 0 ? null : _documents[Math.Min(index, _documents.Count - 1)]);
        }
        else
        {
            RefreshShell();
        }
    }

    /// <summary>
    /// Refreshes Tabs and Menu State After a Document Change
    /// </summary>
    /// <param name="sender">Document</param>
    /// <param name="e">State Change</param>
    private void OnDocumentStateChanged(object? sender, EventArgs e)
    {
        RefreshShell();
    }

    /// <summary>
    /// Selects a Document and Refreshes Its Tab Styling
    /// </summary>
    /// <param name="document">Document Or Null To Clear The Selection</param>
    private void SelectDocument(DocumentView? document)
    {
        if (
            _interactionBusy
            && document is not null
            && !_documents.Contains(document)
        )
        {
            return;
        }

        _activeDocument = document;

        foreach (DocumentView item in _documents)
        {
            item.IsVisible = item == document;
        }

        document?.OnDocumentActivated();

        RefreshShell();
    }

    /// <summary>
    /// Guards Shell Interaction During Pickers and Tool Operations
    /// </summary>
    /// <param name="busy">Whether An Operation Is Active</param>
    private void SetInteractionBusy(bool busy)
    {
        _interactionBusy = busy;

        DocumentHost.IsEnabled = !busy;

        DocumentTabs.IsEnabled = !busy;

        RefreshShell();
    }

    /// <summary>
    /// Updates Menu Availability and Document Tab Appearance
    /// </summary>
    private void RefreshShell()
    {
        OpenMenuItem.IsEnabled = !_interactionBusy;

        NewGP4MenuItem.IsEnabled = !_interactionBusy;

        NewSFOMenuItem.IsEnabled = !_interactionBusy;

        CombinePartsMenuItem.IsEnabled = !_interactionBusy;

        CryptoMenuItem.IsEnabled = !_interactionBusy;

        MetadataMenuItem.IsEnabled = !_interactionBusy;

        SaveMenuItem.IsEnabled = !_interactionBusy && _activeDocument?.CanSave == true;

        SaveAsMenuItem.IsEnabled = SaveMenuItem.IsEnabled;

        CloseMenuItem.IsEnabled = !_interactionBusy && _activeDocument is { IsBusy: false };

        TabScroll.IsVisible = _documents.Count != 0;

        foreach ((DocumentView document, Button tab) in _tabs)
        {
            tab.Text = Path.GetFileName(document.FilePath)
                + (document.IsModified ? " *" : string.Empty)
                + (document.IsBusy ? " …" : string.Empty);

            tab.BackgroundColor = document == _activeDocument ? Color.FromArgb("#365E85") : Color.FromArgb("#707880");

            tab.TextColor = Colors.White;

            tab.FontAttributes = document == _activeDocument ? FontAttributes.Bold : FontAttributes.None;

            tab.BorderWidth = document == _activeDocument ? 2 : 0;

            tab.BorderColor = Colors.LightBlue;

            ToolTipProperties.SetText(tab, $"Switch to document: {document.FilePath}");
        }
    }

    #endregion Private Methods

}
