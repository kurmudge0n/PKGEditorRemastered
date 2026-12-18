namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Reads exactly the requested number of bytes from a stream at positions relative to a starting offset.
/// </summary>
/// <param name="stream">Source Stream</param>
/// <param name="offset">Starting Zero-Based Offset</param>
/// <param name="takeOwnership">Indicates Reader Ownership of the Stream</param>
public partial class StreamReader(Stream stream, long offset = 0, bool takeOwnership = false) : IMemoryReader
{

    #region Fields

    /// <summary>
    /// Indicates whether the reader owns the stream.
    /// </summary>
    private readonly bool _ownsStream = takeOwnership;

    /// <summary>
    /// Starting offset in the stream.
    /// </summary>
    private readonly long _startOffset = offset;

    /// <summary>
    /// Source stream.
    /// </summary>
    private readonly Stream _stream = stream;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Reads exactly the requested number of bytes at a position relative to the starting offset.
    /// </summary>
    /// <param name="pos">Relative Source Position</param>
    /// <param name="buf">Destination Buffer</param>
    /// <param name="offset">Destination Buffer Offset</param>
    /// <param name="count">Number Of Bytes To Read</param>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    )
    {
        _stream.Position = pos + _startOffset;

        _stream.ReadExactly(buf, offset, count);
    }

    #endregion Public Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        if (_ownsStream)
        {
            _stream.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    #endregion Disposable Support

}
