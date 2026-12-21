using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PKGEditor.Enums;
using PKGEditorRemastered.PKGEditor.Models;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;
using Windows.UI.ViewManagement;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Clipboard = Windows.ApplicationModel.DataTransfer.Clipboard;
using ColumnDefinition = Microsoft.UI.Xaml.Controls.ColumnDefinition;
using DataPackage = Windows.ApplicationModel.DataTransfer.DataPackage;
using DataPackageOperation = Windows.ApplicationModel.DataTransfer.DataPackageOperation;
using DragEventArgs = Microsoft.UI.Xaml.DragEventArgs;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using GridLength = Microsoft.UI.Xaml.GridLength;
using GridUnitType = Microsoft.UI.Xaml.GridUnitType;
using ListView = Microsoft.UI.Xaml.Controls.ListView;
using ListViewSelectionMode = Microsoft.UI.Xaml.Controls.ListViewSelectionMode;
using MenuFlyout = Microsoft.UI.Xaml.Controls.MenuFlyout;
using MenuFlyoutItem = Microsoft.UI.Xaml.Controls.MenuFlyoutItem;
using RowDefinition = Microsoft.UI.Xaml.Controls.RowDefinition;
using SelectionChangedEventArgs = Microsoft.UI.Xaml.Controls.SelectionChangedEventArgs;
using SolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using Thickness = Microsoft.UI.Xaml.Thickness;
using Visibility = Microsoft.UI.Xaml.Visibility;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Native Implementation; Use <see cref="GP4BrowserView"/> as the Public Interface
/// </summary>
public sealed class GP4BrowserPlatformView : Grid
{

    #region Fields

    private readonly TreeView _tree = new() { SelectionMode = TreeViewSelectionMode.Single, MinWidth = 140 };
    private readonly ListView _list = new()
    {
        SelectionMode = ListViewSelectionMode.Extended,
        AllowDrop = true,
        HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch
    };
    private readonly TextBlock _status = new()
    {
        TextWrapping = TextWrapping.Wrap,
        IsTextSelectionEnabled = true,
        Visibility = Visibility.Collapsed
    };
    private readonly SolidColorBrush _background = new();
    private readonly SolidColorBrush _border = new();
    private readonly SolidColorBrush _headerBackground = new();
    private readonly SolidColorBrush _headerForeground = new();
    private readonly Microsoft.UI.Xaml.Controls.Button _nameHeader = new();
    private readonly Microsoft.UI.Xaml.Controls.Button _sourceHeader = new();
    private readonly AccessibilitySettings _accessibility = new();
    private readonly UISettings _uiSettings = new();
    private readonly Dictionary<DirectoryModel, TreeViewNode> _nodes = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<TreeViewNode, DirectoryModel> _directories = [];
    private readonly Dictionary<object, GP4BrowserRow> _rows = new(ReferenceEqualityComparer.Instance);
    private GP4BrowserView? _owner;
    private TreeViewNode? _root;
    private bool _syncingTree;
    private bool _syncingList;
    private GP4BrowserRow? _editing;
    private bool _finishingEdit;
    private string? _sortColumn;
    private bool _sortDescending;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Creates the Native Browser Layout
    /// </summary>
    public GP4BrowserPlatformView()
    {
        _tree.ItemTemplate = (Microsoft.UI.Xaml.DataTemplate)XamlReader.Load(
            """
            <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
                <TreeViewItem Content="{Binding Content}" IsExpanded="{Binding IsExpanded, Mode=TwoWay}" MinHeight="30" Padding="0" />
            </DataTemplate>
            """
        );

        Background = _background;
        _tree.Background = _background;
        _list.Background = _background;
        ColumnSpacing = 8;
        Padding = new Thickness(4);
        _ = _status.RegisterPropertyChangedCallback(TextBlock.TextProperty, OnStatusTextChanged);
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Border treeBorder = new() { BorderBrush = _border, BorderThickness = new Thickness(1), Child = _tree };
        Children.Add(treeBorder);

        Grid right = new();
        right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid header = CreateColumns();
        header.Background = _headerBackground;
        ConfigureSortHeader(_nameHeader, "Name");
        ConfigureSortHeader(_sourceHeader, "Source");
        _nameHeader.Click += OnNameSortClicked;
        _sourceHeader.Click += OnSourceSortClicked;
        header.Children.Add(_nameHeader);
        SetColumn(_sourceHeader, 1);
        header.Children.Add(_sourceHeader);
        right.Children.Add(header);
        SetRow(_list, 1);
        right.Children.Add(_list);
        Border listBorder = new() { BorderBrush = _border, BorderThickness = new Thickness(1), Child = right };
        SetColumn(listBorder, 1);
        Children.Add(listBorder);
        SetRow(_status, 1);
        SetColumnSpan(_status, 2);
        Children.Add(_status);
    }

