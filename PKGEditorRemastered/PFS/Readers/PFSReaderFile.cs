using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;
using System;
using System.IO;
using System.Threading;

namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a File in a PFS Image
/// </summary>
/// <param name="r">Memory Reader</param>
public class PFSReaderFile(IMemoryReader r) : PFSReaderNode
{

    #region Fields

    /// <summary>
    /// Memory Reader
    /// </summary>
    private readonly IMemoryReader _reader = r;

    #endregion Fields

    #region Properties

    /// <summary>
    /// File Blocks
    /// </summary>
    public int[]? Blocks { get; set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Retrieves a Memory Reader for the File's Data
    /// </summary>
    /// <remarks>
    /// The memory reader could either be a chunked reader if blocks are defined or a direct accessor if not.
    /// </remarks>
    /// <returns>A memory reader for the file's data.</returns>
    public IMemoryReader GetView()
    {
        if (Blocks is not null)
        {
            return new ChunkedMemoryReader(_reader, Constants.HEX_10000, Blocks);
        }

        return new MemoryAccessor(_reader, Offset);
    }

    /// <summary>
    /// Saves the File to the Specified Path
    /// </summary>
    /// <param name="path">File Path</param>
    /// <param name="decompress">Decompression Flag</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public void Save(
        string path,
        bool decompress = false,
        CancellationToken cancellationToken = default
    )
    {
        byte[] buffer = new byte[Constants.HEX_10000];
        using FileStream file = File.OpenWrite(path);
        long size = Size;

        file.SetLength(size);

        long position = 0;
        IMemoryReader reader = GetView();

        if (decompress && Size != CompressedSize)
        {
            size = CompressedSize;
            reader = new PFSCReader(reader);
        }

        // Read the file in chunks and write to the output file
        while (size > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int toRead = (int)Math.Min(size, buffer.Length);

            reader.Read(position, buffer, 0, toRead);
            file.Write(buffer, 0, toRead);

            position += toRead;

            size -= toRead;
        }
    }

    internal void Save(string v, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    #endregion Public Methods

}
