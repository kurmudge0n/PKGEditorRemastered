using PKGEditorRemastered.PKGEditor.Models;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// Package Information And Header Sub-Tabs
/// </summary>
public partial class DocumentView
{

    #region Fields

    /// <summary>
    /// Outer Header Load Failure
    /// </summary>
    private string? _outerHeaderError;

    /// <summary>
    /// Whether GP4 Export Owns The Inline Progress Bar
    /// </summary>
    private bool _exportingGp4;

    #endregion Fields

    #region Private Methods

    /// <summary>Enables selection and copying of the document details.</summary>
    /// <param name="sender">Details Label</param>
    /// <param name="e">Handler Change</param>
    private void OnDetailsHandlerChanged(
        object? sender,
        EventArgs e
    )
    {
        if (DetailsLabel.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBlock textBlock)
        {
            textBlock.IsTextSelectionEnabled = true;

            textBlock.IsTabStop = true;
        }
    }

    /// <summary>
    /// Subscribes To Native Artwork Decode Failures
    /// </summary>
    /// <param name="sender">Artwork Image</param>
    /// <param name="e">Handler Change</param>
    private void OnArtworkHandlerChanged(
        object? sender,
        EventArgs e
    )
    {
        if (PackageArtwork.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.Image image)
        {
            image.ImageFailed += OnArtworkImageFailed;
        }
    }

    /// <summary>
    /// Removes The Native Artwork Failure Subscription
    /// </summary>
    /// <param name="sender">Artwork Image</param>
    /// <param name="e">Handler Change</param>
    private void OnArtworkHandlerChanging(
        object? sender,
        HandlerChangingEventArgs e
    )
    {
        if (sender == PackageArtwork && e.OldHandler?.PlatformView is Microsoft.UI.Xaml.Controls.Image image)
        {
            image.ImageFailed -= OnArtworkImageFailed;
        }
    }

    /// <summary>
    /// Hides The Frame When Artwork Cannot Be Decoded
    /// </summary>
    /// <param name="sender">Native Image</param>
    /// <param name="e">Image Failure</param>
    private void OnArtworkImageFailed(
        object sender,
        Microsoft.UI.Xaml.ExceptionRoutedEventArgs e
    )
    {
        PackageArtworkBorder.IsVisible = false;

        ArtworkErrorLabel.Text = $"Could not display package artwork: {e.ErrorMessage}";

        ArtworkErrorLabel.IsVisible = true;
    }

    /// <summary>
    /// Configures The Read-Only Metadata And Validation Grids
    /// </summary>
    private void InitializeHeaderGrids()
    {
        TableColumnModel[] columns = [
            new("Field", nameof(HeaderDetailModel.Field), new GridLength(220), nameof(HeaderDetailModel.Field)),
            new(
                "Description",
                nameof(HeaderDetailModel.Description),
                GridLength.Star,
                nameof(HeaderDetailModel.Description)
            )
        ];

        PKGSFOGrid.Configure(columns, false);
    }

    /// <summary>
    /// Displays Original-Style Right-Aligned Labels And Copyable Read-Only Values
    /// </summary>
    /// <param name="summary">Document Summary</param>
    private void ShowPackageInfo(
        FileSummaryModel summary
    )
    {
        PackageInfoFields.Children.Clear();
        PackageInfoFields.RowDefinitions.Clear();

        PackageInfoFields.IsVisible = summary.PKG is not null;

        DetailsLabel.IsVisible = summary.PKG is null;

        if (summary.PKG is not PKG.PKG pkg)
        {
            return;
        }

        SFO.ParamSFO? sfo = pkg.ParamSFO?.ParamSFO;

        (string Label, string Value)[] fields = [
            ("Content ID", pkg.Header.content_id),
            ("Title", sfo?["TITLE"]?.ToString() ?? string.Empty),
            ("Type", SFO.SFOData.SFOTypes.FirstOrDefault(type => type.Category == sfo?["CATEGORY"]?.ToString())
                ?.Description ?? pkg.Header.content_type.ToString()),
            ("Size", $"{pkg.Header.package_size:N0} bytes"),
            ("PKG version", sfo?["VERSION"]?.ToString() ?? string.Empty),
            ("App version", sfo?["APP_VER"]?.ToString() ?? string.Empty)
        ];

        for (int index = 0; index < fields.Length; index++)
        {
            PackageInfoFields.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            Label label = new()
            {
                Text = fields[index].Label,
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };

            Entry value = new()
            {
                Text = fields[index].Value,
                IsReadOnly = true,
                HorizontalTextAlignment = TextAlignment.Start,
                MinimumHeightRequest = 30
            };

            Grid.SetRow(label, index);
            Grid.SetRow(value, index);
            Grid.SetColumn(value, 1);
            PackageInfoFields.Children.Add(label);
            PackageInfoFields.Children.Add(value);
        }
    }

