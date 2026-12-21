using Microsoft.Maui;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Defines a Read-Only Grid Column and Its Typed Sort Property
/// </summary>
/// <param name="title">Column Title</param>
/// <param name="property">Display Property</param>
/// <param name="width">Column Width</param>
/// <param name="sortProperty">Typed Sort Property</param>
/// <param name="format">Display Format</param>
public sealed class TableColumnModel(
    string title,
    string property,
    GridLength width,
    string sortProperty,
    string? format = null
)
{

    #region Properties

    /// <summary>
    /// Column Title
    /// </summary>
    public string Title { get; } = title;

    /// <summary>
    /// Display Property Name
    /// </summary>
    public string Property { get; } = property;

    /// <summary>
    /// Column Width
    /// </summary>
    public GridLength Width { get; } = width;

    /// <summary>
    /// Property Used by Built-in Sorting
    /// </summary>
    public string SortProperty { get; } = sortProperty;

    /// <summary>
    /// Optional Display Format
    /// </summary>
    public string? Format { get; } = format;

    #endregion Properties

}
