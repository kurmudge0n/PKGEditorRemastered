namespace PKGEditorRemastered.Helpers.IO;

/// <summary>
/// Provides chunk-based access to memory through an underlying memory reader.
/// </summary>
/// <param name="reader">Memory Reader</param>
/// <param name="chunkSize">Memory Chunk Size</param>
/// <param name="chunks">Chunk Indexes</param>
internal partial class ChunkedMemoryReader(IMemoryReader reader, int chunkSize, int[] chunks) : IMemoryReader
{

    #region Public Methods

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="pos">Pos</param>
    /// <param name="buf">Buf</param>
    /// <param name="offset">Offset</param>
    /// <param name="count">Count</param>
    public void Read(
        long pos,
        byte[] buf,
        int offset,
        int count
    )
    {
        long chunkIdx = pos / chunkSize;

        while (count > 0)
        {
            int offsetIntoChunk = (int)(pos % chunkSize);
            int toReadFromChunk = Math.Min(chunkSize - offsetIntoChunk, count);

            reader.Read((long)chunks[chunkIdx++] * chunkSize + offsetIntoChunk, buf, offset, toReadFromChunk);

            pos += toReadFromChunk;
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
