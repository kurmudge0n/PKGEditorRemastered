using System;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Reads Memory Through an Internal Buffer to Reduce Calls to an Underlying Memory Reader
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
    /// Source Offset of the Cached Buffer, or -1 When Invalid
    /// </summary>
    private long _bufferStart = -1;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Reads Data At the Requested Position From the Underlying Memory Reader Into the Provided Buffer,
    /// Using an Internal Buffer to Optimize Read Operations
    /// </summary>
    /// <param name="position">Requested Position</param>
    /// <param name="buffer">Buffer</param>
    /// <param name="offset">Start Offset in the Buffer</param>
    /// <param name="count">Byte Count</param>
    public void Read(
        long position,
        byte[] buffer,
        int offset,
        int count
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegative(position);

        ArgumentNullException.ThrowIfNull(buffer);

        _ = buffer.AsSpan(offset, count);

        while (count > 0)
        {
            // If the requested position is outside the current buffer, read a new chunk from the underlying reader
            // into the internal buffer and update the buffer start position.
            if (_bufferStart < 0 || position < _bufferStart || position - _bufferStart >= _buffer.Length)
            {
                _bufferStart = -1;

                _reader.Read(position, _buffer, 0, _buffer.Length);

                _bufferStart = position;
            }

            // Calculate the offset into the internal buffer and the number of bytes to read from it.
            int offsetIntoBuffer = (int)(position - _bufferStart);
            int toReadFromChunk = Math.Min(_buffer.Length - offsetIntoBuffer, count);

            // Copy the data from the internal buffer to the provided buffer.
            Buffer.BlockCopy(_buffer, offsetIntoBuffer, buffer, offset, toReadFromChunk);

            // Update the position, offset, and count for the next iteration.
            position = checked(position + toReadFromChunk);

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
