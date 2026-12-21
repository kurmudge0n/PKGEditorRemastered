using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides a Stream View with Length and Position Measured Relative to an Offset in a Source Stream
/// </summary>
/// <remarks>If the source stream is shorter than the specified offset, it is extended to that offset.</remarks>
public partial class OffsetStream : Stream
{

    #region Fields

    /// <summary>
    /// Source Stream
    /// </summary>
    private readonly Stream _stream;

    /// <summary>
    /// Offset in the Source Stream
    /// </summary>
    private readonly long _offset;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Indicates the Source Stream Supports Reading
    /// </summary>
    public override bool CanRead
    {
        get => _stream.CanRead;
    }

    /// <summary>
    /// Indicates the Source Stream Supports Seeking
    /// </summary>
    public override bool CanSeek
    {
        get => _stream.CanSeek;
    }

    /// <summary>
    /// Indicates the Source Stream Supports Writing
    /// </summary>
    public override bool CanWrite
    {
        get => _stream.CanWrite;
    }

    /// <summary>
    /// The Length Relative to the Starting Offset in Bytes
    /// </summary>
    public override long Length
    {
        get => _stream.Length - _offset;
    }

    /// <summary>
    /// The Position Relative to the Starting Offset in Bytes
    /// </summary>
    public override long Position
    {
        get => _stream.Position - _offset;
        set => _stream.Position = value + _offset;
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="stream">Source Stream</param>
    /// <param name="offset">Stream Offset</param>
    public OffsetStream(Stream stream, long offset)
    {
        _stream = stream;

        if (_stream.Length < offset)
        {
            _stream.SetLength(offset);
        }

        _offset = offset;
    }

    #endregion Constructors

    #region Override Methods

    /// <summary>
    /// Clears All Buffers for the Underlying Stream and Causes Any Buffered Data to Be Written to the Backing Store
    /// </summary>
    public override void Flush()
    {
        _stream.Flush();
    }

    /// <summary>
    /// Reads a Sequence of Bytes From the Underlying Stream
    /// </summary>
    /// <param name="buffer">Buffer Byte Array</param>
    /// <param name="offset">Starting Offset in the Buffer</param>
    /// <param name="count">Byte Count</param>
    /// <returns>The total number of bytes read into the buffer.</returns>
    public override int Read(
        byte[] buffer,
        int offset,
        int count
    )
    {
        return _stream.Read(buffer, offset, count);
    }

    /// <summary>
    /// Sets the Current Position Within the Stream
    /// </summary>
    /// <remarks>
    /// When the origin is <see cref="SeekOrigin.Begin" />, the offset is adjusted by the stream offset.
    /// </remarks>
    /// <param name="offset">Starting Offset</param>
    /// <param name="origin">Seek Reference Point</param>
    /// <returns>The new position within the stream.</returns>
    public override long Seek(long offset, SeekOrigin origin)
    {
        switch (origin)
        {
            case SeekOrigin.Begin:
                _ = _stream.Seek(offset + _offset, origin);
                break;
            case SeekOrigin.Current:
                _ = _stream.Seek(offset, origin);
                break;
            case SeekOrigin.End:
                _ = _stream.Seek(offset, origin);
                break;
            default:
                break;
        }

        return Position;
    }

    /// <summary>
    /// Sets the Length of the Current Stream
    /// </summary>
    /// <param name="value">Length Value</param>
    public override void SetLength(long value)
    {
        _stream.SetLength(value + _offset);
    }

    /// <summary>
    /// Writes a Sequence of Bytes to the Underlying Stream
    /// </summary>
    /// <param name="buffer">Write Buffer</param>
    /// <param name="offset">Starting Offset in the Buffer</param>
    /// <param name="count">Byte Count</param>
    public override void Write(
        byte[] buffer,
        int offset,
        int count
    )
    {
        _stream.Write(buffer, offset, count);
    }

    #endregion Stream Overrides

}
