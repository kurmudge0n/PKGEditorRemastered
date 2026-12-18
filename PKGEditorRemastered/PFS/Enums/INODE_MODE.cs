namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// Inode Mode
/// </summary>
public enum INODE_MODE : ushort
{

    /// <summary>
    /// O Read
    /// </summary>
    ORead = 1,

    /// <summary>
    /// O Write
    /// </summary>
    OWrite = 2,

    /// <summary>
    /// O Execute
    /// </summary>
    OExecute = 4,

    /// <summary>
    /// G Read
    /// </summary>
    GRead = 8,

    /// <summary>
    /// G Write
    /// </summary>
    GWrite = 16,

    /// <summary>
    /// G Execute
    /// </summary>
    GExecute = 32,

    /// <summary>
    /// U Read
    /// </summary>
    URead = 64,

    /// <summary>
    /// U Write
    /// </summary>
    UWrite = 128,

    /// <summary>
    /// U Execute
    /// </summary>
    UExecute = 256,

    /// <summary>
    /// Dir
    /// </summary>
    Dir = 16384,

    /// <summary>
    /// File
    /// </summary>
    File = 32768,
}