    /// <summary>
    /// Selects A Package Header Sub-Tab
    /// </summary>
    /// <param name="sender">Header Tab Button</param>
    /// <param name="e">Click Event</param>
    private async void OnHeaderTabClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_isBusy || sender is not Button { CommandParameter: string tab })
        {
            return;
        }

        if (tab == "Inner" && !_pfsBrowserLoaded)
        {
            await LoadFileBrowserAsync();
            ShowSection("Info");
        }

        if (PFSBrowser.InnerHeader is not null)
        {
            InnerHeaderTree.SetHeader(PFSBrowser.InnerHeader);
        }

        ShowHeaderTab(tab);
    }

    /// <summary>
    /// Shows Only The Requested Header Or Its Explicit Load Status
    /// </summary>
    /// <param name="tab">Header Tab</param>
    private void ShowHeaderTab(
        string tab
    )
    {
        MainHeaderTree.IsVisible = tab == "Header";

        OuterHeaderTree.IsVisible = tab == "Outer" && _outerHeaderError is null;

        InnerHeaderTree.IsVisible = tab == "Inner" && PFSBrowser.InnerHeader is not null;

        HeaderStatusLabel.IsVisible = tab == "Outer" && _outerHeaderError is not null
            || tab == "Inner" && PFSBrowser.InnerHeader is null;

        HeaderStatusLabel.Text = tab == "Outer"
            ? _outerHeaderError
            : PFSBrowser.ErrorMessage
                ?? "The inner PFS header is unavailable. Open Files with valid keys and try again";

        MainHeaderTabButton.FontAttributes = tab == "Header" ? FontAttributes.Bold : FontAttributes.None;

        OuterHeaderTabButton.FontAttributes = tab == "Outer" ? FontAttributes.Bold : FontAttributes.None;

        InnerHeaderTabButton.FontAttributes = tab == "Inner" ? FontAttributes.Bold : FontAttributes.None;

        foreach ((Button button, string name) in new[]
        {
            (MainHeaderTabButton, "Header"), (OuterHeaderTabButton, "Outer"), (InnerHeaderTabButton, "Inner")
        })
        {
            ApplyTabTheme(button, tab == name);
        }
    }

    /// <summary>
    /// Applies Shared Section And Header Tab Styling
    /// </summary>
    /// <param name="button">Tab Button</param>
    /// <param name="selected">Whether The Tab Is Selected</param>
    private static void ApplyTabTheme(
        Button button,
        bool selected
    )
    {
        button.BackgroundColor = selected ? Color.FromArgb("#365E85") : Color.FromArgb("#707880");

        button.TextColor = Colors.White;

        button.CornerRadius = 4;

        button.BorderWidth = selected ? 2 : 0;

        button.BorderColor = Colors.LightBlue;
    }

    /// <summary>
    /// Chooses A GP4 Project File Using The Windows Save Dialog
    /// </summary>
    /// <returns>Selected Project Path Or Null When Cancelled</returns>
    private async Task<string?> PickGP4ProjectAsync()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            throw new PlatformNotSupportedException("The GP4 save dialog requires Windows 10 or later.");
        }

        if (Window?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
        {
            throw new InvalidOperationException("The application window is not available.");
        }

        Windows.Storage.Pickers.FileSavePicker picker = new()
        {
            SuggestedFileName = "Project",
            DefaultFileExtension = ".gp4"
        };

        picker.FileTypeChoices.Add("GP4 Projects (Project.gp4)", [".gp4"]);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow));

        Windows.Storage.StorageFile? file = await picker.PickSaveFileAsync();

        return file?.Path;
    }

    #endregion Private Methods

}
