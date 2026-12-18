using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using WinUI.TableView;
using TableView = WinUI.TableView.TableView;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Hosts A Standard Windows Data Grid With Built-In Sorting And Selection
/// </summary>
public sealed partial class StandardDataGridView : View
{

    #region Fields

    private IReadOnlyList<TableColumnModel> _columns = [];
    private List<object> _items = [];
    private readonly List<object> _detachedSelection = [];
    private TableView? _grid;
    private bool _multiple;
    private bool _single;
    private bool _restoringSortSelection;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Selected Entries Used By Browser Actions
    /// </summary>
    public IList<object> SelectedItems => _grid?.SelectedItems ?? _detachedSelection;

    /// <summary>
    /// Browser Selection Notification
    /// </summary>
    public event EventHandler? SelectionChanged;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Configures Columns And Selection Without Reimplementing Grid Layout
    /// </summary>
    /// <param name="columns">Column Definitions</param>
    /// <param name="multiple">Whether File Selection Is Enabled</param>
    /// <param name="single">Whether One Row Can Be Selected For Entry Actions</param>
    public void Configure(
        IReadOnlyList<TableColumnModel> columns,
        bool multiple,
        bool single = false
    )
    {
        _columns = columns;

        _multiple = multiple;

        _single = single;

        if (_grid is not null)
        {
            ConfigureGrid(_grid);
        }
    }

    /// <summary>
    /// Replaces The Current Folder Or Package Entries
    /// </summary>
    /// <param name="items">Original Entries</param>
    public void SetItems(
        IEnumerable<object> items
    )
    {
        if (_single && _grid is not null)
        {
            _grid.SelectedItem = null;
        }
        else if (_multiple)
        {
            SelectedItems.Clear();
        }

        _detachedSelection.Clear();

        _items = [.. items];

        _grid?.ItemsSource = _items;
    }

    #endregion Public Methods

    #region Internal Methods

    /// <summary>
    /// Attaches The Native Grid
    /// </summary>
    /// <param name="grid">Native Grid</param>
    internal void Connect(
        TableView grid
    )
    {
        _grid = grid;

        ConfigureGrid(grid);

        grid.ItemsSource = _items;

        if (_single)
        {
            grid.SelectedItem = _detachedSelection.FirstOrDefault();
        }
        else if (_multiple)
        {
            foreach (object item in _detachedSelection)
            {
                grid.SelectedItems.Add(item);
            }
        }

        _detachedSelection.Clear();

        grid.SelectionChanged += OnNativeSelectionChanged;

        grid.Sorting += OnSorting;

        grid.ClearSorting += OnClearSorting;

        grid.ActualThemeChanged += OnGridThemeChanged;
    }

    /// <summary>
    /// Detaches Native Event Subscriptions
    /// </summary>
    /// <param name="grid">Native Grid</param>
    internal void Disconnect(
        TableView grid
    )
    {
        _detachedSelection.Clear();
        _detachedSelection.AddRange(grid.SelectedItems);

        grid.SelectionChanged -= OnNativeSelectionChanged;

        grid.Sorting -= OnSorting;

        grid.ClearSorting -= OnClearSorting;

        grid.ActualThemeChanged -= OnGridThemeChanged;

        _grid = null;
    }

    #endregion Internal Methods

    #region Private Methods

    /// <summary>
    /// Uses Native Columns And The Native Select-All Corner Checkbox
    /// </summary>
    /// <param name="grid">Native Grid</param>
    private void ConfigureGrid(
        TableView grid
    )
    {
        grid.AutoGenerateColumns = false;

        grid.IsReadOnly = true;

        grid.CanSortColumns = true;

        grid.CanFilterColumns = false;

        grid.RowMinHeight = 30;

        grid.HeadersVisibility = _multiple ? TableViewHeadersVisibility.All : TableViewHeadersVisibility.Columns;

        grid.GridLinesVisibility = _multiple ? TableViewGridLinesVisibility.Vertical : TableViewGridLinesVisibility.All;

        grid.Resources["TableViewRowCornerRadius"] = new Microsoft.UI.Xaml.CornerRadius(0);

        ConfigureTheme(grid);

        Microsoft.UI.Xaml.Style headerStyle = new(typeof(TableViewColumnHeader));

        headerStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(
            Microsoft.UI.Xaml.Controls.Control.PaddingProperty,
            new Microsoft.UI.Xaml.Thickness(6, 0, 6, 0)
        ));

