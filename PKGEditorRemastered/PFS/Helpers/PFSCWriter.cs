using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Writes PlayStation file system container headers and block offset tables to streams.
/// </summary>
/// <remarks>
/// PFSC Header Details (NUM_BLOCKS = CEIL(size / BLOCK_SIZE).
///     <para/>Block sizes:<list type="bullet">
///         <item><term>0x000</term> <description>PFSC Magic (4 bytes)</description></item>
///         <item><term>0x004</term> <description>Unknown (8 bytes)</description></item>
///         <item><term>0x00C</term> <description>Block Size (4 bytes)</description></item>
///         <item><term>0x010</term> <description>Block Size (8 bytes)</description></item>
///         <item><term>0x018</term> <description>Block offsets pointer (4 bytes)</description></item>
///         <item><term>0x020</term> <description>Data start (8 bytes)</description></item>
///         <item><term>0x028</term> <description>Data length (8 bytes)</description></item>
///         <item><term>0x400</term> <description>Blocks (8 bytes * NUM_BLOCKS)</description></item>
///         <item><term>0x10000</term> <description>Data (variable)</description></item>
///     </list>
/// </remarks>
internal class PFSCWriter
{

    #region Constants

    /// <summary>
    /// The block size used by the PFS writer.
    /// </summary>
    private const int BLOCK_SIZE = Constants.HEX_10000;

    #endregion Constants

    #region Fields

    /// <summary>
    /// The number of blocks.
    /// </summary>
    private readonly long _numBlocks;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The size of the header.
    /// </summary>
    public long HeaderSize { get; private set; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="size">Data Size</param>
    public PFSCWriter(long size)
    {
        // Calculate the number of blocks needed for the given size.
        _numBlocks = (size + BLOCK_SIZE - 1) / BLOCK_SIZE;

        // Calculate the size of the pointer table and any additional pointer blocks needed.
        long pointerTableSize = 8 + _numBlocks * 8;

        // Calculate the number of additional pointer blocks needed based on the pointer table size.
        long additionalPointerBlocks = (pointerTableSize - 0xFC00 + 0xFFFF) / Constants.HEX_10000;

        // Calculate the total header size, including the base header size and any additional pointer blocks.
        HeaderSize = Constants.HEX_10000 + (
            additionalPointerBlocks > 0
                ? BLOCK_SIZE * additionalPointerBlocks
                : 0
        );
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes the PlayStation File System Container header and block offset table to the provided stream.
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WritePFSCHeader(Stream stream)
    {
        long start = stream.Position;

        // Write the PlayStation File System Container (PFSC) magic number (4 bytes).
        stream.WriteInt32BE(Constants.MAGIC_PSFC_BE);

        // Write the unknown value (8 bytes) as two 32-bit integers.
        stream.WriteLE(0);

        // Write the block size (4 bytes) and block size (8 bytes).
        stream.WriteLE(6);

        // Write the block offsets pointer (4 bytes) and data start (8 bytes).
        stream.WriteLE(BLOCK_SIZE);

        // Write the data length (8 bytes).
        stream.WriteLE((long)BLOCK_SIZE);

        // Write the block offsets pointer (8 bytes) and data start (8 bytes).
        stream.WriteLE((long)Constants.HEX_400);

        // Write the data length (8 bytes).
        stream.WriteLE(HeaderSize);

        // Write the number of blocks (8 bytes).
        stream.WriteLE(_numBlocks * BLOCK_SIZE);

        // Move the stream position to the start of the block offset table.
        stream.Position = start + Constants.HEX_400;

        // Write the block offsets for each block in the container.
        for (long i = 0; i <= _numBlocks; i++)
        {
            stream.WriteLE(HeaderSize + (i * BLOCK_SIZE));
        }

        // Move the stream position to the end of the header.
        stream.Position = start + HeaderSize;
    }

    #endregion Public Methods

}
