using System.Runtime.InteropServices;

namespace PKGEditorRemastered.Helpers.Structures;

/// <summary>
/// Provides Overlapping Numeric and Byte-Buffer Views of the Same Eight-Byte Storage
/// </summary>
/// <remarks>
/// Each field begins at offset zero and shares the same storage. Reading a field interprets those bytes
/// according to that field's type.
/// </remarks>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe struct StorageStruct
{

    #region Public Fields

    /// <summary>
    /// The Unsigned 8-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public byte U8;

    /// <summary>
    /// The Signed 8-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public sbyte S8;

    /// <summary>
    /// The Unsigned 16-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public ushort U16;

    /// <summary>
    /// The Signed 16-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public short S16;

    /// <summary>
    /// The Unsigned 32-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public uint U32;

    /// <summary>
    /// The Signed 32-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public int S32;

    /// <summary>
    /// The Unsigned 64-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public ulong U64;

    /// <summary>
    /// The Signed 64-Bit Value
    /// </summary>
    [FieldOffset(0)]
    public long S64;

    /// <summary>
    /// The 32-Bit Floating-Point Value
    /// </summary>
    [FieldOffset(0)]
    public float F32;

    /// <summary>
    /// The 64-Bit Floating-Point Value
    /// </summary>
    [FieldOffset(0)]
    public double F64;

    /// <summary>
    /// The Byte Buffer
    /// </summary>
    [FieldOffset(0)]
    public fixed byte Buffer[8];

    #endregion Public Fields

}
