namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// A file-table row in a detached browser snapshot.
/// </summary>
/// <param name="name">Entry name.</param>
/// <param name="size">Size column, or empty for a directory.</param>
/// <param name="compressedSize">Compressed size column, or empty for a directory.</param>
/// <param name="directory">Directory target, or null for a file.</param>
/// <param name="isInnerImage">Whether the entry belongs to the inner image.</param>
/// <param name="relativePath">Path relative to the image root.</param>
/// <param name="sizeBytes">Numeric Size</param>
/// <param name="compressedSizeBytes">Numeric Compressed Size</param>
internal sealed class PFSBrowserEntryModel(
    string name,
    string size,
    string compressedSize,
    PFSBrowserDirectoryModel? directory,
    bool isInnerImage,
    string relativePath,
    long sizeBytes = 0,
    long compressedSizeBytes = 0
)
{

    #region Properties

    /// <summary>
    /// Entry name.
    /// </summary>
    /// <value>The name displayed in the table.</value>
    public string Name { get; } = name;

    /// <summary>
    /// Inode size in bytes.
    /// </summary>
    /// <value>The formatted inode size, or empty for a directory.</value>
    public string Size { get; } = size;

    /// <summary>
    /// Numeric size for column sorting.
    /// </summary>
    public long SizeBytes { get; } = sizeBytes;

    /// <summary>
    /// Numeric compressed size for column sorting.
    /// </summary>
    public long CompressedSizeBytes { get; } = compressedSizeBytes;

    /// <summary>
    /// Inode compressed size in bytes.
    /// </summary>
    /// <value>The formatted inode compressed size, or empty for a directory.</value>
    public string CompressedSize { get; } = compressedSize;

    /// <summary>
    /// Directory target, or null for a file.
    /// </summary>
    /// <value>The destination directory, if this row represents one.</value>
    public PFSBrowserDirectoryModel? Directory { get; } = directory;

    /// <summary>
    /// Whether The Entry Belongs To The Inner Image
    /// </summary>
    public bool IsInnerImage { get; } = isInnerImage;

    /// <summary>
    /// Path Relative To The Image Root
    /// </summary>
    public string RelativePath { get; } = relativePath;

    #endregion Properties

}
