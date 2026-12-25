using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Views.Documents;
using PKGEditorRemastered.PKGEditor.Views.Tools;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Main;

/// <summary>
/// Original File and Help Menu Commands
/// </summary>
public partial class MainPage
{

    #region Public Methods

    /// <summary>
    /// Chooses a Destination for an Editable Document
    /// </summary>
    /// <param name="project">Whether The Document Is GP4</param>
    /// <param name="name">Suggested Filename</param>
    /// <returns>Selected Path Or Null When Cancelled</returns>
    public async Task<string?> PickDocumentSavePathAsync(bool project, string name)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            throw new PlatformNotSupportedException("Saving a document requires Windows 10 or later.");
        }

        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw new InvalidOperationException("The application window is unavailable.");
        }

        string extension = project ? ".gp4" : ".sfo";

        string? selected = await NativePathPicker.PickSaveFileAsync(
            WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow),
            LastUsedPathPreference.GetFolder(LastUsedPathKeys.DOCUMENT_SAVE),
            Path.GetFileNameWithoutExtension(name),
            project ? "GP4 Projects" : "System File Objects",
            "*" + extension
        );

        LastUsedPathPreference.Remember(LastUsedPathKeys.DOCUMENT_SAVE, selected);

        return selected;
    }

    /// <summary>
    /// Prevents Saving Over Another Open Document
    /// </summary>
    /// <param name="document">Document Being Saved</param>
    /// <param name="path">Chosen Destination</param>
    public void EnsureDocumentDestinationAvailable(DocumentView document, string path)
    {
        string fullPath = Path.GetFullPath(path);

        if (
            _documents.Any(other => !ReferenceEquals(other, document)
            && string.Equals(Path.GetFullPath(other.FilePath), fullPath, StringComparison.OrdinalIgnoreCase))
        )
        {
            throw new IOException("The destination is already open in another document tab.");
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates an Editable GP4 Project
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnNewGP4Clicked(object? sender, EventArgs e)
    {
        await CreateDocumentAsync(true);
    }

    /// <summary>
    /// Creates an Editable SFO Document
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnNewSFOClicked(object? sender, EventArgs e)
    {
        await CreateDocumentAsync(false);
    }

    /// <summary>
    /// Creates a New Document After Choosing Its Save Location
    /// </summary>
    /// <param name="project">Whether To Create GP4 Instead Of SFO</param>
    private async Task CreateDocumentAsync(bool project)
    {
        if (_interactionBusy)
        {
            return;
        }

        SetInteractionBusy(true);

        try
        {
            string? path = await PickDocumentSavePathAsync(project, project ? "Project.gp4" : Constants.FILE_PARAM_SFO);

            if (path is not null)
            {
                if (_documents.Any(document => string.Equals(document.FilePath, path,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("The chosen destination is already open in a document tab.");
                }

                DocumentView document = AddDocument(path);

                document.InitializeNew(project);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("New document failed", ex.Message, "OK");
        }
        finally
        {
            SetInteractionBusy(false);
        }
    }

    /// <summary>
    /// Adds a Document Tab and Selects It
    /// </summary>
    /// <param name="path">Document Path</param>
    /// <returns>New Document</returns>
    private DocumentView AddDocument(string path)
    {
        DocumentView document = new(this, path);

        Button tab = new() {
            CornerRadius = 4,
            Padding = new Thickness(14, 6),
            MinimumHeightRequest = 36
        };

        tab.Clicked += (_, _) => SelectDocument(document);

        document.StateChanged += OnDocumentStateChanged;

        _documents.Add(document);
        _tabs.Add(document, tab);
        DocumentHost.Children.Add(document);
        DocumentTabs.Children.Add(tab);
        SelectDocument(document);

        return document;
    }

    /// <summary>
    /// Saves the Current Document Under Another Filename
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnSaveAsClicked(object? sender, EventArgs e)
    {
        if (!_interactionBusy && _activeDocument is { CanSave: true } document)
        {
            await document.SaveDocumentAsync(true);
        }
    }

    /// <summary>
    /// Closes the Window Through Its Existing Unsaved-Changes Guard
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private void OnExitClicked(object? sender, EventArgs e)
    {
        if (Window?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
        {
            nativeWindow.Close();
        }
    }

    /// <summary>
    /// Opens the Repository Configured in the Project File in the Default Browser
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnGitHubClicked(object? sender, EventArgs e)
    {
        string? repositoryURL = Assembly.GetExecutingAssembly()
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "RepositoryUrl")?.Value;

        if (!Uri.TryCreate(repositoryURL, UriKind.Absolute, out Uri? repositoryURI)
            || (repositoryURI.Scheme != Uri.UriSchemeHttps && repositoryURI.Scheme != Uri.UriSchemeHttp))
        {
            await DisplayAlertAsync("GitHub unavailable", "The project repository URL is missing or invalid.", "OK");

            return;
        }

        try
        {
            if (!await Launcher.Default.OpenAsync(repositoryURI))
            {
                await DisplayAlertAsync("GitHub unavailable", "The repository could not be opened in a browser.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("GitHub unavailable", ex.Message, "OK");
        }
    }

    /// <summary>
    /// Displays Application Version and Original Attribution
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnAboutClicked(object? sender, EventArgs e)
    {
        if (Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement { XamlRoot: not null } nativePage)
        {
            await DisplayAlertAsync("About unavailable", "The application window is unavailable.", "OK");

            return;
        }

        Assembly assembly = Assembly.GetExecutingAssembly();

        string version = assembly
            .GetName()
            .Version?.ToString(3) ?? "Unknown";

        string author = assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()?
            .FirstOrDefault(a => a.Key == "Authors")?
            .Value ?? "kurmudge0n";

        string? authorProfileURL = assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "AuthorProfileUrl")?.Value;

        if (!Uri.TryCreate(authorProfileURL, UriKind.Absolute, out Uri? authorProfileURI)
            || (authorProfileURI.Scheme != Uri.UriSchemeHttps && authorProfileURI.Scheme != Uri.UriSchemeHttp))
        {
            await DisplayAlertAsync("About unavailable", "The author profile URL is missing or invalid.", "OK");

            return;
        }

        string year = DateTime.Now.Year.ToString();

        Microsoft.UI.Xaml.Controls.StackPanel content = new() { Spacing = 12 };

        content.Children.Add(new Microsoft.UI.Xaml.Controls.TextBlock { Text = $"PKG Editor Remastered v{version}" });

        Microsoft.UI.Xaml.Controls.TextBlock authorLine = new();

        authorLine.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = "By " });

        Microsoft.UI.Xaml.Documents.Hyperlink authorLink = new() {
            NavigateUri = authorProfileURI
        };

        authorLink.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = author });

        authorLine.Inlines.Add(authorLink);
        authorLine.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $" ({year})" });

        content.Children.Add(authorLine);
        content.Children.Add(new Microsoft.UI.Xaml.Controls.TextBlock { Text = "Based on:" });

        content.Children.Add(
            CreateAboutLink(
                "LibOrbisPkg by Maxton",
                "https://github.com/maxton/LibOrbisPkg"
            )
        );

        content.Children.Add(
            CreateAboutLink(
                "Pkg-Editor-2023 by KimmieStar",
                "https://github.com/KimieStar/Pkg-Editor-2023"
            )
        );

        Microsoft.UI.Xaml.Controls.ContentDialog dialog = new() {
            Title = "About PKG Editor Remastered",
            Content = content,
            CloseButtonText = "OK",
            XamlRoot = nativePage.XamlRoot,

            RequestedTheme = Application.Current?.RequestedTheme == AppTheme.Dark
                ? Microsoft.UI.Xaml.ElementTheme.Dark
                : Microsoft.UI.Xaml.ElementTheme.Light
        };

        _ = await dialog.ShowAsync();
    }

    /// <summary>
    /// Creates a Linked Repository Attribution
    /// </summary>
    /// <param name="text">Link Text</param>
    /// <param name="url">Repository URL</param>
    /// <returns>Bulleted Link</returns>
    private static Microsoft.UI.Xaml.Controls.TextBlock CreateAboutLink(string text, string url)
    {
        Microsoft.UI.Xaml.Controls.TextBlock line = new();

        line.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = "\u2022 " });

        Microsoft.UI.Xaml.Documents.Hyperlink link = new() { NavigateUri = new Uri(url) };

        link.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = text });
        line.Inlines.Add(link);

        return line;
    }

    /// <summary>
    /// Opens the Original Cryptographic Diagnostics Tool
    /// </summary>
    /// <param name="sender">Menu Command</param>
    /// <param name="e">Click Event</param>
    private async void OnCryptoDebuggerClicked(object? sender, EventArgs e)
    {
        if (_interactionBusy)
        {
            return;
        }

        _cryptoDebugger = new CryptoDebugView();

        _cryptoDebugger.BusyChanged += OnCryptoBusyChanged;

        ToolPage page = new(_cryptoDebugger);

        SetInteractionBusy(true);

        try
        {
            await Navigation.PushAsync(page, true);
        }
        catch (Exception ex)
        {
            await CurrentDialogPage.DisplayAlertAsync("Open crypto debugger failed", ex.Message, "OK");
        }
        finally
        {
            SetInteractionBusy(false);
        }
    }

    /// <summary>
    /// Prevents Window Closing and Other Commands While the Crypto Tool Is Processing
    /// </summary>
    /// <param name="sender">Crypto Tool</param>
    /// <param name="e">Busy Change</param>
    private void OnCryptoBusyChanged(object? sender, EventArgs e)
    {
        SetInteractionBusy(_cryptoDebugger?.IsBusy == true);
    }

    #endregion Private Methods

}