    #endregion Constructors

    #region Internal Methods

    /// <summary>
    /// Connects the Browser and Subscribes Native Events
    /// </summary>
    /// <param name="owner">Browser View</param>
    internal void Connect(GP4BrowserView owner)
    {
        Disconnect();
        _owner = owner;
        UpdateTreeWidth();
        _tree.SelectionChanged += OnTreeSelectionChanged;
        _tree.ContextRequested += OnTreeContextRequested;
        _tree.KeyDown += OnTreeKeyDown;
        ActualThemeChanged += OnThemeChanged;
        ApplyTheme();
        _list.SelectionChanged += OnListSelectionChanged;
        _list.KeyDown += OnListKeyDown;
        _list.ContextRequested += OnContextRequested;
        _list.DragOver += OnDragOver;
        _list.Drop += OnDrop;
        RefreshTree();
        RefreshItems();
    }

    /// <summary>
    /// Applies the Directory Tree Width Stored by the Browser
    /// </summary>
    internal void UpdateTreeWidth()
    {
        if (_owner is not null)
        {
            ColumnDefinitions[0].Width = new GridLength(_owner.TreeWidth);
        }
    }

    /// <summary>
    /// Disconnects Native Event Handlers
    /// </summary>
    internal void Disconnect()
    {
        if (_owner is null)
        {
            return;
        }

        _tree.SelectionChanged -= OnTreeSelectionChanged;
        _tree.ContextRequested -= OnTreeContextRequested;
        _tree.KeyDown -= OnTreeKeyDown;
        ActualThemeChanged -= OnThemeChanged;
        _list.SelectionChanged -= OnListSelectionChanged;
        _list.KeyDown -= OnListKeyDown;
        _list.ContextRequested -= OnContextRequested;
        _list.DragOver -= OnDragOver;
        _list.Drop -= OnDrop;
        _owner = null;
        _editing = null;
        _tree.RootNodes.Clear();
        ClearRows();
        _nodes.Clear();
        _directories.Clear();
    }

