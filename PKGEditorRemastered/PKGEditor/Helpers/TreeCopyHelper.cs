using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.Runtime.InteropServices;
using Windows.System;
using Clipboard = Windows.ApplicationModel.DataTransfer.Clipboard;
using DataPackage = Windows.ApplicationModel.DataTransfer.DataPackage;
using MenuFlyout = Microsoft.UI.Xaml.Controls.MenuFlyout;
using MenuFlyoutItem = Microsoft.UI.Xaml.Controls.MenuFlyoutItem;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Provides Keyboard And Context-Menu Copying For Native Trees
/// </summary>
internal static class TreeCopyHelper
{

    #region Public Methods

    /// <summary>
    /// Enables Copying The Selected Node's Displayed Text
    /// </summary>
    /// <param name="tree">Native Tree</param>
    public static void Attach(
        TreeView tree
    )
    {
        tree.KeyDown += OnKeyDown;

        tree.ContextRequested += OnContextRequested;
    }

    /// <summary>
    /// Removes Copy Event Subscriptions
    /// </summary>
    /// <param name="tree">Native Tree</param>
    public static void Detach(
        TreeView tree
    )
    {
        tree.KeyDown -= OnKeyDown;

        tree.ContextRequested -= OnContextRequested;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Copies The Selected Node When Control+C Is Pressed
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="e">Key Event</param>
    private static async void OnKeyDown(
        object sender,
        KeyRoutedEventArgs e
    )
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            return;
        }

        if (
            sender is not TreeView tree
            || e.Key != VirtualKey.C
            || tree.SelectedNode?.Content is not string text
        )
        {
            return;
        }

        Windows.UI.Core.CoreVirtualKeyStates control =
            Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(
                VirtualKey.Control
            );

        if ((control & Windows.UI.Core.CoreVirtualKeyStates.Down) == 0)
        {
            return;
        }

        e.Handled = true;

        await CopyAsync(tree, text);
    }

    /// <summary>
    /// Selects The Right-Clicked Node And Shows A Copy Command
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="e">Context Request</param>
    private static void OnContextRequested(
        UIElement sender,
        ContextRequestedEventArgs e
    )
    {
        if (sender is not TreeView tree)
        {
            return;
        }

        DependencyObject? source = e.OriginalSource as DependencyObject;

        while (source is not null && !ReferenceEquals(source, tree))
        {
            if (source is TreeViewItem item)
            {
                tree.SelectedNode = tree.NodeFromContainer(item);

                break;
            }

            source = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(source);
        }

        if (tree.SelectedNode?.Content is not string text)
        {
            return;
        }

        MenuFlyoutItem copy = new()
        {
            Text = "Copy",
            Tag = (tree, text)
        };

        copy.Click += OnCopyClicked;

        MenuFlyout menu = new();

        menu.Items.Add(copy);

        if (e.TryGetPosition(tree, out Windows.Foundation.Point position))
        {
            menu.ShowAt(tree, new Microsoft.UI.Xaml.Controls.Primitives.FlyoutShowOptions { Position = position });
        }
        else
        {
            menu.ShowAt(tree);
        }

        e.Handled = true;
    }

    /// <summary>
    /// Copies The Context Menu's Target Node
    /// </summary>
    /// <param name="sender">Copy Command</param>
    /// <param name="e">Click Event</param>
    private static async void OnCopyClicked(
        object sender,
        RoutedEventArgs e
    )
    {
        if (sender is MenuFlyoutItem { Tag: ValueTuple<TreeView, string> target })
        {
            await CopyAsync(target.Item1, target.Item2);
        }
    }

    /// <summary>
    /// Copies Display Text And Explicitly Reports Clipboard Failures
    /// </summary>
    /// <param name="tree">Owning Tree</param>
    /// <param name="text">Displayed Node Text</param>
    private static async Task CopyAsync(
        TreeView tree,
        string text
    )
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240))
        {
            throw new PlatformNotSupportedException("Tree copying requires Windows 10 or later.");
        }

        try
        {
            DataPackage package = new();

            package.SetText(text);
            Clipboard.SetContent(package);
        }
        catch (COMException ex)
        {
            ContentDialog dialog = new()
            {
                XamlRoot = tree.XamlRoot,
                Title = "Copy failed",
                Content = ex.Message,
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }

    #endregion Private Methods

}
