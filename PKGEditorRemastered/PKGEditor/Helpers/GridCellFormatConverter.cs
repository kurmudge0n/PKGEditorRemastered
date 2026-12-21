using System;
using System.Globalization;
using IValueConverter = Microsoft.UI.Xaml.Data.IValueConverter;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Formats Display Values While Leaving Native Sorting Values Unchanged
/// </summary>
/// <param name="format">Optional Display Format</param>
public sealed partial class GridCellFormatConverter(
    string? format
) : IValueConverter
{

    #region Public Methods

    /// <summary>
    /// Formats a Read-Only Grid Cell
    /// </summary>
    /// <param name="value">Cell Value</param>
    /// <param name="targetType">Target Type</param>
    /// <param name="parameter">Converter Parameter</param>
    /// <param name="language">Binding Language</param>
    /// <returns>Formatted Cell Text</returns>
    public object Convert(
        object value,
        Type targetType,
        object parameter,
        string language
    )
    {
        return format is null
            ? System.Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty
            : string.Format(CultureInfo.CurrentCulture, format, value);
    }

    /// <summary>
    /// Rejects Edits to Read-Only Grid Cells
    /// </summary>
    /// <param name="value">Cell Value</param>
    /// <param name="targetType">Target Type</param>
    /// <param name="parameter">Converter Parameter</param>
    /// <param name="language">Binding Language</param>
    /// <returns>No Converted Value</returns>
    /// <exception cref="NotSupportedException">The Grid Is Read-Only</exception>
    public object ConvertBack(
        object value,
        Type targetType,
        object parameter,
        string language
    )
    {
        throw new NotSupportedException("The grid is read-only.");
    }

    #endregion Public Methods

}
