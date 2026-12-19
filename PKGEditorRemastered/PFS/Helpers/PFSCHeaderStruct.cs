using PKGEditorRemastered.Helpers;
using System.Runtime.InteropServices;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Represents the fixed-size PlayStation file system container header structure.
/// </summary>
/// <remarks>Uses sequential layout with 4-byte packing and a total size of 48 bytes.</remarks>
[StructLayout(LayoutKind.Sequential, Pack = 4, Size = Constants.HEX_30)]
internal struct PFSCHeaderStruct
{

    #region Fields

    /// <summary>
    /// PFS container magic number.
    /// </summary>
    public int Magic;

    /// <summary>
    /// Unknown header value at offset 0x4.
    /// </summary>
    public int Unknown4;

    /// <summary>
    /// Unknown header value at offset 0x8.
    /// </summary>
    public int Unknown8;

    /// <summary>
    /// The block size.
    /// </summary>
    public int BlockSize;

    /// <summary>
    /// The second block size value.
    /// </summary>
    public long BlockSize2;

    /// <summary>
    /// The offset of the block table.
    /// </summary>
    public long BlockOffsets;

    /// <summary>
    /// The zero-based index of the first block in the block table that contains the data section.
    /// </summary>
    public ulong DataStart;

    /// <summary>
    /// The length of the data section.
    /// </summary>
    public long DataLength;

    #endregion Fields

}
