namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Defines permissions and node types for a PlayStation file system inode.
/// </summary>
/// <remarks>
/// The values can be combined to represent read, write, execute, directory, and file attributes.
/// </remarks>
public enum INODE_MODE : ushort
{

    /// <summary>
    /// Opens a file for reading.
    /// </summary>
    ORead = 1,

    /// <summary>
    /// Opens a file for writing.
    /// </summary>
    OWrite = 2,

    /// <summary>
    /// Open a file for execution.
    /// </summary>
    OExecute = 4,

    /// <summary>
    /// Permits group members to read the inode.
    /// </summary>
    GRead = 8,

    /// <summary>
    /// Allows group members to write to the inode.
    /// </summary>
    GWrite = 16,

    /// <summary>
    /// Represents execute permission for the group.
    /// </summary>
    GExecute = 32,

    /// <summary>
    /// Permits users to read the inode.
    /// </summary>
    URead = 64,

    /// <summary>
    /// Allows users to write to the inode.
    /// </summary>
    UWrite = 128,

    /// <summary>
    /// Represents execute permission for the user.
    /// </summary>
    UExecute = 256,

    /// <summary>
    /// Identifies a directory inode.
    /// </summary>
    Dir = 16384,

    /// <summary>
    /// Represents a file inode.
    /// </summary>
    File = 32768

}
