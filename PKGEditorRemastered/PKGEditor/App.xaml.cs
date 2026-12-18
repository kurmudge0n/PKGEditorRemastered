using Microsoft.UI.Windowing;
using PKGEditorRemastered.PKGEditor.Views.Main;

namespace PKGEditorRemastered.PKGEditor;

/// <summary>
/// App
/// </summary>
public partial class App : Application
{

    #region Fields

    /// <summary>
    /// Main Page
    /// </summary>
    private MainPage? _mainPage;

    /// <summary>
    /// Window Close Confirmation In Progress
    /// </summary>
    private bool _closeConfirmationOpen;

    /// <summary>
    /// Window Theme Toggle
    /// </summary>
    private Button? _themeButton;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Initializes the application.
    /// </summary>
    public App()
    {
        InitializeComponent();

        string savedTheme = Preferences.Default.Get("AppTheme", string.Empty);

        UserAppTheme = savedTheme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };

        RequestedThemeChanged += OnRequestedThemeChanged;
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates the application's main window.
    /// </summary>
    /// <param name="activationState">Activation State</param>
    /// <returns>The main application window.</returns>
    protected override Window CreateWindow(
        IActivationState? activationState
    )
    {
        _mainPage = new MainPage();

        _themeButton = new Button
        {
            AutomationId = "ThemeToggleButton",
            FontFamily = "Segoe UI Symbol",
            FontSize = 18,
            Padding = new Thickness(12, 0),
            VerticalOptions = LayoutOptions.Center
        };

        _themeButton.Clicked += OnThemeToggleClicked;

        UpdateThemeButton();

        Window window = new(new NavigationPage(_mainPage))
        {
            Title = "PKG Editor Remastered",
            TitleBar = new TitleBar
            {
                Title = "PKG Editor Remastered",
                Icon = ImageSource.FromFile(Path.Combine(AppContext.BaseDirectory, "pkgtool.png")),
                TrailingContent = _themeButton
            },
            Width = 1000,
            Height = 860
        };

        window.Created += OnWindowCreated;

        window.Activated += OnWindowActivated;

        return window;
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Switches Between Light And Dark Application Themes
    /// </summary>
    /// <param name="sender">Theme Button</param>
    /// <param name="e">Click Event</param>
    private void OnThemeToggleClicked(
        object? sender,
        EventArgs e
    )
    {
        AppTheme theme = RequestedTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;

        Preferences.Default.Set("AppTheme", theme.ToString());

        UserAppTheme = theme;
    }

    /// <summary>
    /// Synchronizes Native Controls And The Toggle With The Effective Theme
    /// </summary>
    /// <param name="sender">Application</param>
    /// <param name="e">Theme Change</param>
    private void OnRequestedThemeChanged(
        object? sender,
        AppThemeChangedEventArgs e
    )
    {
        UpdateThemeButton();

        foreach (Window window in Windows)
        {
            if (window.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
            {
                ApplyNativeTheme(nativeWindow);
            }
        }
    }

    /// <summary>
    /// Applies The Theme To Native Controls Hosted By The Window
    /// </summary>
    /// <param name="nativeWindow">Native Window</param>
    private void ApplyNativeTheme(
        Microsoft.UI.Xaml.Window nativeWindow
    )
    {
        if (nativeWindow.Content is Microsoft.UI.Xaml.FrameworkElement root)
        {
            root.RequestedTheme = UserAppTheme switch
            {
                AppTheme.Light => Microsoft.UI.Xaml.ElementTheme.Light,
                AppTheme.Dark => Microsoft.UI.Xaml.ElementTheme.Dark,
                _ => Microsoft.UI.Xaml.ElementTheme.Default
            };
        }
    }

    /// <summary>
    /// Describes The Theme Applied By The Next Toggle
    /// </summary>
    private void UpdateThemeButton()
    {
        if (_themeButton is not null)
        {
            bool dark = RequestedTheme == AppTheme.Dark;
            string description = dark ? "Switch to light mode" : "Switch to dark mode";

            _themeButton.Text = dark ? "\u2600" : "\u263E";

            SemanticProperties.SetDescription(_themeButton, description);
            ToolTipProperties.SetText(_themeButton, description);
        }
    }

    /// <summary>
    /// Register The Windows Close Handler
    /// </summary>
    /// <param name="sender">Window</param>
    /// <param name="e">Event Arguments</param>
    private void OnWindowCreated(
        object? sender,
        EventArgs e
    )
    {
        if (sender is Window window && window.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
        {
            ApplyNativeTheme(nativeWindow);
            ConfigureTitleBar(nativeWindow);

            nativeWindow.AppWindow.Closing += OnWindowClosing;
        }
    }

    /// <summary>
    /// Restores Native Title Bar Settings After MAUI Window Activation
    /// </summary>
    /// <param name="sender">Window</param>
    /// <param name="e">Event Arguments</param>
    private void OnWindowActivated(
        object? sender,
        EventArgs e
    )
    {
        if (sender is Window window && window.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
        {
            ConfigureTitleBar(nativeWindow);
        }
    }

    /// <summary>
    /// Sets The Native Title And Original Application Icon
    /// </summary>
    /// <param name="nativeWindow">Native Window</param>
    private static void ConfigureTitleBar(
        Microsoft.UI.Xaml.Window nativeWindow
    )
    {
        nativeWindow.AppWindow.Title = "PKG Editor Remastered";

        nativeWindow.AppWindow.TitleBar.IconShowOptions = IconShowOptions.ShowIconAndSystemMenu;

        nativeWindow.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "PKGtool.ico"));
    }

    /// <summary>
    /// Confirm Closing Before Discarding Changes Or Interrupting Work
    /// </summary>
    /// <param name="sender">Native Window</param>
    /// <param name="args">Closing Arguments</param>
    private async void OnWindowClosing(
        AppWindow sender,
        AppWindowClosingEventArgs args
    )
    {
        if (_closeConfirmationOpen)
        {
            args.Cancel = true;

            return;
        }

        if (_mainPage is null || _mainPage.CanCloseImmediately)
        {
            return;
        }

        args.Cancel = true;

        _closeConfirmationOpen = true;

        try
        {
            if (await _mainPage.ConfirmWindowCloseAsync())
            {
                sender.Destroy();
            }
        }
        finally
        {
            _closeConfirmationOpen = false;
        }
    }

    #endregion Private Methods

}
