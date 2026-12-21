using System;

namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides Chunk-Based Access to Memory Through an Underlying Memory Reader
/// </summary>
/// <param name="reader">Memory Reader</param>
/// <param name="chunkSize">Memory Chunk Size</param>
/// <param name="chunks">Chunk Indexes</param>
internal partial class ChunkedMemoryReader(IMemoryReader reader, int chunkSize, int[] chunks) : IMemoryReader
{

    #region Public Methods

    /// <summary>
    /// Reads a specified number of bytes from the underlying memory reader into a buffer, starting at a
    /// specified position.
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
        long chunkIdx = position / chunkSize;

        while (count > 0)
        {
            // Calculate the offset into the current chunk and the number of bytes to read from it.
            int offsetIntoChunk = (int)(position % chunkSize);
            int toReadFromChunk = Math.Min(chunkSize - offsetIntoChunk, count);

            // Read the data from the underlying memory reader into the buffer.
            reader.Read((long)chunks[chunkIdx++] * chunkSize + offsetIntoChunk, buffer, offset, toReadFromChunk);

            position += toReadFromChunk;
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
