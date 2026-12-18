using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinUI.TableView;
using Thickness = Microsoft.UI.Xaml.Thickness;
using VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Displays Read-Only Grid Text That Supports Highlighting And Copying
/// </summary>
public class SelectableTextGridColumn : TableViewTextColumn
{

    #region Properties

    /// <summary>
    /// Whether Focusing Cell Text Selects Its Single-Selection Row
    /// </summary>
    public bool SelectRowOnFocus { get; set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Enables Native Text Selection Without Changing Display Bindings Or Sorting
    /// </summary>
    /// <param name="cell">Native Grid Cell</param>
    /// <param name="dataItem">Row Data</param>
    /// <returns>Selectable Cell Text</returns>
    public override FrameworkElement GenerateElement(
        TableViewCell cell,
        object? dataItem
    )
    {
        TextBox text = new()
        {
            IsReadOnly = true,
            BorderThickness = new Thickness(0),
            Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent),
            Padding = new Thickness(0),
            Margin = new Thickness(6, 0, 6, 0),
            MinHeight = 0,
            MinWidth = 0,
            VerticalAlignment = VerticalAlignment.Center
        };

        text.SetBinding(TextBox.TextProperty, Binding);

        if (SelectRowOnFocus)
        {
            text.GotFocus += OnTextGotFocus;
        }

        return text;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Selects An Entry Row Without Preventing Text Highlighting
    /// </summary>
    /// <param name="sender">Cell Text</param>
    /// <param name="e">Focus Event</param>
    private static void OnTextGotFocus(
        object sender,
        RoutedEventArgs e
    )
    {
        DependencyObject? current = sender as DependencyObject;

        while (current is not null)
        {
            if (current is TableViewRow row)
            {
                row.IsSelected = true;

                return;
            }

            current = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(current);
        }
    }

    #endregion Private Methods

}
