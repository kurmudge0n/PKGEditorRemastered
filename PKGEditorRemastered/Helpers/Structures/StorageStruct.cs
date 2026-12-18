using System.Runtime.InteropServices;

namespace PKGEditorRemastered.Helpers.Structures;

/// <summary>
/// Provides overlapping numeric and byte-buffer views of the same eight-byte storage.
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
    /// The unsigned 8-bit value.
    /// </summary>
    [FieldOffset(0)]
    public byte U8;

    /// <summary>
    /// The signed 8-bit value.
    /// </summary>
    [FieldOffset(0)]
    public sbyte S8;

    /// <summary>
    /// The unsigned 16-bit value.
    /// </summary>
    [FieldOffset(0)]
    public ushort U16;

    /// <summary>
    /// The signed 16-bit value.
    /// </summary>
    [FieldOffset(0)]
    public short S16;

    /// <summary>
    /// The unsigned 32-bit value.
    /// </summary>
    [FieldOffset(0)]
    public uint U32;

    /// <summary>
    /// The signed 32-bit value.
    /// </summary>
    [FieldOffset(0)]
    public int S32;

    /// <summary>
    /// The unsigned 64-bit value.
    /// </summary>
    [FieldOffset(0)]
    public ulong U64;

    /// <summary>
    /// The signed 64-bit value.
    /// </summary>
    [FieldOffset(0)]
    public long S64;

    /// <summary>
    /// The 32-bit floating-point value.
    /// </summary>
    [FieldOffset(0)]
    public float F32;

    /// <summary>
    /// The 64-bit floating-point value.
    /// </summary>
    [FieldOffset(0)]
    public double F64;

    /// <summary>
    /// The byte buffer.
    /// </summary>
    [FieldOffset(0)]
    public fixed byte Buffer[8];

    #endregion Public Fields

}