    /// <summary>
    /// Creates Matching Name and Source Columns
    /// </summary>
    /// <returns>Column Grid</returns>
    internal static Grid CreateColumns()
    {
        Grid grid = new();
        grid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 140 }
        );
        grid.ColumnDefinitions.Add(
            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 140 }
        );
        return grid;
    }

    /// <summary>
    /// Rebuilds the Tree and Retains Expanded Nodes
    /// </summary>
    internal void RefreshTree()
    {
        if (_owner is null)
        {
            return;
        }
        HashSet<DirectoryModel> expanded = new(
            _nodes.Where(pair => pair.Value.IsExpanded).Select(pair => pair.Key),
            ReferenceEqualityComparer.Instance
        );
        bool rootExpanded = _root?.IsExpanded ?? true;
        _syncingTree = true;

        try
        {
            _tree.RootNodes.Clear();
            _nodes.Clear();
            _directories.Clear();
            _root = new TreeViewNode { Content = "Image0", IsExpanded = rootExpanded };
            foreach (DirectoryModel directory in _owner.Roots)
            {
                _root.Children.Add(CreateNode(directory, expanded));
            }

            _tree.RootNodes.Add(_root);
            SelectTreeDirectoryCore();
        }
        finally
        {
            _syncingTree = false;
        }
    }

    /// <summary>
    /// Synchronizes the Native Tree Selection
    /// </summary>
    internal void SelectTreeDirectory()
    {
        _syncingTree = true;

        try
        {
            SelectTreeDirectoryCore();
        }
        finally
        {
            _syncingTree = false;
        }
    }

    /// <summary>
    /// Rebuilds the Rows and Restores Selection
    /// </summary>
    internal void RefreshItems()
    {
        if (_owner is null)
        {
            return;
        }

        _syncingList = true;

        try
        {
            _editing = null;
            ClearRows();

            IEnumerable<GP4BrowserItem> items = _owner.Items;

            if (_sortColumn is not null)
            {
                Func<GP4BrowserItem, string> key = _sortColumn == "Name"
                    ? item => item.Name
                    : item => item.Source;

                items = _sortDescending
                    ? items.OrderByDescending(key, StringComparer.CurrentCultureIgnoreCase)
                    : items.OrderBy(key, StringComparer.CurrentCultureIgnoreCase);
            }

            foreach (GP4BrowserItem item in items)
            {
                GP4BrowserRow row = new(item);
                row.Editor.KeyDown += OnEditorKeyDown;
                row.Editor.LostFocus += OnEditorLostFocus;
                _rows.Add(item.Model, row);
                _list.Items.Add(row.Container);
            }

            RefreshSelectionCore();
        }
        finally
        {
            _syncingList = false;
        }
    }

    /// <summary>
    /// Synchronizes the Native List Selection
    /// </summary>
    internal void RefreshSelection()
    {
        _syncingList = true;

        try
        {
            RefreshSelectionCore();
        }
        finally
        {
            _syncingList = false;
        }
    }

    /// <summary>
    /// Starts Inline Editing for the One Selected Row
    /// </summary>
    /// <returns>Whether Editing Started</returns>
    internal bool BeginRename()
    {
        if (_owner is null || _owner.SelectedItems.Count != 1 || _editing is not null)
        {
            return false;
        }

        if (!_rows.TryGetValue(_owner.SelectedItems[0].Model, out GP4BrowserRow? row))
        {
            return false;
        }

        _editing = row;
        row.Editor.Text = row.Item.Name;
        row.Name.Visibility = Visibility.Collapsed;
        row.Editor.Visibility = Visibility.Visible;
        _list.ScrollIntoView(row.Container);

        if (!DispatcherQueue.TryEnqueue(FocusRenameEditor))
        {
            _editing = null;
            row.Editor.Visibility = Visibility.Collapsed;
            row.Name.Visibility = Visibility.Visible;

            return false;
        }

        return true;
    }

    #endregion Internal Methods

    #region Private Methods

    /// <summary>
    /// Configures an Accessible Column Sorting Button
    /// </summary>
    /// <param name="button">Column Button</param>
    /// <param name="name">Column Name</param>
    private void ConfigureSortHeader(Microsoft.UI.Xaml.Controls.Button button, string name)
    {
        button.Content = name;
        button.Foreground = _headerForeground;
        button.Background = _headerBackground;
        button.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
        button.HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Left;
        button.Padding = new Thickness(12, 4, 8, 4);
        button.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
    }

    /// <summary>
    /// Cycles Sorting by Target Name
    /// </summary>
    private void OnNameSortClicked(object sender, RoutedEventArgs e)
    {
        SortBy("Name");
    }

    /// <summary>
    /// Cycles Sorting by Source Path
    /// </summary>
    private void OnSourceSortClicked(object sender, RoutedEventArgs e)
    {
        SortBy("Source");
    }

    /// <summary>
    /// Cycles Ascending, Descending, and Original Order for a Column
    /// </summary>
    /// <param name="column">Column Name</param>
    private void SortBy(string column)
    {
        if (_sortColumn != column)
        {
            _sortColumn = column;
            _sortDescending = false;
        }
        else if (!_sortDescending)
        {
            _sortDescending = true;
        }
        else
        {
            _sortColumn = null;
            _sortDescending = false;
        }

        string suffix = _sortDescending ? " (descending)" : " (ascending)";
        _nameHeader.Content = _sortColumn == "Name" ? "Name" + suffix : "Name";
        _sourceHeader.Content = _sortColumn == "Source" ? "Source" + suffix : "Source";

        RefreshItems();
    }

    /// <summary>
    /// Applies the Effective Theme and Windows High-Contrast Palette
    /// </summary>
    private void ApplyTheme()
    {
        bool dark = ActualTheme == ElementTheme.Dark;
        bool highContrast = _accessibility.HighContrast;
        _background.Color = highContrast
            ? _uiSettings.GetColorValue(UIColorType.Background)
            : dark ? Windows.UI.Color.FromArgb(255, 37, 45, 54) : Windows.UI.Color.FromArgb(255, 226, 237, 247);
        _border.Color = highContrast
            ? _uiSettings.GetColorValue(UIColorType.Foreground)
            : dark ? Windows.UI.Color.FromArgb(255, 116, 135, 155) : Windows.UI.Color.FromArgb(255, 138, 155, 173);
        _headerBackground.Color = highContrast
            ? _uiSettings.GetColorValue(UIColorType.Background)
            : Windows.UI.Color.FromArgb(255, 54, 94, 133);
        _headerForeground.Color = highContrast
            ? _uiSettings.GetColorValue(UIColorType.Foreground)
            : Microsoft.UI.Colors.White;
    }

    /// <summary>
    /// Refreshes Colors When the Effective Theme Changes
    /// </summary>
    private void OnThemeChanged(FrameworkElement sender, object args)
    {
        ApplyTheme();
    }

    /// <summary>
    /// Shows Browser Errors Only While a Message Is Present
    /// </summary>
    /// <param name="sender">Status Element</param>
    /// <param name="property">Changed Property</param>
    private void OnStatusTextChanged(DependencyObject sender, DependencyProperty property)
    {
        _status.Visibility = string.IsNullOrEmpty(_status.Text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// Detaches and Removes Native Rows
    /// </summary>
    private void ClearRows()
    {
        foreach (GP4BrowserRow row in _rows.Values)
        {
            row.Editor.KeyDown -= OnEditorKeyDown;
            row.Editor.LostFocus -= OnEditorLostFocus;
        }

        _list.Items.Clear();
        _rows.Clear();
    }

    /// <summary>
    /// Creates a Native Directory Subtree
    /// </summary>
    /// <param name="directory">Directory Model</param>
    /// <param name="expanded">Previously Expanded Directories</param>
    /// <returns>Native Node</returns>
    private TreeViewNode CreateNode(DirectoryModel directory, HashSet<DirectoryModel> expanded)
    {
        TreeViewNode node = new()
        {
            Content = directory.TargetName,
            IsExpanded = expanded.Contains(directory)
        };

        _nodes.Add(directory, node);
        _directories.Add(node, directory);

        foreach (DirectoryModel child in directory.Children)
        {
            node.Children.Add(CreateNode(child, expanded));
        }

        return node;
    }

    /// <summary>
    /// Selects and Reveals the Current Tree Node
    /// </summary>
    private void SelectTreeDirectoryCore()
    {
        if (_owner is null || _root is null)
        {
            return;
        }
        TreeViewNode? node = _owner.CurrentDirectory is null
            ? _root
            : _nodes.GetValueOrDefault(_owner.CurrentDirectory);

        if (node is null)
        {
            return;
        }

        for (TreeViewNode? parent = node.Parent; parent is not null; parent = parent.Parent)
        {
            parent.IsExpanded = true;
        }

        _tree.SelectedNode = node;
    }

    /// <summary>
    /// Selects Native Rows for the Current Model Selection
    /// </summary>
    private void RefreshSelectionCore()
    {
        if (_owner is null)
        {
            return;
        }

        _list.SelectedItems.Clear();

        foreach (GP4BrowserItem item in _owner.SelectedItems)
        {
            if (_rows.TryGetValue(item.Model, out GP4BrowserRow? row))
            {
                _list.SelectedItems.Add(row.Container);
            }
        }
    }

    /// <summary>
    /// Proposes Navigation From the Tree
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="args">Selection Change</param>
    private void OnTreeSelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs args)
    {
        if (_syncingTree || _owner is null || sender.SelectedNode is not TreeViewNode node)
        {
            return;
        }

        if (ReferenceEquals(node, _root))
        {
            _ = _owner.SetCurrentDirectory(null);
        }
        else if (_directories.TryGetValue(node, out DirectoryModel? directory))
        {
            _ = _owner.SetCurrentDirectory(directory);
        }
    }

    /// <summary>
    /// Proposes Native List Selection Changes
    /// </summary>
    /// <param name="sender">Native List</param>
    /// <param name="args">Selection Change</param>
    private void OnListSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (_syncingList || _owner is null)
        {
            return;
        }
        HashSet<object> selected = new(ReferenceEqualityComparer.Instance);

        foreach (ListViewItem item in _list.SelectedItems.OfType<ListViewItem>())
        {
            if (item.Tag is GP4BrowserRow row)
            {
                _ = selected.Add(row.Item.Model);
            }
        }
        List<GP4BrowserItem> next = [.. _owner.Items.Where(item => selected.Contains(item.Model))];

        if (!_owner.TrySelection(next))
        {
            RefreshSelection();
        }
    }

    /// <summary>
    /// Handles List Keyboard Commands
    /// </summary>
    /// <param name="sender">Native List</param>
    /// <param name="args">Keyboard Event</param>
    private void OnListKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (_owner is null || _editing is not null)
        {
            return;
        }

        if (args.Key == VirtualKey.Delete && _owner.SelectedItems.Count > 0)
        {
            RequestAction(GP4_BROWSER_ACTION.Delete);
            args.Handled = true;
        }
        else if (args.Key == VirtualKey.F2 && _owner.SelectedItems.Count == 1)
        {
            BeginRenameFromUser();
            args.Handled = true;
        }
        else if (
            args.Key == VirtualKey.C
            && (Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control)
                & Windows.UI.Core.CoreVirtualKeyStates.Down) != 0
        )
        {
            CopySelection();
            args.Handled = true;
        }
    }

    /// <summary>
    /// Copies the Selected Tree Node with Control+C
    /// </summary>
    private void OnTreeKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (
            args.Key == VirtualKey.C
            && _tree.SelectedNode?.Content is string text
            && (Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control)
                & Windows.UI.Core.CoreVirtualKeyStates.Down) != 0
        )
        {
            CopyTreeText(text);
            args.Handled = true;
        }
    }

    /// <summary>
    /// Copies a Directory Name and Reports Clipboard Errors
    /// </summary>
    private void CopyTreeText(string text)
    {
        try
        {
            DataPackage data = new();
            data.SetText(text);
            Clipboard.SetContent(data);
            _status.Text = string.Empty;
        }
        catch (Exception ex)
        {
            _status.Text = $"Copy failed: {ex.Message}".TrimEnd('.', '?', '!');
        }
    }

    /// <summary>
    /// Shows Directory Commands After Navigating to the Requested Tree Node
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="args">Context Request</param>
    private void OnTreeContextRequested(UIElement sender, ContextRequestedEventArgs args)
    {
        if (_owner is null)
        {
            return;
        }

        DependencyObject? source = args.OriginalSource as DependencyObject;
        TreeViewNode? node = null;

        while (source is not null && !ReferenceEquals(source, _tree))
        {
            if (source is TreeViewItem)
            {
                node = _tree.NodeFromContainer(source);

                if (node is not null)
                {
                    break;
                }
            }

            source = VisualTreeHelper.GetParent(source);
        }

        if (node is null && !args.TryGetPosition(_tree, out _))
        {
            node = _tree.SelectedNode;
        }

        if (node is null || (!ReferenceEquals(node, _root) && !_directories.ContainsKey(node)))
        {
            return;
        }

        DirectoryModel? directory = ReferenceEquals(node, _root) ? null : _directories[node];

        if (!_owner.SetCurrentDirectory(directory))
        {
            args.Handled = true;
            return;
        }

        MenuFlyout menu = new();
        AddDirectoryMenuItems(menu);
        AddMenuItem(menu, "Rename", () => RequestAction(GP4_BROWSER_ACTION.RenameDirectory), directory is not null);
        AddMenuItem(menu, "Delete", () => RequestAction(GP4_BROWSER_ACTION.DeleteDirectory), directory is not null);
        if (node.Content is string text)
        {
            AddMenuItem(menu, "Copy", () => CopyTreeText(text));
        }
        ShowMenu(menu, _tree, args);
    }

    /// <summary>
    /// Shows File Commands for a Row or Directory Commands for Empty List Space
    /// </summary>
    /// <param name="sender">Native List</param>
    /// <param name="args">Context Request</param>
    private void OnContextRequested(UIElement sender, ContextRequestedEventArgs args)
    {
        if (_owner is null)
        {
            return;
        }
        DependencyObject? source = args.OriginalSource as DependencyObject;

        while (source is not null && !ReferenceEquals(source, _list) && source is not ListViewItem)
        {
            source = VisualTreeHelper.GetParent(source);
        }

        GP4BrowserRow? row = (source as ListViewItem)?.Tag as GP4BrowserRow;

        if (row is null && !args.TryGetPosition(_list, out _) && _owner.SelectedItems.Count > 0)
        {
            _ = _rows.TryGetValue(_owner.SelectedItems[0].Model, out row);
        }

        if (row is not null && !_owner.SelectedItems.Any(item => ReferenceEquals(item.Model, row.Item.Model)))
        {
            if (!_owner.SetSelection([row.Item]))
            {
                args.Handled = true;
                return;
            }
        }

        MenuFlyout menu = new();

        if (row is null)
        {
            AddDirectoryMenuItems(menu);
        }
        else
        {
            AddMenuItem(menu, "Edit Paths...", () => RequestAction(GP4_BROWSER_ACTION.EditPaths), _owner.SelectedItems.Count == 1);
            AddMenuItem(menu, "Rename", BeginRenameFromUser, _owner.SelectedItems.Count == 1);
            AddMenuItem(menu, "Delete", () => RequestAction(GP4_BROWSER_ACTION.Delete), _owner.SelectedItems.Count > 0);
            AddMenuItem(menu, "Copy", CopySelection, _owner.SelectedItems.Count > 0);
        }

        ShowMenu(menu, _list, args);
    }

    /// <summary>
    /// Adds Commands That Operate on the Current Tree Directory
    /// </summary>
    /// <param name="menu">Context Menu</param>
    private void AddDirectoryMenuItems(MenuFlyout menu)
    {
        AddMenuItem(menu, "Add Files", () => RequestAction(GP4_BROWSER_ACTION.AddFiles));
        AddMenuItem(menu, "New Folder", () => RequestAction(GP4_BROWSER_ACTION.NewFolder));
        AddMenuItem(menu, "Import Directory", () => RequestAction(GP4_BROWSER_ACTION.ImportDirectory));
    }

    /// <summary>
    /// Shows a Menu at the Pointer or Focused Element
    /// </summary>
    /// <param name="menu">Context Menu</param>
    /// <param name="element">Target Element</param>
    /// <param name="args">Context Request</param>
    private static void ShowMenu(
        MenuFlyout menu,
        FrameworkElement element,
        ContextRequestedEventArgs args
    )
    {
        if (args.TryGetPosition(element, out Windows.Foundation.Point position))
        {
            menu.ShowAt(element, new Microsoft.UI.Xaml.Controls.Primitives.FlyoutShowOptions { Position = position });
        }
        else
        {
            menu.ShowAt(element);
        }

        args.Handled = true;
    }

    /// <summary>
    /// Adds an Action to a Context Menu
    /// </summary>
    /// <param name="menu">Context Menu</param>
    /// <param name="text">Menu Text</param>
    /// <param name="action">Action Callback</param>
    /// <param name="enabled">Whether Enabled</param>
    private static void AddMenuItem(
        MenuFlyout menu,
        string text,
        Action action,
        bool enabled = true
    )
    {
        MenuFlyoutItem item = new() { Text = text, IsEnabled = enabled };
        item.Click += (_, _) => action();
        menu.Items.Add(item);
    }

    /// <summary>
    /// Requests an Action From the Caller
    /// </summary>
    /// <param name="action">Requested Action</param>
    private void RequestAction(GP4_BROWSER_ACTION action)
    {
        if (_owner is not null && !_owner.RequestAction(action))
        {
            _status.Text = "No handler is registered for this action";
        }
    }

    /// <summary>
    /// Copies Selected Names and Source Paths
    /// </summary>
    private void CopySelection()
    {
        if (_owner is null || _owner.SelectedItems.Count == 0)
        {
            return;
        }
        try
        {
            DataPackage data = new();
            data.SetText(
                string.Join(
                    Environment.NewLine,
                    _owner.SelectedItems.Select(item => $"{item.Name}\t{item.Source}")
                )
            );
            Clipboard.SetContent(data);
            _status.Text = string.Empty;
        }
        catch (Exception ex)
        {
            _status.Text = $"Copy failed: {ex.Message}".TrimEnd('.', '?', '!');
        }
    }

    /// <summary>
    /// Starts a User-Initiated Rename and Reports an Immediate Failure
    /// </summary>
    private void BeginRenameFromUser()
    {
        if (!BeginRename())
        {
            _status.Text = "Could not start rename";
        }
    }

    /// <summary>
    /// Focuses the Pending Editor After the Row Is Realized
    /// </summary>
    private void FocusRenameEditor()
    {
        if (_editing is not GP4BrowserRow row)
        {
            return;
        }

        _list.UpdateLayout();

        if (!row.Editor.Focus(FocusState.Programmatic))
        {
            _editing = null;
            row.Editor.Visibility = Visibility.Collapsed;
            row.Name.Visibility = Visibility.Visible;
            _status.Text = "Could not focus the rename editor";

            return;
        }

        row.Editor.SelectAll();
    }

    /// <summary>
    /// Handles Rename Commit and Cancellation Keys
    /// </summary>
    /// <param name="sender">Rename Editor</param>
    /// <param name="args">Keyboard Event</param>
    private void OnEditorKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key == VirtualKey.Enter)
        {
            FinishRename(true);
            args.Handled = true;
        }
        else if (args.Key == VirtualKey.Escape)
        {
            FinishRename(false);
            args.Handled = true;
        }
    }

    /// <summary>
    /// Commits a Rename When the Editor Loses Focus
    /// </summary>
    /// <param name="sender">Rename Editor</param>
    /// <param name="args">Focus Event</param>
    private void OnEditorLostFocus(object sender, RoutedEventArgs args)
    {
        FinishRename(true);
    }

    /// <summary>
    /// Applies or Cancels an Inline Rename
    /// </summary>
    /// <param name="commit">Whether To Commit</param>
    private void FinishRename(bool commit)
    {
        if (_finishingEdit || _editing is not GP4BrowserRow row || _owner is null)
        {
            return;
        }

        _finishingEdit = true;
        _editing = null;

        try
        {
            if (commit && row.Editor.Text != row.Item.Name)
            {
                GP4BrowserRenameEventArgs result = _owner.RequestRename(row.Item, row.Editor.Text);

                if (result.Accepted)
                {
                    _status.Text = string.Empty;
                    RefreshTree();
                    RefreshItems();
                }
                else
                {
                    _status.Text = (result.ErrorMessage ?? "Rename was not accepted").TrimEnd('.', '?', '!');
                }
            }
        }
        catch (Exception ex)
        {
            _status.Text = $"Rename failed: {ex.Message}".TrimEnd('.', '?', '!');
        }
        finally
        {
            row.Editor.Visibility = Visibility.Collapsed;
            row.Name.Text = row.Item.Name;
            row.Name.Visibility = Visibility.Visible;
            _finishingEdit = false;
        }
    }

    /// <summary>
    /// Accepts Filesystem Storage-Item Drags
    /// </summary>
    /// <param name="sender">Native List</param>
    /// <param name="args">Drag Event</param>
    private void OnDragOver(object sender, DragEventArgs args)
    {
        if (_owner is not null && args.DataView.Contains(StandardDataFormats.StorageItems))
        {
            args.AcceptedOperation = DataPackageOperation.Copy;
            args.Handled = true;
        }
    }

    /// <summary>
    /// Reports Dropped Filesystem Paths Asynchronously
    /// </summary>
    /// <param name="sender">Native List</param>
    /// <param name="args">Drop Event</param>
    private async void OnDrop(object sender, DragEventArgs args)
    {
        if (_owner is not GP4BrowserView owner || !args.DataView.Contains(StandardDataFormats.StorageItems))
        {
            return;
        }

        args.Handled = true;
        args.AcceptedOperation = DataPackageOperation.Copy;
        DragOperationDeferral deferral = args.GetDeferral();
        DirectoryModel? directory = owner.CurrentDirectory;

        try
        {
            IReadOnlyList<Windows.Storage.IStorageItem> items = await args.DataView.GetStorageItemsAsync();
            string[] paths = [.. items.Select(item => item.Path)];

            if (paths.Length == 0 || paths.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidOperationException("All dropped items must have local filesystem paths.");
            }
            await owner.ReportDropAsync(new(directory, Array.AsReadOnly(paths)));
            _status.Text = string.Empty;
        }
        catch (Exception ex)
        {
            _status.Text = $"Drop failed: {ex.Message}".TrimEnd('.', '?', '!');
        }
        finally
        {
            deferral.Complete();
        }
    }

    #endregion Private Methods

}
