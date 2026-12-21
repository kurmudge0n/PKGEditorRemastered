using PKGEditorRemastered.Helpers.Structures;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides Methods for Reading Primitive Values and Byte Arrays From a Stream
/// </summary>
/// <param name="flipEndian">Reverse Multi-Byte Order Read Flag</param>
/// <param name="stream">Stream</param>
public class ReaderBase(bool flipEndian, Stream stream)
{

    #region Fields

    /// <summary>
    /// Stores the Internal Data Buffer
    /// </summary>
    private StorageStruct _buffer;

    #endregion Fields

    #region Protected Properties

    /// <summary>
    /// The Stream Used by This Reader
    /// </summary>
    protected Stream SourceStream { get; } = stream;

    /// <summary>
    /// The Next Byte
    /// </summary>
    protected byte NextByte
    {
        get => ReadEndian(1).U8;
    }

    /// <summary>
    /// The Next Signed Byte
    /// </summary>
    protected sbyte NextSignedByte
    {
        get => ReadEndian(1).S8;
    }

    /// <summary>
    /// The Next Unsigned Short
    /// </summary>
    protected ushort NextUnsignedShort
    {
        get => ReadEndian(2).U16;
    }

    /// <summary>
    /// The Next Short
    /// </summary>
    protected short NextShort
    {
        get => ReadEndian(2).S16;
    }

    /// <summary>
    /// The Next Unsigned Int
    /// </summary>
    protected uint NextUnsignedInt
    {
        get => ReadEndian(4).U32;
    }

    /// <summary>
    /// The Next Int
    /// </summary>
    protected int NextInt
    {
        get => ReadEndian(4).S32;
    }

    /// <summary>
    /// The Next Unsigned Long
    /// </summary>
    protected ulong NextUnsignedLong
    {
        get => ReadEndian(8).U64;
    }

    /// <summary>
    /// The Next Long
    /// </summary>
    protected long NextLong
    {
        get => ReadEndian(8).S64;
    }

    #endregion Protected Properties

    #region Protected Methods

    /// <summary>
    /// Reads the Specified Number of Bytes From the Source Stream
    /// </summary>
    /// <param name="count">Byte Count</param>
    /// <returns>A byte array containing the bytes read from the source stream.</returns>
    protected byte[] ReadBytes(int count)
    {
        byte[] retVal = new byte[count];

        SourceStream.ReadExactly(retVal);

        return retVal;
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Reads Bytes From the Stream Into the Storage Buffer in the Configured Byte Order
    /// </summary>
    /// <remarks>
    /// Note: The byte order is reversed when endianness requires flipping.
    /// </remarks>
    /// <param name="count">Byte Count</param>
    /// <returns>A reference to the storage buffer containing the read bytes.</returns>
    private ref StorageStruct ReadEndian(int count)
    {
        // Unsafe context is used to allow pointer manipulation for efficient byte reading.
        unsafe
        {
            // If the flipEndian flag is set, read bytes in reverse order; otherwise, read them in normal order.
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
