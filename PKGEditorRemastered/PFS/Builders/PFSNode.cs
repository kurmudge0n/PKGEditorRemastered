using PKGEditorRemastered.PFS.Models;
using System;
using System.IO;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a Node in a PlayStation File System
/// </summary>
/// <remarks>
/// Provides the node's parent, name, inode, size information, and full path.
/// </remarks>
public abstract class PFSNode
{

    #region Fields

    /// <summary>
    /// Stores the Inode Model Associated with the PFS Node
    /// </summary>
    private PFSInodeModel? _inode;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The PFS Node Inode
    /// </summary>
    public PFSInodeModel Inode
    {
        get => _inode ?? throw new InvalidOperationException("The PFS node inode was not initialized.");
        set => _inode = value;
    }

    /// <summary>
    /// Gets the Size
    /// </summary>
    public virtual long Size { get; protected set; }

    /// <summary>
    /// Gets the Compressed Size of the Node
    /// </summary>
    public virtual long CompressedSize => Size;

    /// <summary>
    /// Gets or Sets the Parent Directory
    /// </summary>
    public PFSDirectory? Parent { get; set; }

    /// <summary>
    /// Gets or Sets the Name of the Node
    /// </summary>
    public string? Name { get; set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Returns the Complete Path of This Filesystem Node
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
