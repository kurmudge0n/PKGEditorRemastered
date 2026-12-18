using Microsoft.Maui.Handlers;
using Microsoft.UI.Xaml.Controls;
using PKGEditorRemastered.PKGEditor.Helpers;
using DataTemplate = Microsoft.UI.Xaml.DataTemplate;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Hosts The Native Expandable Header Tree
/// </summary>
public sealed class HeaderTreeViewHandler : ViewHandler<HeaderTreeView, TreeView>
{

    #region Constructors

    /// <summary>
    /// Creates The Header Tree Handler
    /// </summary>
    public HeaderTreeViewHandler() : base(ViewMapper)
    {
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Creates A Header Tree With Selectable Key-Value Nodes
    /// </summary>
    /// <returns>Native Header Tree</returns>
    protected override TreeView CreatePlatformView()
    {
        DataTemplate template = (DataTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(
            """
            <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
                <TreeViewItem Content="{Binding Content}" IsExpanded="{Binding IsExpanded, Mode=TwoWay}"
                              FontFamily="Consolas" />
            </DataTemplate>
            """
        );

        return new() { SelectionMode = TreeViewSelectionMode.Single, ItemTemplate = template };
    }

    /// <summary>
    /// Applies The Browser Palette And Watches System Theme Changes
    /// </summary>
    /// <param name="platformView">Native Tree</param>
    protected override void ConnectHandler(
        TreeView platformView
    )
    {
        base.ConnectHandler(platformView);

        Microsoft.UI.Xaml.Media.SolidColorBrush background = new(Microsoft.UI.Colors.Transparent);

        platformView.Background = background;

        platformView.Resources["TreeViewBackground"] = background;

        TreeCopyHelper.Attach(platformView);
    }

    /// <summary>
    /// Removes The Theme Event Subscription
    /// </summary>
    /// <param name="platformView">Native Tree</param>
    protected override void DisconnectHandler(
        TreeView platformView
    )
    {
        TreeCopyHelper.Detach(platformView);
        base.DisconnectHandler(platformView);
    }

    #endregion Protected Methods

}
