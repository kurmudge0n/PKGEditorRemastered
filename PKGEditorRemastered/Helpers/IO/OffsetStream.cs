namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a stream view with length and position measured relative to an offset in a source stream.
/// </summary>
/// <remarks>If the source stream is shorter than the specified offset, it is extended to that offset.</remarks>
public partial class OffsetStream : Stream
{

    #region Constructors

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="s">Source Stream</param>
    /// <param name="offset">Stream Offset</param>
    public OffsetStream(Stream s, long offset)
    {
        _src = s;

        if (_src.Length < offset)
        {
            _src.SetLength(offset);
        }

        _offset = offset;
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Source stream.
    /// </summary>
    private readonly Stream _src;

    /// <summary>
    /// Offset in the source stream.
    /// </summary>
    private readonly long _offset;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Indicates the source stream supports reading.
    /// </summary>
    public override bool CanRead
    {
        get => _src.CanRead;
    }

    /// <summary>
    /// Indicates the source stream supports seeking.
    /// </summary>
    public override bool CanSeek
    {
        get => _src.CanSeek;
    }

    /// <summary>
    /// Indicates the source stream supports writing.
    /// </summary>
    public override bool CanWrite
    {
        get => _src.CanWrite;
    }

    /// <summary>
    /// The length relative to the starting offset in bytes.
    /// </summary>
    public override long Length
    {
        get => _src.Length - _offset;
    }

    /// <summary>
    /// The position relative to the starting offset in bytes.
    /// </summary>
    public override long Position
    {
        get => _src.Position - _offset;
        set => _src.Position = value + _offset;
    }

    #endregion Properties

    #region Override Methods

    /// <summary>
    /// Clears all buffers for the underlying stream and causes any buffered data to be written to the backing store.
    /// </summary>
    public override void Flush()
    {
        _src.Flush();
    }

    /// <summary>
    /// Reads a sequence of bytes from the underlying stream.
    /// </summary>
    /// <param name="buffer">Buffer Byte Array</param>
    /// <param name="offset">Zero-Based Starting Offset</param>
    /// <param name="count">Number of Bytes to Read</param>
    /// <returns>The total number of bytes read into the buffer.</returns>
    public override int Read(
        byte[] buffer,
        int offset,
        int count
    )
    {
        return _src.Read(buffer, offset, count);
    }

    /// <summary>
    /// Sets the current position within the stream.
    /// </summary>
    /// <remarks>
    /// When the origin is <see cref="SeekOrigin.Begin" />, the offset is adjusted by the stream offset.
    /// </remarks>
    /// <param name="where">Starting Offset</param>
    /// <param name="origin">Seek Reference Point</param>
    /// <returns>The new position within the stream.</returns>
    public override long Seek(long where, SeekOrigin origin)
    {
        switch (origin)
        {
            case SeekOrigin.Begin:
                _ = _src.Seek(where + _offset, origin);
                break;
            case SeekOrigin.Current:
                _ = _src.Seek(where, origin);
                break;
            case SeekOrigin.End:
                _ = _src.Seek(where, origin);
                break;
            default:
                break;
        }

        return Position;
    }

    /// <summary>
    /// Sets the length of the current stream.
    /// </summary>
    /// <param name="value">Length Value</param>
    public override void SetLength(long value)
    {
        _src.SetLength(value + _offset);
    }

    /// <summary>
    /// Writes a sequence of bytes to the underlying stream.
    /// </summary>
    /// <param name="buffer">Write Buffer</param>
    /// <param name="offset">Starting Offset</param>
    /// <param name="count">Number of Bytes to Write</param>
    public override void Write(
        byte[] buffer,
        int offset,
        int count
    )
    {
        _src.Write(buffer, offset, count);
    }

    #endregion Stream Overrides

}
