using PKGEditorRemastered.Helpers.Structures;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides Methods for Writing Numeric Values and Byte Arrays to a Stream with Configurable Byte Order
/// </summary>
/// <param name="flipEndian">Reverse Multi-Byte Order Write Flag</param>
/// <param name="stream">Stream</param>
public class WriterBase(bool flipEndian, Stream stream)
{

    #region Fields

    /// <summary>
    /// The Buffer Used for Writing Values to the Stream
    /// </summary>
    private StorageStruct _buffer;

    #endregion Fields

    #region Protected Properties

    /// <summary>
    /// Gets the Stream Used by This Writer
    /// </summary>
    protected Stream SourceStream { get; } = stream;

    #endregion Protected Properties

    #region Protected Methods

    /// <summary>
    /// Writes a Byte to the Underlying Stream
    /// </summary>
    /// <param name="b">Byte Value</param>
    protected void Write(byte b)
    {
        SourceStream.WriteByte(b);
    }

    /// <summary>
    /// Writes a Signed Byte
    /// </summary>
    /// <param name="sb">Signed Byte Value</param>
    protected void Write(sbyte sb)
    {
        Write((byte)sb);
    }

    /// <summary>
    /// Writes a 16-Bit Unsigned Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">16-bit Unsigned Integer Value</param>
    protected void Write(ushort u)
    {
        _buffer.U16 = u;

        WriteEndian(2);
    }

    /// <summary>
    /// Writes a 16-Bit Signed Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">16-bit Signed Integer Value </param>
    protected void Write(short u)
    {
        _buffer.S16 = u;

        WriteEndian(2);
    }

    /// <summary>
    /// Writes a 32-Bit Unsigned Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">32-bit Unsigned Integer Value</param>
    protected void Write(uint u)
    {
        _buffer.U32 = u;

        WriteEndian(4);
    }

    /// <summary>
    /// Writes a 32-Bit Signed Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">32-bit Signed Integer Value</param>
    protected void Write(int u)
    {
        _buffer.S32 = u;

        WriteEndian(4);
    }

    /// <summary>
    /// Writes a 64-Bit Unsigned Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">64-bit Unsigned Integer Value</param>
    protected void Write(ulong u)
    {
        _buffer.U64 = u;

        WriteEndian(8);
    }

    /// <summary>
    /// Writes a 64-Bit Signed Integer Using the Configured Byte Order
    /// </summary>
    /// <param name="u">64-bit Signed Integer Value</param>
    protected void Write(long u)
    {
        _buffer.S64 = u;

        WriteEndian(8);
    }

    /// <summary>
    /// Writes a Byte Array to the Underlying Stream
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
    /// Writes the Specified Number of Bytes From the Buffer to the Stream in the Configured Byte Order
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
