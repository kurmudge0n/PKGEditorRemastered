namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Defines Permissions and Node Types for a PlayStation File System Inode
/// </summary>
/// <remarks>
/// The values can be combined to represent read, write, execute, directory, and file attributes.
/// </remarks>
public enum INODE_MODE : ushort
{

    /// <summary>
    /// Opens a File for Reading
    /// </summary>
    ORead = 1,

    /// <summary>
    /// Opens a File for Writing
    /// </summary>
    OWrite = 2,

    /// <summary>
    /// Open a File for Execution
    /// </summary>
    OExecute = 4,

    /// <summary>
    /// Permits Group Members to Read the Inode
    /// </summary>
    GRead = 8,

    /// <summary>
    /// Allows Group Members to Write to the Inode
    /// </summary>
    GWrite = 16,

    /// <summary>
    /// Represents Execute Permission for the Group
    /// </summary>
    GExecute = 32,

    /// <summary>
    /// Permits Users to Read the Inode
    /// </summary>
    URead = 64,

    /// <summary>
    /// Allows Users to Write to the Inode
    /// </summary>
    UWrite = 128,

    /// <summary>
    /// Represents Execute Permission for the User
    /// </summary>
    UExecute = 256,

    /// <summary>
    /// Identifies a Directory Inode
    /// </summary>
    Dir = 16384,

    /// <summary>
    /// Represents a File Inode
    /// </summary>
    File = 32768

}
