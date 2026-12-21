using PKGEditorRemastered.Helpers;
using System.Runtime.InteropServices;

namespace PKGEditorRemastered.PFS.Structures;

/// <summary>
/// Represents the Fixed-Size PlayStation File System Container Header Structure
/// </summary>
/// <remarks>Uses sequential layout with 4-byte packing and a total size of 48 bytes.</remarks>
[StructLayout(LayoutKind.Sequential, Pack = 4, Size = Constants.HEX_30)]
internal struct PFSCHeaderStruct
{

    #region Fields

    /// <summary>
    /// PFS Container Magic Number
    /// </summary>
    public int Magic;

    /// <summary>
    /// Unknown Header Value at Offset 0x4
    /// </summary>
    public int Unknown4;

    /// <summary>
    /// Unknown Header Value at Offset 0x8
    /// </summary>
    public int Unknown8;

    /// <summary>
    /// The Block Size
    /// </summary>
    public int BlockSize;

    /// <summary>
    /// The Second Block Size Value
    /// </summary>
    public long BlockSize2;

    /// <summary>
    /// The Offset of the Block Table
    /// </summary>
    public long BlockOffsets;

    /// <summary>
    /// The Zero-Based Index of the First Block in the Block Table That Contains the Data Section
    /// </summary>
    public ulong DataStart;

    /// <summary>
    /// The Length of the Data Section
    /// </summary>
    public long DataLength;

    #endregion Fields

}
