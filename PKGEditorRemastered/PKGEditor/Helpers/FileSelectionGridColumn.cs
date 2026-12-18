using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using WinUI.TableView;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Toggles File Selection Consistently When A Data Cell Is Clicked
/// </summary>
public sealed class FileSelectionGridColumn : SelectableTextGridColumn
{

    #region Public Methods

    /// <summary>
    /// Creates A Full-Cell Pointer Target Without Changing Native Column Layout
    /// </summary>
    /// <param name="cell">Native Grid Cell</param>
    /// <param name="dataItem">File Entry</param>
    /// <returns>Cell Content</returns>
    public override FrameworkElement GenerateElement(
        TableViewCell cell,
        object? dataItem
    )
    {
        Microsoft.UI.Xaml.Controls.Border target = new()
        {
            Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent),
            Child = base.GenerateElement(cell, dataItem),
            HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch,
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Stretch
        };

        target.PointerPressed += OnCellPointerPressed;

        return target;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Toggles A Row Before The Grid Starts Its Drag-Selection Gesture
    /// </summary>
    /// <param name="sender">Cell Pointer Target</param>
    /// <param name="e">Pointer Event</param>
    private void OnCellPointerPressed(
        object sender,
        PointerRoutedEventArgs e
    )
    {
        if (sender is not FrameworkElement target || !e.GetCurrentPoint(target).Properties.IsLeftButtonPressed)
        {
            return;
        }

        DependencyObject? source = e.OriginalSource as DependencyObject;

        while (source is not null && !ReferenceEquals(source, target))
        {
            if (source is Microsoft.UI.Xaml.Controls.TextBlock or Microsoft.UI.Xaml.Controls.TextBox)
            {
                return;
            }

            source = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(source);
        }

        DependencyObject? current = target;

        while (current is not null)
        {
            if (current is TableViewRow row)
            {
                row.IsSelected = !row.IsSelected;

                e.Handled = true;

                return;
            }

            current = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(current);
        }
    }

    #endregion Private Methods

}
