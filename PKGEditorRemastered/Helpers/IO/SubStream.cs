using System;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a Read-Only View Over a Bounded Range of a Stream
/// </summary>
/// <remarks>The stream supports reading and seeking but does not support writing.</remarks>
/// <param name="stream">Source Stream</param>
/// <param name="offset">Zero-Based Byte Offset</param>
/// <param name="length">Window Length In Bytes</param>
public partial class SubStream(Stream stream, long offset, long length) : Stream
{

    #region Fields

    /// <summary>
    /// Source Stream
    /// </summary>
    private readonly Stream _parent = stream;

    /// <summary>
    /// Window Start in the Source Stream
    /// </summary>
    private readonly long _offset = offset;

    /// <summary>
    /// Current Position Within the Window
    /// </summary>
    private long _position;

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
    /// Window Length in Bytes
    /// </summary>
    public override long Length { get; } = length;

    /// <summary>
    /// Current Position Within the Window
    /// </summary>
    public override long Position
    {
        get => _position;
        set => _ = Seek(value, SeekOrigin.Begin);
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Reads the Requested Number of Bytes, Limited to the End of the Window
    /// </summary>
    /// <param name="buffer">Read Byte Buffer Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Maximum Number Of Bytes To Read</param>
    /// <returns>The number of bytes read.</returns>
    public override int Read(
        byte[] buffer,
        int offset,
        int count
    )
    {
        int retVal;

        // Seek to the current position within the window in the parent stream.
        _ = _parent.Seek(_offset + Position, SeekOrigin.Begin);

        // Clamp the read count to the end of the window.
        if (count + Position > Length)
        {
            count = (int)(Length - Position);
        }

        // Read from the parent stream and update the position within the window.
        retVal = _parent.Read(buffer, offset, count);

        // Update the position within the window.
        _position += retVal;

        return retVal;
    }

    /// <summary>
    /// Sets the Position Within the Window, Clamped to Its Bounds
    /// </summary>
    /// <param name="offset">Byte Offset</param>
    /// <param name="origin">Seek Origin</param>
    /// <returns>The new position within the window.</returns>
    public override long Seek(long offset, SeekOrigin origin)
    {
        switch (origin)
        {
            case SeekOrigin.Begin:
                break;

            case SeekOrigin.Current:
                offset += _position;
                break;

            case SeekOrigin.End:
                offset += Length;
                break;
        }

        // Clamp the position to the bounds of the window.
        if (offset > Length)
        {
            offset = Length;
        }
        else if (offset < 0)
        {
            offset = 0;
        }

        _position = offset;

        return _position;
    }

    #endregion Public Methods

    #region Not Supported

    /// <summary>
    /// Flushes the Stream
    /// </summary>
    /// <exception cref="NotSupportedException">Flushing is not supported.</exception>
    public override void Flush()
    {
        throw new NotSupportedException();
    }

    /// <summary>
    /// Sets the Length of the Current Stream
    /// </summary>
    /// <param name="value">Stream Length In Bytes</param>
    /// <exception cref="NotSupportedException">Changing the length is not supported.</exception>
    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    /// <summary>
    /// Writes a Sequence of Bytes to the Current Stream
    /// </summary>
    /// <param name="buffer">Write Byte Buffer Array</param>
    /// <param name="offset">Zero-Based Byte Offset</param>
    /// <param name="count">Number Of Bytes To Write</param>
    /// <exception cref="NotSupportedException">Writing is not supported.</exception>
    public override void Write(
        byte[] buffer,
        int offset,
        int count
    )
    {
        throw new NotSupportedException();
    }

    #endregion Not Supported

}
