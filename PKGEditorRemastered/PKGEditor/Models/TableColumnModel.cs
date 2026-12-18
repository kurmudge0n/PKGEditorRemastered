namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Defines A Read-Only Grid Column And Its Typed Sort Property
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
    /// Column title.
    /// </summary>
    public string Title { get; } = title;

    /// <summary>
    /// Display property name.
    /// </summary>
    public string Property { get; } = property;

    /// <summary>
    /// Column width.
    /// </summary>
    public GridLength Width { get; } = width;

    /// <summary>
    /// Property Used By Built-In Sorting
    /// </summary>
    public string SortProperty { get; } = sortProperty;

    /// <summary>
    /// Optional display format.
    /// </summary>
    public string? Format { get; } = format;

    #endregion Properties

}
