using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml.Controls;
using PKGEditorRemastered.PKGEditor.Helpers;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Hosts the Windows Tree Control in the MAUI Layout
/// </summary>
public sealed class DirectoryTreeViewHandler : ViewHandler<DirectoryTreeView, TreeView>
{

    #region Constructors

    /// <summary>
    /// Creates the Native Tree Handler
    /// </summary>
    public DirectoryTreeViewHandler() : base(ViewMapper)
    {
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates the Expandable Native Tree
    /// </summary>
    /// <returns>Native Tree</returns>
    protected override TreeView CreatePlatformView()
    {
        return new() { SelectionMode = TreeViewSelectionMode.Single };
    }

    /// <summary>
    /// Enables Keyboard and Context-Menu Copying for Directory Nodes
    /// </summary>
    /// <param name="platformView">Native Directory Tree</param>
    protected override void ConnectHandler(TreeView platformView)
    {
        base.ConnectHandler(platformView);

        Microsoft.UI.Xaml.Media.SolidColorBrush background = new(Microsoft.UI.Colors.Transparent);

        platformView.Background = background;

        platformView.Resources["TreeViewBackground"] = background;

        TreeCopyHelper.Attach(platformView);
    }

    /// <summary>
    /// Removes Copy Event Subscriptions
    /// </summary>
    /// <param name="platformView">Native Directory Tree</param>
    protected override void DisconnectHandler(TreeView platformView)
    {
        TreeCopyHelper.Detach(platformView);
        base.DisconnectHandler(platformView);
    }

    #endregion Protected Methods

}
