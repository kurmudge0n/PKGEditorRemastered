using PKGEditorRemastered.Helpers.IO;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Writes a PFSC header to to a stream. Doesn't actually do compression or anything interesting.
/// </summary>
internal class PFSCWriter
{

    #region Constants

    /// <summary>
    /// Block Size
    /// </summary>
    private const int BLOCK_SIZE = 0x10000;

    #endregion Constants

    /*
     * PFSC Header
     * NUM_BLOCKS = CEIL(size / BLOCK_SZ)
     * 0x000 : PFSC Magic (4 bytes)
     * 0x004 : Unknown (8 bytes)
     * 0x00C : Block Size (4 bytes)
     * 0x010 : Block Size (8 bytes)
     * 0x018 : Block offsets pointer (4 bytes)
     * 0x020 : Data start (8 bytes)
     * 0x028 : Data length (8 bytes)
     * 0x400 : Blocks (8 bytes * NUM_BLOCKS)
     * 0x10000 : Data (variable)
     */

    /// <summary>
    /// Num Blocks
    /// </summary>
    private readonly long _numBlocks;

    /// <summary>
    /// PFSC Writer
    /// </summary>
    /// <param name="size">Size</param>
    public PFSCWriter(
        long size
    )
    {
        _numBlocks = (size + BLOCK_SIZE - 1) / BLOCK_SIZE;

        long pointerTableSize = 8 + _numBlocks * 8;
        long additionalPointerBlocks = (pointerTableSize - 0xFC00 + 0xFFFF) / 0x10000;

        HeaderSize = 0x10000 + (
            additionalPointerBlocks > 0
                ? BLOCK_SIZE * additionalPointerBlocks
                : 0
        );
    }

    /// <summary>
    /// Header Size
    /// </summary>
    public readonly long HeaderSize;

    /// <summary>
    /// Write PFSC Header
    /// </summary>
    /// <param name="s">S</param>
    public void WritePFSCHeader(
        Stream s
    )
    {
        long start = s.Position;

        s.WriteInt32BE(0x50465343); // 'PFSC'
        s.WriteLE(0);
        s.WriteLE(6);
        s.WriteLE(BLOCK_SIZE);
        s.WriteLE((long)BLOCK_SIZE);
        s.WriteLE(0x400L);
        s.WriteLE(HeaderSize);
        s.WriteLE(_numBlocks * BLOCK_SIZE);

        s.Position = start + 0x400L;

        for (long i = 0; i <= _numBlocks; i++)
        {
            s.WriteLE(HeaderSize + (i * BLOCK_SIZE));
        }

        s.Position = start + HeaderSize;
    }
}
