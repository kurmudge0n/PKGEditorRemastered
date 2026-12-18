using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// PFS Builder Node
/// </summary>
public abstract class PFSNode
{

    #region Fields

    /// <summary>
    /// Parent Directory
    /// </summary>
    public PFSDirectory? Parent;

    /// <summary>
    /// Node Name
    /// </summary>
    public string? Name;

    /// <summary>
    /// Node Inode
    /// </summary>
    private PFSInodeModel? _inode;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Node Inode
    /// </summary>
    /// <value>Initialized Inode</value>
    public PFSInodeModel Inode
    {
        get => _inode ?? throw new InvalidOperationException("The PFS node inode was not initialized.");
        set => _inode = value;
    }

    /// <summary>
    /// Size On Disk
    /// </summary>
    /// <value>Size In Bytes</value>
    public virtual long Size { get; protected set; }

    /// <summary>
    /// Logical File Size
    /// </summary>
    /// <value>Compressed Size In Bytes</value>
    public virtual long CompressedSize => Size;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Full Path In Image
    /// </summary>
    /// <param name="suffix">Optional Suffix</param>
    /// <returns>Full Path</returns>
    public string FullPath(string suffix = "")
    {
        // A null parent indicates that this node is the root directory, which has no name.
        if (Parent is null)
        {
            return suffix;
        }

        string nodeName = Name ?? throw new InvalidDataException("A PFS filesystem node is missing its name.");

        return Parent.FullPath($"/{nodeName}{suffix}");
    }

    #endregion Public Methods

}
