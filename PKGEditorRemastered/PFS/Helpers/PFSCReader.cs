using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Structures;
using System;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Reads Uncompressed and Compressed Sectors From a PlayStation File System Container File
/// </summary>
/// <remarks>
/// Provides access to PlayStation file system container data through stream or byte-array reads and manages
/// the underlying memory accessor.
/// </remarks>
public partial class PFSCReader : IMemoryReader
{

    #region Fields

    /// <summary>
    /// Provides Access to Memory for PFS Operations
    /// </summary>
    private readonly IMemoryAccessor _accessor;

    /// <summary>
    /// Hdr
    /// </summary>
    private PFSCHeaderStruct _header;

    /// <summary>
    /// Sector Map
    /// </summary>
    private readonly long[] _sectorMap;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Size of Each Sector in Bytes
    /// </summary>
    public int SectorSize
    {
        get => _header.BlockSize;
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates a PFSCReader
    /// </summary>
    /// <param name="va">An IMemoryAccessor containing the PFSC file</param>
    /// <exception cref="ArgumentException">Thrown when the accessor is not a view of a PFSC file.</exception>
    public PFSCReader(IMemoryAccessor va)
    {
        _accessor = va;

        _accessor.Read(0, out _header);

        if (_header.Magic != Constants.MAGIC_PSFC_LE)
        {
            throw new ArgumentException("Not a PFSC file: missing PFSC magic");
        }

        if (_header.Unknown4 != 0)
        {
            throw new ArgumentException(
                $"Not a PFSC file: unknown data at 0x{Constants.HEX_4:X} (expected 0, got {_header.Unknown4})"
            );
        }

        //if (hdr.Unk8 != 6)
        //  throw new ArgumentException($"Not a PFSC file: unknown data at 0x8 (expected 6, got {hdr.Unk8})");
        if (_header.BlockSize != (int)_header.BlockSize2)
        {
            throw new ArgumentException("Not a PFSC file: block size mismatch");
        }

        int num_blocks = (int)(_header.DataLength / _header.BlockSize2);

        _sectorMap = new long[num_blocks + 1];

        _accessor.ReadArray(_header.BlockOffsets, _sectorMap, 0, num_blocks + 1);
    }

    /// <summary>
    /// Creates a PFSCReader
    /// </summary>
    /// <param name="va">A ViewAccessor containing the PFSC file</param>
    /// <exception cref="ArgumentException">Thrown when the accessor is not a view of a PFSC file.</exception>
    public PFSCReader(MemoryMappedViewAccessor va) : this(new MemoryMappedViewAccessorExtended(va))
    {
    }

    /// <summary>
    /// PFSC Reader
    /// </summary>
    /// <param name="r">R</param>
    public PFSCReader(IMemoryReader r) : this(new MemoryAccessor(r))
    {
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Reads and Decompresses a Sector Into the Specified Buffer
    /// </summary>
    /// <param name="index">Zero-Based Sector Index</param>
    /// <param name="output">Output Buffer</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="index"/> is outside the valid sector range.
    /// </exception>
    public void ReadSector(int index, byte[] output)
    {
        if (index < 0 || index > _sectorMap.Length - 1)
        {
            throw new ArgumentException("Invalid index", nameof(index));
        }

        long sectorOffset = _sectorMap[index];
        long sectorSize = _sectorMap[index + 1] - sectorOffset;

        // If the sector size is equal to the block size, it means the sector is uncompressed and can be read directly.
        if (sectorSize == _header.BlockSize2)
        {
            // Fast case: uncompressed sector
            _accessor.Read(sectorOffset, output, 0, _header.BlockSize);
        }
        else if (sectorSize > _header.BlockSize2)
        {
            Array.Clear(output, 0, _header.BlockSize);
        }
        else
        {
            // Slow case: compressed sector
            byte[] sectorBuf = new byte[(int)sectorSize - 2];

            _accessor.Read(sectorOffset + 2, sectorBuf, 0, (int)sectorSize - 2);

            using MemoryStream bufStream = new(sectorBuf);
            using DeflateStream ds = new(bufStream, CompressionMode.Decompress);

            ds.ReadExactly(output.AsSpan(0, _header.BlockSize));
        }
    }

    /// <summary>
    /// Reads Data From the Specified Source Offset and Writes It to the Destination Stream
    /// </summary>
    /// <param name="startOffset">Starting Offset</param>
    /// <param name="byteCount">Byte Count</param>
    /// <param name="stream">Stream</param>
    public void Read(
        long startOffset,
        long byteCount,
        Stream stream
    )
    {
        Read(startOffset, byteCount, stream.Write);
    }

    /// <summary>
    /// Reads a Specified Number of Bytes From the Source at the Given Offset
    /// </summary>
    /// <param name="startOffset">Starting Offset</param>
    /// <param name="targetBuffer">Read Buffer</param>
    /// <param name="targetStartOffset">Zero-Based Offset</param>
    /// <param name="byteCount">Byte Count</param>
    public void Read(
        long startOffset,
        byte[] targetBuffer,
        int targetStartOffset,
        int byteCount
    )
    {
        // Perform the read operation using the Read method that takes a delegate for writing to the buffer.
        Read(startOffset, byteCount, (sourceBuffer, sourceStartOffset, count) =>
            {
                Write(sourceBuffer, sourceStartOffset, count, targetBuffer, ref targetStartOffset);
            }
        );
    }

    /// <summary>
    /// Copies a Buffered Source Sector Data Into an Output Target Buffer and Advances the Output Offset
    /// </summary>
    /// <param name="sourceBuffer">Source Buffer</param>
    /// <param name="sourceStartOffset">Source Zero-Based Offset</param>
    /// <param name="byteCount">Byte Count</param>
    /// <param name="targetBuffer">Target Buffer</param>
    /// <param name="targetStartOffset">Target Zero-Based Offset</param>
    private static void Write(
        byte[] sourceBuffer,
        int sourceStartOffset,
        int byteCount,
        byte[] targetBuffer,
        ref int targetStartOffset
    )
    {
        Buffer.BlockCopy(sourceBuffer, sourceStartOffset, targetBuffer, targetStartOffset, byteCount);

        targetStartOffset += byteCount;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads a Range of Data From the Source and Writes It Through the Supplied Callback
    /// </summary>
    /// <param name="startOffset">Start Offset</param>
    /// <param name="byteCount">Byte Count</param>
    /// <param name="writeAction">Write Action</param>
    /// <exception cref="ArgumentException">
    /// The requested range extends beyond the available data.
    /// </exception>
    private void Read(
        long startOffset,
        long byteCount,
        Action<byte[], int, int> writeAction
    )
    {
        if (startOffset + byteCount > _header.DataLength)
        {
            throw new ArgumentException("Attempt to read beyond end of file");
        }

        int sectorSize = _header.BlockSize;
        byte[] sectorBuffer = new byte[sectorSize];
        int currentSector = (int)(startOffset / sectorSize);
        int offsetIntoSector = (int)(startOffset - (sectorSize * currentSector));

        ReadSector(currentSector, sectorBuffer);

        // Read data in chunks, handling sector boundaries as needed.
        while (byteCount > 0 && startOffset < _header.DataLength)
        {
            if (offsetIntoSector >= sectorSize)
            {
                currentSector++;

                ReadSector(currentSector, sectorBuffer);

                offsetIntoSector = 0;
            }

            int bufferedRead = (int)Math.Min(sectorSize - offsetIntoSector, byteCount);

            writeAction(sectorBuffer, offsetIntoSector, bufferedRead);

            byteCount -= bufferedRead;

            offsetIntoSector += bufferedRead;

            startOffset += bufferedRead;
        }
    }

    #endregion Private Methods

    #region Disposable Support

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        _accessor.Dispose();
        GC.SuppressFinalize(this);
    }

    #endregion Disposable Support

}
