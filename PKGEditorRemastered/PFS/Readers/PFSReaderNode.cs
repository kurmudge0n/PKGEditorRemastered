namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a file or directory in a PFS image.
/// </summary>
public abstract class PFSReaderNode
{

    #region Fields

    /// <summary>
    /// Parent
    /// </summary>
    public PFSReaderDir? Parent;

    /// <summary>
    /// Name
    /// </summary>
    public required string Name;

    /// <summary>
    /// Offset
    /// </summary>
    public long Offset;

    /// <summary>
    /// Size
    /// </summary>
    public long Size;

    /// <summary>
    /// Compressed Size
    /// </summary>
    public long CompressedSize;

    /// <summary>
    /// Ino
    /// </summary>
    public uint InodeNumber;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Full Name
    /// </summary>
    /// <value>Full path of the node</value>
    public string FullName => Parent is not null
        ? Parent.FullName + "/" + Name
        : Name;

    #endregion Properties

}
