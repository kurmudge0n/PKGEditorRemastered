using PKGEditorRemastered.PKGEditor;

namespace PKGEditorRemastered.Platforms.Windows;

/// <summary>
/// App
/// </summary>
public partial class App : MauiWinUIApplication
{

    #region Constructors

    /// <summary>
    /// Initializes the Windows application.
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates the MAUI application for Windows.
    /// </summary>
    /// <returns>The configured MAUI application.</returns>
    protected override MauiApp CreateMauiApp()
    {
        return MauiProgram.CreateMauiApp();
    }

    #endregion Protected Methods

}
