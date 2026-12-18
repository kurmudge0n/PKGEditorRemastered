using Microsoft.Maui.Handlers;
using TableView = WinUI.TableView.TableView;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Hosts The Standard Windows Data Grid In The MAUI Layout
/// </summary>
public sealed class StandardDataGridViewHandler : ViewHandler<StandardDataGridView, TableView>
{

    #region Constructors

    /// <summary>
    /// Creates The Native Grid Handler
    /// </summary>
    public StandardDataGridViewHandler() : base(ViewMapper)
    {
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates The Standard Windows Grid
    /// </summary>
    /// <returns>Native Grid</returns>
    protected override TableView CreatePlatformView()
    {
        return new();
    }

    /// <summary>
    /// Connects The Grid To Its Data And Events
    /// </summary>
    /// <param name="platformView">Native Grid</param>
    protected override void ConnectHandler(TableView platformView)
    {
        base.ConnectHandler(platformView);
        VirtualView.Connect(platformView);
    }

    /// <summary>
    /// Removes Event Subscriptions From The Native Grid
    /// </summary>
    /// <param name="platformView">Native Grid</param>
    protected override void DisconnectHandler(TableView platformView)
    {
        VirtualView.Disconnect(platformView);
        base.DisconnectHandler(platformView);
    }

    #endregion Protected Methods

}
