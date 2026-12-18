namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Reads memory through an internal buffer to reduce calls to an underlying memory reader.
/// </summary>
/// <param name="reader">Memory Reader</param>
/// <param name="bufferSize">Buffer Size</param>
internal partial class BufferedMemoryReader(IMemoryReader reader, int bufferSize) : IMemoryReader
{

    #region Fields

    /// <summary>
    /// Underlying Memory Reader
    /// </summary>
    private readonly IMemoryReader _reader = reader ?? throw new ArgumentNullException(nameof(reader));

    /// <summary>
    /// Cached Memory Buffer
    /// </summary>
    private readonly byte[] _buffer = new byte[
        bufferSize > 0
            ? bufferSize
            : throw new ArgumentOutOfRangeException(nameof(bufferSize))
    ];

    /// <summary>
    /// Source Offset Of The Cached Buffer, Or -1 When Invalid
    /// </summary>
    private long _bufferStart = -1;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Reads data from the underlying memory reader into the provided buffer, using an internal buffer to
    /// optimize read operations.
    /// </summary>
    /// <param name="pos">Position</param>
    /// <param name="buf">Buffer</param>
    /// <param name="offset">Offset</param>
    /// <param name="count">Count</param>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(pos);

        ArgumentNullException.ThrowIfNull(buf);

        _ = buf.AsSpan(offset, count);

        while (count > 0)
        {
            if (_bufferStart < 0 || pos < _bufferStart || pos - _bufferStart >= _buffer.Length)
            {
                _bufferStart = -1;

                _reader.Read(pos, _buffer, 0, _buffer.Length);

                _bufferStart = pos;
            }

            int offsetIntoBuffer = (int)(pos - _bufferStart);
            int toReadFromChunk = Math.Min(_buffer.Length - offsetIntoBuffer, count);

            Buffer.BlockCopy(_buffer, offsetIntoBuffer, buf, offset, toReadFromChunk);

            pos = checked(pos + toReadFromChunk);

            offset += toReadFromChunk;

            count -= toReadFromChunk;
        }
    }

    #endregion Public Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
    }

    #endregion Disposable Support

}
