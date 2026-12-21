namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// A File-Table Row in a Detached Browser Snapshot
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
    /// Entry Name
    /// </summary>
    /// <value>The name displayed in the table.</value>
    public string Name { get; } = name;

    /// <summary>
    /// Inode Size in Bytes
    /// </summary>
    /// <value>The formatted inode size, or empty for a directory.</value>
    public string Size { get; } = size;

    /// <summary>
    /// Numeric Size for Column Sorting
    /// </summary>
    public long SizeBytes { get; } = sizeBytes;

    /// <summary>
    /// Numeric Compressed Size for Column Sorting
    /// </summary>
    public long CompressedSizeBytes { get; } = compressedSizeBytes;

    /// <summary>
    /// Inode Compressed Size in Bytes
    /// </summary>
    /// <value>The formatted inode compressed size, or empty for a directory.</value>
    public string CompressedSize { get; } = compressedSize;

    /// <summary>
    /// Directory Target, or Null for a File
    /// </summary>
    /// <value>The destination directory, if this row represents one.</value>
    public PFSBrowserDirectoryModel? Directory { get; } = directory;

    /// <summary>
    /// Whether the Entry Belongs to the Inner Image
    /// </summary>
    public bool IsInnerImage { get; } = isInnerImage;

    /// <summary>
    /// Path Relative to the Image Root
    /// </summary>
    public string RelativePath { get; } = relativePath;

    #endregion Properties

}
