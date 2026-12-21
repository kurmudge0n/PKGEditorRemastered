namespace PKGEditorRemastered.PFS.Structures;

/// <summary>
/// Data Structure Used in Signed 32-Bit PlayStation File System Images, and in Any
/// Signed PlayStation File System Header
/// </summary>
public struct BlockSignature32Struct
{

    #region Fields

    /// <summary>
    /// Block Signature
    /// </summary>
    public byte[] Signature;

    /// <summary>
    /// Block Index
    /// </summary>
    public int Block;

    #endregion Fields

}
