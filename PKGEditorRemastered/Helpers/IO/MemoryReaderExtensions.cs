using System;
using System.Runtime.InteropServices;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides Typed Reads Over An <see cref="IMemoryReader"/>
/// </summary>
internal static class MemoryReaderExtensions
{

    #region Public Methods

    /// <summary>
    /// Reads a Value of Type <typeparamref name="T"/> From the Specified Position
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="reader">Memory Reader</param>
    /// <param name="position">Starting Position</param>
    /// <param name="value">Value Read</param>
    public static void Read<T>(
        this IMemoryReader reader,
        long position,
        out T value
    ) where T : struct
    {
        int sizeOfT = Marshal.SizeOf<T>();
        byte[] buffer = new byte[sizeOfT];

        reader.Read(position, buffer, 0, sizeOfT);

        value = ByteArrayToStructure<T>(buffer, 0);
    }

    /// <summary>
    /// Reads a Sequence of Structures From the Specified Byte Position
    /// </summary>
    /// <typeparam name="T">Type</typeparam>
    /// <param name="reader">Memory Reader</param>
    /// <param name="position">Starting Position</param>
    /// <param name="value">Destination Array</param>
    /// <param name="offset">Start Offset in the Values Array</param>
    /// <param name="count">Byte Count</param>
    public static void ReadArray<T>(
        this IMemoryReader reader,
        long position,
        T[] value,
        int offset,
        int count
    ) where T : struct
    {
        // If the destination array is a byte array, we can read directly into it
        if (value is byte[] b)
        {
            reader.Read(position, b, offset, count);

            return;
        }

        // Read the entire block of data into a temporary buffer
        int sizeOfT = Marshal.SizeOf<T>();
        byte[] buffer = new byte[sizeOfT * count];

        reader.Read(position, buffer, 0, sizeOfT * count);

        for (int i = 0; i < count; i++)
        {
            value[i] = ByteArrayToStructure<T>(buffer, i * sizeOfT);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates a Structure From a Byte Array Starting at the Specified Offset
    /// </summary>
    /// <remarks>
    /// Note: The array must contain enough data from <paramref name="offset"/> to represent <typeparamref name="T"/>.
    /// </remarks>
    /// <typeparam name="T">The structure type to create.</typeparam>
    /// <param name="bytes">Byte Array</param>
    /// <param name="offset">Start Offset in the Byte Array</param>
    /// <returns>The structure represented by the data in <paramref name="bytes"/>.</returns>
    private static unsafe T ByteArrayToStructure<T>(byte[] bytes, int offset) where T : struct
    {
        // Pin the byte array at the specified offset in memory to prevent it from being moved by the garbage collector
        fixed (byte* ptr = &bytes[offset])
        {
            return Marshal.PtrToStructure<T>((IntPtr)ptr);
        }
    }

    #endregion Private Methods

}
