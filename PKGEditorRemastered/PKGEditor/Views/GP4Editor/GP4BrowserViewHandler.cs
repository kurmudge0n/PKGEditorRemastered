using Microsoft.Maui.Handlers;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Hosts the Native GP4 Browser
/// </summary>
public sealed class GP4BrowserViewHandler : ViewHandler<GP4BrowserView, GP4BrowserPlatformView>
{

    #region Constructors

    /// <summary>
    /// Creates a GP4 Browser Handler
    /// </summary>
    public GP4BrowserViewHandler() : base(ViewMapper)
    {
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates the Native Control
    /// </summary>
    /// <returns>Native Browser</returns>
    protected override GP4BrowserPlatformView CreatePlatformView()
    {
        return new();
    }

    /// <summary>
    /// Connects the Native Event Handlers
    /// </summary>
    /// <param name="platformView">Native Browser</param>
    protected override void ConnectHandler(GP4BrowserPlatformView platformView)
    {
        base.ConnectHandler(platformView);

        platformView.Connect(VirtualView);
    }

    /// <summary>
    /// Disconnects Native Event Handlers
    /// </summary>
    /// <param name="platformView">Native Browser</param>
    protected override void DisconnectHandler(GP4BrowserPlatformView platformView)
    {
        platformView.Disconnect();

        base.DisconnectHandler(platformView);
    }

    #endregion Protected Methods

}
