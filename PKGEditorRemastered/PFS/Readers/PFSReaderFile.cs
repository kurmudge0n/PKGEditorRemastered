using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;

namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a file in a PFS image.
/// </summary>
public class PFSReaderFile(IMemoryReader r) : PFSReaderNode
{

    #region Fields

    /// <summary>
    /// Blocks
    /// </summary>
    public int[]? Blocks;

    /// <summary>
    /// Reader
    /// </summary>
    private readonly IMemoryReader _reader = r;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Get View
    /// </summary>
    /// <returns>I Memory Reader Result</returns>
    public IMemoryReader GetView()
    {
        if (Blocks is not null)
        {
            return new ChunkedMemoryReader(_reader, Constants.HEX_10000, Blocks);
        }

        return new MemoryAccessor(_reader, Offset);
    }

    /// <summary>
    /// Save
    /// </summary>
    /// <param name="path">Path</param>
    /// <param name="decompress">Decompress</param>
    public void Save(string path, bool decompress = false)
    {
        byte[] buf = new byte[Constants.HEX_10000];
        using FileStream file = File.OpenWrite(path);
        long sz = Size;

        file.SetLength(sz);

        long pos = 0;
        IMemoryReader reader = GetView();

        if (decompress && Size != CompressedSize)
        {
            sz = CompressedSize;

            reader = new PFSCReader(reader);
        }

        while (sz > 0)
        {
            int toRead = (int)Math.Min(sz, buf.Length);

            reader.Read(pos, buf, 0, toRead);
            file.Write(buf, 0, toRead);

            pos += toRead;

            sz -= toRead;
        }
    }

    #endregion Public Methods

}
