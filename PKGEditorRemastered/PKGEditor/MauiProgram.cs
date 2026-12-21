using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using PKGEditorRemastered.PKGEditor.Views.Controls;
using PKGEditorRemastered.PKGEditor.Views.GP4Editor;
using System;

namespace PKGEditorRemastered.PKGEditor;

/// <summary>
/// Maui Program
/// </summary>
public static class MauiProgram
{

    #region Public Methods

    /// <summary>
    /// Configures and Creates the MAUI Application
    /// </summary>
    /// <returns>The configured MAUI application.</returns>
    public static MauiApp CreateMauiApp()
    {
        Microsoft.Maui.Handlers.MenuBarHandler.Mapper.AppendToMapping("MenuBackground", (handler, view) =>
        {
            ApplyMenuBackground(handler.PlatformView, EventArgs.Empty);

            handler.PlatformView.ActualThemeChanged += ApplyMenuBackground;

            handler.PlatformView.Loaded += OnMenuLoaded;

            if (Application.Current is Application app)
            {
                EventHandler<AppThemeChangedEventArgs> themeChanged = CreateMenuThemeChangedHandler(handler.PlatformView);

                handler.PlatformView.Loaded += (_, _) =>
                {
                    app.RequestedThemeChanged -= themeChanged;

                    app.RequestedThemeChanged += themeChanged;
                };

                handler.PlatformView.Unloaded += (_, _) => app.RequestedThemeChanged -= themeChanged;
            }
        });

        MauiAppBuilder builder = MauiApp.CreateBuilder();

        _ = builder.UseMauiApp<App>();

        _ = builder.ConfigureMauiHandlers(handlers =>
        {
            _ = handlers.AddHandler<DirectoryTreeView, DirectoryTreeViewHandler>();
            _ = handlers.AddHandler<GP4BrowserView, GP4BrowserViewHandler>();
            _ = handlers.AddHandler<HeaderTreeView, HeaderTreeViewHandler>();
            _ = handlers.AddHandler<StandardDataGridView, StandardDataGridViewHandler>();
        });

#if DEBUG
        _ = builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates a Theme Change Callback for a Native Menu
    /// </summary>
    /// <param name="menu">Native Menu</param>
    /// <returns>Theme Change Callback</returns>
    private static EventHandler<AppThemeChangedEventArgs> CreateMenuThemeChangedHandler(
        Microsoft.UI.Xaml.Controls.MenuBar menu
    )
    {
        return (_, _) => OnMenuLoaded(menu, new Microsoft.UI.Xaml.RoutedEventArgs());
    }

    /// <summary>
    /// Lets the Menu Fill MAUI's Normally Auto-Sized Toolbar Content Columns
    /// </summary>
    /// <param name="sender">Native Menu</param>
    /// <param name="e">Loaded Event</param>
    private static void OnMenuLoaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        if (sender is not Microsoft.UI.Xaml.Controls.MenuBar menu)
        {
            return;
        }

        _ = menu.DispatcherQueue.TryEnqueue(
            Microsoft.UI.Dispatching.DispatcherQueuePriority.Low,
            () => StretchMenuHost(menu)
        );
    }

    /// <summary>
    /// Allocates Available Toolbar Width to the Menu Instead of Empty Command Areas
    /// </summary>
    /// <param name="menu">Loaded Native Menu</param>
    private static void StretchMenuHost(Microsoft.UI.Xaml.Controls.MenuBar menu)
    {
        menu.Padding = new Microsoft.UI.Xaml.Thickness(0);

        menu.MinHeight = 28;

        menu.VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;

        if (
            OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240)
            && new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast
        )
        {
            menu.ClearValue(Microsoft.UI.Xaml.Controls.Control.BackgroundProperty);
        }
        else
        {
            bool dark = Application.Current?.RequestedTheme == AppTheme.Dark;

            Windows.UI.Color color = dark
                ? Windows.UI.Color.FromArgb(255, 28, 28, 28)
                : Windows.UI.Color.FromArgb(255, 238, 238, 238);

            menu.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(color);
        }

        foreach (Microsoft.UI.Xaml.Controls.MenuBarItem item in menu.Items)
        {
            item.Padding = new Microsoft.UI.Xaml.Thickness(10, 2, 10, 2);

            item.Margin = new Microsoft.UI.Xaml.Thickness(4, 0, 4, 0);

            item.MinHeight = 28;

            item.VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;

            item.VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;

            CenterMenuItemContent(item);
        }

        Microsoft.UI.Xaml.DependencyObject? current = menu;

        while (current is not null)
        {
            if (current is Microsoft.UI.Xaml.Controls.ContentPresenter presenter)
            {
                presenter.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
            }

            if (current is Microsoft.UI.Xaml.Controls.ContentControl
                { Name: "menuContent" or "ContentControl" } holder)
            {
                holder.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;

                holder.HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;

                if (holder.Parent is Microsoft.UI.Xaml.Controls.Grid grid)
                {
                    int menuColumn = Microsoft.UI.Xaml.Controls.Grid.GetColumn(holder);

                    for (int index = 0; index < grid.ColumnDefinitions.Count; index++)
                    {
                        grid.ColumnDefinitions[index].Width = index == menuColumn
                            ? new Microsoft.UI.Xaml.GridLength(1, Microsoft.UI.Xaml.GridUnitType.Star)
                            : Microsoft.UI.Xaml.GridLength.Auto;
                    }
                }
            }

            if (current is Microsoft.UI.Xaml.Controls.CommandBar toolbar)
            {
                toolbar.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;

                toolbar.HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;

                toolbar.Padding = new Microsoft.UI.Xaml.Thickness(0);

                toolbar.MinHeight = 28;

                toolbar.Background = menu.Background;

                toolbar.Resources["CommandBarBackgroundOpen"] = menu.Background;

                break;
            }

            current = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(current);
        }
    }

    /// <summary>
    /// Centers Text in the Native Menu Item's Internal Button Without Replacing Its Template
    /// </summary>
    /// <param name="element">Menu Item Or Template Descendant</param>
    private static void CenterMenuItemContent(Microsoft.UI.Xaml.DependencyObject element)
    {
        if (element is Microsoft.UI.Xaml.Controls.Button { Name: "ContentButton" } button)
        {
            button.MinHeight = 28;

            button.Padding = new Microsoft.UI.Xaml.Thickness(10, 2, 10, 2);

            button.VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;
        }

        int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(element);

        for (int index = 0; index < count; index++)
        {
            CenterMenuItemContent(Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(element, index));
        }
    }

    /// <summary>
    /// Updates the Native Toolbar When the Menu Theme Changes
    /// </summary>
    /// <param name="sender">Native Menu Bar</param>
    /// <param name="e">Theme Event</param>
    private static void ApplyMenuBackground(Microsoft.UI.Xaml.FrameworkElement sender, object e)
    {
        if (sender is Microsoft.UI.Xaml.Controls.MenuBar menu)
        {
            menu.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;

            menu.HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Left;

            OnMenuLoaded(menu, new Microsoft.UI.Xaml.RoutedEventArgs());
        }
    }

    #endregion Private Methods

}
