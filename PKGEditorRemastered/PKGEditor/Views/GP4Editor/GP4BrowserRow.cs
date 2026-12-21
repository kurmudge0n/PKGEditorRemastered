using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PKGEditorRemastered.PKGEditor.Models;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Thickness = Microsoft.UI.Xaml.Thickness;
using Visibility = Microsoft.UI.Xaml.Visibility;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Native Controls for One GP4 Browser Item
/// </summary>
internal sealed class GP4BrowserRow
{

    #region Constructors

    /// <summary>
    /// Creates a Row for an Item
    /// </summary>
    /// <param name="item">GP4 Item</param>
    public GP4BrowserRow(GP4BrowserItem item)
    {
        Item = item;

        Grid content = GP4BrowserPlatformView.CreateColumns();
        Grid nameCell = new();

        Name = new TextBlock
        {
            Text = item.Name,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center
        };

        Editor = new TextBox { Visibility = Visibility.Collapsed };
        nameCell.Children.Add(Name);
        nameCell.Children.Add(Editor);
        content.Children.Add(nameCell);

        TextBlock source = new()
        {
            Text = item.Source,
            TextTrimming = TextTrimming.CharacterEllipsis,
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center
        };

        Grid.SetColumn(source, 1);
        content.Children.Add(source);

        Container = new ListViewItem
        {
            Content = content,
            Tag = this,
            MinHeight = 30,
            Padding = new Thickness(12, 0, 12, 0),
            HorizontalContentAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch
        };
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Caller-Owned Item
    /// </summary>
    public GP4BrowserItem Item { get; }

    /// <summary>
    /// Selectable Native Container
    /// </summary>
    public ListViewItem Container { get; }

    /// <summary>
    /// Displayed Target Name
    /// </summary>
    public TextBlock Name { get; }

    /// <summary>
    /// Inline Target-Name Editor
    /// </summary>
    public TextBox Editor { get; }

    #endregion Properties

}
