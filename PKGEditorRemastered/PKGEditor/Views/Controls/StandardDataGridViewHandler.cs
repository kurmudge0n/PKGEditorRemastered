using Microsoft.Maui.Handlers;
using TableView = WinUI.TableView.TableView;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Hosts the Standard Windows Data Grid in the MAUI Layout
/// </summary>
public sealed class StandardDataGridViewHandler : ViewHandler<StandardDataGridView, TableView>
{

    #region Constructors

    /// <summary>
    /// Creates the Native Grid Handler
    /// </summary>
    public StandardDataGridViewHandler() : base(ViewMapper)
    {
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates the Standard Windows Grid
    /// </summary>
    /// <returns>Native Grid</returns>
    protected override TableView CreatePlatformView()
    {
        return new();
    }

    /// <summary>
    /// Connects the Grid to Its Data and Events
    /// </summary>
    /// <param name="platformView">Native Grid</param>
    protected override void ConnectHandler(TableView platformView)
    {
        base.ConnectHandler(platformView);
        VirtualView.Connect(platformView);
    }

    /// <summary>
    /// Removes Event Subscriptions From the Native Grid
    /// </summary>
    /// <param name="platformView">Native Grid</param>
    protected override void DisconnectHandler(TableView platformView)
    {
        VirtualView.Disconnect(platformView);
        base.DisconnectHandler(platformView);
    }

    #endregion Protected Methods

}
