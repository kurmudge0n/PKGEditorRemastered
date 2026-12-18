using PKGEditorRemastered.Helpers.Structures;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides methods for reading primitive values and byte arrays from a stream.
/// </summary>
/// <param name="flipEndian">Reverse Multi-Byte Order Read Flag</param>
/// <param name="stream">Stream</param>
public class ReaderBase(bool flipEndian, Stream stream)
{

    #region Fields

    /// <summary>
    /// Stores the internal data buffer.
    /// </summary>
    private StorageStruct _buffer;

    #endregion Fields

    #region Protected Properties

    /// <summary>
    /// Gets the stream used by this reader.
    /// </summary>
    protected Stream SourceStream { get; } = stream;

    /// <summary>
    /// Gets the next byte.
    /// </summary>
    protected byte Byte
    {
        get => ReadEndian(1).U8;
    }

    /// <summary>
    /// Gets the next signed byte.
    /// </summary>
    /// <returns>Sbyte</returns>
    protected sbyte SByte
    {
        get => ReadEndian(1).S8;
    }

    /// <summary>
    /// Gets the next unsigned short.
    /// </summary>
    /// <returns>Ushort</returns>
    protected ushort UShort
    {
        get => ReadEndian(2).U16;
    }

    /// <summary>
    /// Gets the next short.
    /// </summary>
    /// <returns>Short</returns>
    protected short Short
    {
        get => ReadEndian(2).S16;
    }

    /// <summary>
    /// Gets the next unsigned int.
    /// </summary>
    /// <returns>Uint</returns>
    protected uint UInt
    {
        get => ReadEndian(4).U32;
    }

    /// <summary>
    /// Gets the next int.
    /// </summary>
    /// <returns>Integer Result</returns>
    protected int Int
    {
        get => ReadEndian(4).S32;
    }

    /// <summary>
    /// Gets the next unsigned long.
    /// </summary>
    /// <returns>Ulong</returns>
    protected ulong ULong
    {
        get => ReadEndian(8).U64;
    }

    /// <summary>
    /// Gets the next long.
    /// </summary>
    /// <returns>Long Integer Result</returns>
    protected long Long
    {
        get => ReadEndian(8).S64;
    }

    #endregion Protected Properties

    #region Protected Methods

    /// <summary>
    /// Reads the specified number of bytes from the source stream.
    /// </summary>
    /// <param name="count">Bytes to Read</param>
    /// <returns>A byte array containing the bytes read from the source stream.</returns>
    protected byte[] ReadBytes(int count)
    {
        byte[] ret = new byte[count];

        SourceStream.ReadExactly(ret);

        return ret;
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Reads bytes from the stream into the storage buffer in the configured byte order.
    /// </summary>
    /// <remarks>The byte order is reversed when endianness requires flipping.</remarks>
    /// <param name="count">Bytes to Read</param>
    /// <returns>A reference to the storage buffer containing the read bytes.</returns>
    private ref StorageStruct ReadEndian(int count)
    {
        // Unsafe context is used to allow pointer manipulation for efficient byte reading.
        unsafe
        {
            if (flipEndian)
            {
                for (int i = count - 1; i >= 0; i--)
                {
                    _buffer.Buffer[i] = (byte)SourceStream.ReadByte();
                }
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    _buffer.Buffer[i] = (byte)SourceStream.ReadByte();
                }
            }
        }

        return ref _buffer;
    }

    #endregion Private Methods

}
