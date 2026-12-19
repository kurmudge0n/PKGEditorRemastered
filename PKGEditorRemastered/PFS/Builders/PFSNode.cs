using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a node in a PlayStation file system.
/// </summary>
/// <remarks>
/// Provides the node's parent, name, inode, size information, and full path.
/// </remarks>
public abstract class PFSNode
{

    #region Fields

    /// <summary>
    /// Stores the inode model associated with the PFS node.
    /// </summary>
    private PFSInodeModel? _inode;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The PFS node inode.
    /// </summary>
    public PFSInodeModel Inode
    {
        get => _inode ?? throw new InvalidOperationException("The PFS node inode was not initialized.");
        set => _inode = value;
    }

    /// <summary>
    /// Gets the size.
    /// </summary>
    public virtual long Size { get; protected set; }

    /// <summary>
    /// Gets the compressed size of the node.
    /// </summary>
    public virtual long CompressedSize => Size;

    /// <summary>
    /// Gets or sets the parent directory.
    /// </summary>
    public PFSDirectory? Parent { get; set; }

    /// <summary>
    /// Gets or sets the name of the node.
    /// </summary>
    public string? Name { get; set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Returns the complete path of this filesystem node.
    /// </summary>
    /// <param name="suffix">Suffix to Append</param>
    /// <returns>The full path of this filesystem node.</returns>
    /// <exception cref="InvalidDataException">
    /// A PFS filesystem node is missing its name.
    /// </exception>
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
