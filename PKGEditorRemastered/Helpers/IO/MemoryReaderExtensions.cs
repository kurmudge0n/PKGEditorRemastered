using System.Runtime.InteropServices;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides typed reads over an <see cref="IMemoryReader"/>.
/// </summary>
internal static class MemoryReaderExtensions
{

    #region Public Methods

    /// <summary>
    /// Reads a value of type <typeparamref name="T"/> from the specified position.
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="reader">Memory Reader</param>
    /// <param name="pos">Starting Position</param>
    /// <param name="value">Value Read</param>
    public static void Read<T>(
        this IMemoryReader reader,
        long pos,
        out T value
    ) where T : struct
    {
        int sizeOfT = Marshal.SizeOf<T>();
        byte[] buf = new byte[sizeOfT];

        reader.Read(pos, buf, 0, sizeOfT);

        value = ByteArrayToStructure<T>(buf, 0);
    }

    /// <summary>
    /// Reads a sequence of structures from the specified byte position.
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="reader">Memory Reader</param>
    /// <param name="pos">Starting Position</param>
    /// <param name="value">Destination Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Number Of Values To Read</param>
    public static void ReadArray<T>(
        this IMemoryReader reader,
        long pos,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        // Fast path for bytes
        if (value is byte[] b)
        {
            reader.Read(pos, b, offset, count);

            return;
        }

        // Slow path
        int sizeOfT = Marshal.SizeOf<T>();
        byte[] buf = new byte[sizeOfT * count];

        reader.Read(pos, buf, 0, sizeOfT * count);

        for (int i = 0; i < count; i++)
        {
            value[i] = ByteArrayToStructure<T>(buf, i * sizeOfT);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates a structure from a byte array starting at the specified offset.
    /// </summary>
    /// <remarks>
    /// Note: The array must contain enough data from <paramref name="offset"/> to represent <typeparamref name="T"/>.
    /// </remarks>
    /// <typeparam name="T">The structure type to create.</typeparam>
    /// <param name="bytes">Byte Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <returns>The structure represented by the data in <paramref name="bytes"/>.</returns>
    private static unsafe T ByteArrayToStructure<T>(byte[] bytes, int offset) where T : struct
    {
        fixed (byte* ptr = &bytes[offset])
        {
            return Marshal.PtrToStructure<T>((IntPtr)ptr);
        }
    }

    #endregion Private Methods

}