        grid.ColumnHeaderStyle = headerStyle;

        grid.SelectionUnit = TableViewSelectionUnit.Row;

        grid.SelectionMode = _multiple
            ? Microsoft.UI.Xaml.Controls.ListViewSelectionMode.Multiple
            : _single
                ? Microsoft.UI.Xaml.Controls.ListViewSelectionMode.Single
                : Microsoft.UI.Xaml.Controls.ListViewSelectionMode.None;

        grid.CornerButtonMode = _multiple ? TableViewCornerButtonMode.SelectAll : TableViewCornerButtonMode.None;

        grid.Columns.Clear();

        foreach (TableColumnModel column in _columns)
        {
            TableViewTextColumn nativeColumn = _multiple
                ? new FileSelectionGridColumn()
                : new SelectableTextGridColumn { SelectRowOnFocus = _single };

            nativeColumn.Header = column.Title;

            nativeColumn.Width = new Microsoft.UI.Xaml.GridLength(column.Width.Value,
                column.Width.IsStar ? Microsoft.UI.Xaml.GridUnitType.Star : Microsoft.UI.Xaml.GridUnitType.Pixel);

            nativeColumn.Binding = new Microsoft.UI.Xaml.Data.Binding
            {
                Path = new Microsoft.UI.Xaml.PropertyPath(column.Property),
                Converter = new GridCellFormatConverter(column.Format)
            };

            nativeColumn.OperationContentBinding = new Microsoft.UI.Xaml.Data.Binding
            {
                Path = new Microsoft.UI.Xaml.PropertyPath(column.SortProperty)
            };

            Microsoft.UI.Xaml.Style cellStyle = new(typeof(TableViewCell));

            cellStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(
                Microsoft.UI.Xaml.Controls.Control.PaddingProperty, new Microsoft.UI.Xaml.Thickness(0)));

            cellStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(
                Microsoft.UI.Xaml.Controls.Control.CornerRadiusProperty, new Microsoft.UI.Xaml.CornerRadius(0)));

            if (_multiple)
            {
                cellStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(
                    Microsoft.UI.Xaml.Controls.Control.BorderThicknessProperty,
                    new Microsoft.UI.Xaml.Thickness(0, 0, 0, 1)
                ));

                cellStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(
                    Microsoft.UI.Xaml.Controls.Control.BorderBrushProperty,
                    grid.Resources["BrowserGridBorder"]
                ));
            }

            nativeColumn.CellStyle = cellStyle;

            grid.Columns.Add(nativeColumn);
        }
    }

    /// <summary>
    /// Applies The Browser Palette When The System Theme Changes
    /// </summary>
    /// <param name="sender">Native Grid</param>
    /// <param name="e">Theme Event</param>
    private void OnGridThemeChanged(
        Microsoft.UI.Xaml.FrameworkElement sender,
        object e
    )
    {
        if (sender is TableView grid)
        {
            ConfigureTheme(grid);
        }
    }

    /// <summary>
    /// Shares The PFS Browser Blue-Gray Palette Across All Native Grids
    /// </summary>
    /// <param name="grid">Native Grid</param>
    private static void ConfigureTheme(
        TableView grid
    )
    {
        bool dark = Application.Current?.RequestedTheme == AppTheme.Dark;

        Microsoft.UI.Xaml.Media.SolidColorBrush background =
            grid.Resources.TryGetValue("BrowserGridBackground", out object existingBackground)
                && existingBackground is Microsoft.UI.Xaml.Media.SolidColorBrush backgroundBrush
                    ? backgroundBrush
                    : new Microsoft.UI.Xaml.Media.SolidColorBrush();

        background.Color = dark
            ? Windows.UI.Color.FromArgb(255, 37, 45, 54)
            : Windows.UI.Color.FromArgb(255, 226, 237, 247);

        Microsoft.UI.Xaml.Media.SolidColorBrush border =
            grid.Resources.TryGetValue("BrowserGridBorder", out object existingBorder)
                && existingBorder is Microsoft.UI.Xaml.Media.SolidColorBrush borderBrush
                    ? borderBrush
                    : new Microsoft.UI.Xaml.Media.SolidColorBrush();

        border.Color = dark
            ? Windows.UI.Color.FromArgb(255, 116, 135, 155)
            : Windows.UI.Color.FromArgb(255, 138, 155, 173);

        Microsoft.UI.Xaml.Media.SolidColorBrush header = new(Windows.UI.Color.FromArgb(255, 54, 94, 133));

        Microsoft.UI.Xaml.Media.SolidColorBrush foreground =
            grid.Resources.TryGetValue("TableViewRowForeground", out object existingForeground)
                && existingForeground is Microsoft.UI.Xaml.Media.SolidColorBrush existingBrush
                    ? existingBrush
                    : new Microsoft.UI.Xaml.Media.SolidColorBrush();

        foreground.Color = dark ? Microsoft.UI.Colors.WhiteSmoke : Windows.UI.Color.FromArgb(255, 32, 33, 36);

        grid.Background = background;

        grid.AlternateRowBackground = background;

        grid.BorderBrush = border;

        grid.Resources["BrowserGridBackground"] = background;

        grid.Resources["BrowserGridBorder"] = border;

        grid.Resources["TableViewBorderBrush"] = border;

        grid.Resources["TableViewHorizontalGridLineStroke"] = border;

        grid.Resources["TableViewVerticalGridLineStroke"] = border;

        grid.Resources["TableViewHeaderRowBackground"] = header;

        grid.Resources["TableViewHeaderForeground"] = new Microsoft.UI.Xaml.Media.SolidColorBrush(
            Microsoft.UI.Colors.White
        );

        grid.Resources["TableViewRowBackground"] = background;

        grid.Resources["TableViewRowForeground"] = foreground;
    }

    /// <summary>
    /// Forwards Native Selection Changes To Browser Actions
    /// </summary>
    /// <param name="sender">Native Grid</param>
    /// <param name="e">Selection Change</param>
    private void OnNativeSelectionChanged(
        object sender,
        Microsoft.UI.Xaml.Controls.SelectionChangedEventArgs e
    )
    {
        if (!_restoringSortSelection)
        {
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Preserves Selection Before Built-In Column Sorting
    /// </summary>
    /// <param name="sender">Native Grid</param>
    /// <param name="e">Sort Request</param>
    private void OnSorting(
        object? sender,
        TableViewSortingEventArgs e
    )
    {
        if (sender is TableView grid)
        {
            PreserveSortSelection(grid);
        }
    }

    /// <summary>
    /// Preserves Selection Before Clearing A Native Sort
    /// </summary>
    /// <param name="sender">Native Grid</param>
    /// <param name="e">Clear Sort Request</param>
    private void OnClearSorting(
        object? sender,
        TableViewClearSortingEventArgs e
    )
    {
        if (sender is TableView grid)
        {
            PreserveSortSelection(grid);
        }
    }

    /// <summary>
    /// Restores Row Identities After The Grid Reorders Its Collection View
    /// </summary>
    /// <param name="grid">Native Grid</param>
    private void PreserveSortSelection(
        TableView grid
    )
    {
        if (_restoringSortSelection || grid.SelectedItems.Count == 0)
        {
            return;
        }

        List<object> selected = [.. grid.SelectedItems];
        List<object> items = _items;

        _restoringSortSelection = true;

        bool queued = grid.DispatcherQueue.TryEnqueue(() =>
        {
            try
            {
                if (ReferenceEquals(_grid, grid) && ReferenceEquals(_items, items))
                {
                    if (_single)
                    {
                        grid.SelectedItem = selected.FirstOrDefault();
                    }
                    else if (_multiple)
                    {
                        grid.SelectedItems.Clear();

                        foreach (object item in selected)
                        {
                            grid.SelectedItems.Add(item);
                        }
                    }
                }
            }
            finally
            {
                _restoringSortSelection = false;

                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        });

        if (!queued)
        {
            _restoringSortSelection = false;

            throw new InvalidOperationException("Could not preserve grid selection after sorting.");
        }
    }

    #endregion Private Methods

}
