using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using System.IO;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Writes PlayStation File System Container Headers and Block Offset Tables to Streams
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
    /// The Block Size Used by the PFS Writer
    /// </summary>
    private const int BLOCK_SIZE = Constants.HEX_10000;

    #endregion Constants

    #region Fields

    /// <summary>
    /// The Number of Blocks
    /// </summary>
    private readonly long _numBlocks;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Size of the Header
    /// </summary>
    public long HeaderSize { get; private set; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Constructor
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
    /// Writes the PlayStation File System Container Header and Block Offset Table to the Provided Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WritePFSCHeader(Stream stream)
    {
        long start = stream.Position;

        // Write the PlayStation File System Container (PFSC) magic number (4 bytes).
        stream.WriteSignedInt(Constants.MAGIC_PSFC_BE, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);

        // Write the unknown value (8 bytes) as two 32-bit integers.
        stream.WriteSignedInt(0, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        // Write the block size (4 bytes) and block size (8 bytes).
        stream.WriteSignedInt(6, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        // Write the block offsets pointer (4 bytes) and data start (8 bytes).
        stream.WriteSignedInt(BLOCK_SIZE, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        // Write the data length (8 bytes).
        stream.WriteSignedInt(BLOCK_SIZE, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);

        // Write the block offsets pointer (8 bytes) and data start (8 bytes).
        stream.WriteSignedInt(Constants.HEX_400, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);

        // Write the data length (8 bytes).
        stream.WriteSignedInt(HeaderSize, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);

        // Write the number of blocks (8 bytes).
        stream.WriteSignedInt(_numBlocks * BLOCK_SIZE, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);

        // Move the stream position to the start of the block offset table.
        stream.Position = start + Constants.HEX_400;

        // Write the block offsets for each block in the container.
        for (long i = 0; i <= _numBlocks; i++)
        {
            stream.WriteSignedInt(HeaderSize + (i * BLOCK_SIZE), BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        }

        // Move the stream position to the end of the header.
        stream.Position = start + HeaderSize;
    }

    #endregion Public Methods

}
