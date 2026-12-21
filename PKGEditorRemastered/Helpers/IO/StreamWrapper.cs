using System;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a Read-Only Stream View Over Memory Accessed Through An <see cref="IMemoryReader"/>
/// </summary>
/// <param name="reader">Memory Reader</param>
/// <param name="size">Stream Length In Bytes</param>
public partial class StreamWrapper(IMemoryReader reader, long size) : Stream
{

    #region Fields

    /// <summary>
    /// Memory Reader
    /// </summary>
    private readonly IMemoryReader _reader = reader;

    /// <summary>
    /// Current Position Within the Stream
    /// </summary>
    private long _position = 0;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Stream Read Indicator
    /// </summary>
    public override bool CanRead
    {
        get
        {
            return true;
        }
    }

    /// <summary>
    /// Stream Seek Indicator
    /// </summary>
    public override bool CanSeek
    {
        get
        {
            return true;
        }
    }

    /// <summary>
    /// Stream Write Indicator
    /// </summary>
    public override bool CanWrite
    {
        get
        {
            return false;
        }
    }

    /// <summary>
    /// Stream Length in Bytes
    /// </summary>
    public override long Length { get; } = size;

    /// <summary>
    /// Current Position Within the Stream
    /// </summary>
    public override long Position
    {
        get => _position;
        set => _position = value;
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Reads the Requested Number of Bytes From the Stream
    /// </summary>
    /// <param name="buffer">Read Byte Buffer Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Number of Bytes to Read</param>
    /// <returns>The number of bytes read.</returns>
    public override int Read(
        byte[] buffer,
        int offset,
        int count
    )
    {
        _reader.Read(_position, buffer, offset, count);

        _position += count;

        return count;
    }

    /// <summary>
    /// Sets the Position Within the Stream
    /// </summary>
    /// <param name="offset">Byte Offset</param>
    /// <param name="origin">Seek Origin</param>
    /// <returns>The new position within the stream.</returns>
    public override long Seek(long offset, SeekOrigin origin)
    {
        switch (origin)
        {
            case SeekOrigin.Begin:
                _position = offset;
                break;

            case SeekOrigin.Current:
                _position += offset;
                break;

            case SeekOrigin.End:
                _position = Length + offset;
                break;
        }

        return _position;
    }

    #endregion Public Methods

    #region Not Supported

    /// <summary>
    /// Clears All Buffers for the Stream and Causes Any Buffered Data to Be Written to the Underlying Device
    /// </summary>
    /// <exception cref="NotImplementedException">The method is not implemented.</exception>
    public override void Flush()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Sets the Length of the Current Stream
    /// </summary>
    /// <param name="value">Stream Length In Bytes</param>
    /// <exception cref="NotImplementedException">The method is not implemented.</exception>
    public override void SetLength(long value)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Writes a Sequence of Bytes to the Current Stream
    /// </summary>
    /// <param name="buffer">Write Byte Buffer Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Number of Bytes to Write</param>
    /// <exception cref="NotImplementedException">The method is not implemented.</exception>
    public override void Write(
        byte[] buffer,
        int offset,
        int count
    )
    {
        throw new NotImplementedException();
    }

    #endregion Not Supported

}
