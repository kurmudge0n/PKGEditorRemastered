using System;
using System.IO;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Reads Exactly the Requested Number of Bytes From a Stream at Positions Relative to a Starting Offset
/// </summary>
/// <param name="stream">Source Stream</param>
/// <param name="offset">Zero-Based Starting Offset</param>
/// <param name="takeOwnership">Indicates Reader Ownership of the Stream</param>
public partial class StreamReader(Stream stream, long offset = 0, bool takeOwnership = false) : IMemoryReader
{

    #region Fields

    /// <summary>
    /// Indicates Whether the Reader Owns the Stream
    /// </summary>
    private readonly bool _ownsStream = takeOwnership;

    /// <summary>
    /// Starting Offset in the Stream
    /// </summary>
    private readonly long _startOffset = offset;

    /// <summary>
    /// Source Stream
    /// </summary>
    private readonly Stream _stream = stream;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Reads Exactly the Requested Number of Bytes at a Position Relative to the Starting Offset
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
