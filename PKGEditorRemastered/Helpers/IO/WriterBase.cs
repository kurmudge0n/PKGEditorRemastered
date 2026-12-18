using PKGEditorRemastered.Helpers.Structures;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides methods for writing numeric values and byte arrays to a stream with configurable byte order.
/// </summary>
/// <param name="flipEndian">Reverse Multi-Byte Order Write Flag</param>
/// <param name="stream">Stream</param>
public class WriterBase(bool flipEndian, Stream stream)
{

    #region Fields

    /// <summary>
    /// The buffer used for writing values to the stream.
    /// </summary>
    private StorageStruct _buffer;

    #endregion Fields

    #region Protected Properties

    /// <summary>
    /// Gets the stream used by this writer.
    /// </summary>
    protected Stream SourceStream { get; } = stream;

    #endregion Protected Properties

    #region Protected Methods

    /// <summary>
    /// Writes a byte to the underlying stream.
    /// </summary>
    /// <param name="b">Byte Value</param>
    protected void Write(byte b)
    {
        SourceStream.WriteByte(b);
    }

    /// <summary>
    /// Writes a signed byte.
    /// </summary>
    /// <param name="sb">Signed Byte Value</param>
    protected void Write(sbyte sb)
    {
        Write((byte)sb);
    }

    /// <summary>
    /// Writes a 16-bit unsigned integer using the configured byte order.
    /// </summary>
    /// <param name="u">16-bit Unsigned Integer Value</param>
    protected void Write(ushort u)
    {
        _buffer.U16 = u;

        WriteEndian(2);
    }

    /// <summary>
    /// Writes a 16-bit signed integer using the configured byte order.
    /// </summary>
    /// <param name="u">16-bit Signed Integer Value </param>
    protected void Write(short u)
    {
        _buffer.S16 = u;

        WriteEndian(2);
    }

    /// <summary>
    /// Writes a 32-bit unsigned integer using the configured byte order.
    /// </summary>
    /// <param name="u">32-bit Unsigned Integer Value</param>
    protected void Write(uint u)
    {
        _buffer.U32 = u;

        WriteEndian(4);
    }

    /// <summary>
    /// Writes a 32-bit signed integer using the configured byte order.
    /// </summary>
    /// <param name="u">32-bit Signed Integer Value</param>
    protected void Write(int u)
    {
        _buffer.S32 = u;

        WriteEndian(4);
    }

    /// <summary>
    /// Writes a 64-bit unsigned integer using the configured byte order.
    /// </summary>
    /// <param name="u">64-bit Unsigned Integer Value</param>
    protected void Write(ulong u)
    {
        _buffer.U64 = u;

        WriteEndian(8);
    }

    /// <summary>
    /// Writes a 64-bit signed integer using the configured byte order.
    /// </summary>
    /// <param name="u">64-bit Signed Integer Value</param>
    protected void Write(long u)
    {
        _buffer.S64 = u;

        WriteEndian(8);
    }

    /// <summary>
    /// Writes a byte array to the underlying stream.
    /// </summary>
    /// <param name="b">Byte Array Value</param>
    protected void Write(byte[] b)
    {
        if (b is null)
        {
            return;
        }

        SourceStream.Write(b, 0, b.Length);
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Writes the specified number of bytes from the buffer to the stream in the configured byte order.
    /// </summary>
    /// <param name="count">Bytes to Write</param>
    private void WriteEndian(int count)
    {
        // Unsafe code block is used here to allow for pointer manipulation and direct memory access, which
        // can improve performance when writing bytes to the stream.
        unsafe
        {
            if (flipEndian)
            {
                for (int i = count - 1; i >= 0; i--)
                {
                    SourceStream.WriteByte(_buffer.Buffer[i]);
                }
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    SourceStream.WriteByte(_buffer.Buffer[i]);
                }
            }
        }
    }

    #endregion Private Methods

}
