namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a File or Directory in a PFS Image
/// </summary>
public abstract class PFSReaderNode
{

    #region Properties

    /// <summary>
    /// Parent Directory
    /// </summary>
    public PFSReaderDirectory? Parent { get; set; }

    /// <summary>
    /// Node Name
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Node Offset
    /// </summary>
    public long Offset { get; set; }

    /// <summary>
    /// Node Size
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Node Compressed Size
    /// </summary>
    public long CompressedSize { get; set; }

    /// <summary>
    /// Node Inode Number
    /// </summary>
    public uint InodeNumber { get; set; }

    #endregion Properties

    #region Properties

    /// <summary>
    /// Full Node Path
    /// </summary>
    /// <value>Full path of the node</value>
    public string FullPath => Parent is not null
        ? Parent.FullPath + "/" + Name
        : Name;

    #endregion Properties

}
