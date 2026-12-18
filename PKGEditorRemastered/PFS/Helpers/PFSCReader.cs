using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// This wraps a Memory mapped file view of a PFSC file so that you can access it
/// as though it were uncompressed.
/// </summary>
public partial class PFSCReader : IMemoryReader
{

    #region Constants

    /// <summary>
    /// Magic
    /// </summary>
    public const int MAGIC = 0x43534650;

    #endregion Constants

    /// <summary>
    /// Accessor
    /// </summary>
    private readonly IMemoryAccessor _accessor;

    /// <summary>
    /// Hdr
    /// </summary>
    private PFSCHdr _hdr;

    /// <summary>
    /// Sector Map
    /// </summary>
    private readonly long[] _sectorMap;

    /// <summary>
    /// Creates a PFSCReader
    /// </summary>
    /// <param name="va">An IMemoryAccessor containing the PFSC file</param>
    /// <exception cref="ArgumentException">Thrown when the accessor is not a view of a PFSC file.</exception>
    public PFSCReader(IMemoryAccessor va)
    {
        _accessor = va;

        _accessor.Read(0, out _hdr);

        if (_hdr.Magic != MAGIC)
        {
            throw new ArgumentException("Not a PFSC file: missing PFSC magic");
        }

        if (_hdr.Unk4 != 0)
        {
            throw new ArgumentException(
                $"Not a PFSC file: unknown data at 0x{Constants.HEX_4:X} (expected 0, got {_hdr.Unk4})"
            );
        }

        //if (hdr.Unk8 != 6)
        //  throw new ArgumentException($"Not a PFSC file: unknown data at 0x8 (expected 6, got {hdr.Unk8})");
        if (_hdr.BlockSz != (int)_hdr.BlockSz2)
        {
            throw new ArgumentException("Not a PFSC file: block size mismatch");
        }

        int num_blocks = (int)(_hdr.DataLength / _hdr.BlockSz2);

        _sectorMap = new long[num_blocks + 1];

        _accessor.ReadArray(_hdr.BlockOffsets, _sectorMap, 0, num_blocks + 1);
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

    /// <summary>
    /// Gets the decompressed sector size.
    /// </summary>
    /// <value>The sector size in bytes.</value>
    public int SectorSize => _hdr.BlockSz;

    /// <summary>
    /// Reads the sector at the given index into the given byte array.
    /// </summary>
    /// <param name="idx">sector index (multiply by SectorSize to get the byte offset)</param>
    /// <param name="output">byte array where sector will be written</param>
    public void ReadSector(int idx, byte[] output)
    {
        if (idx < 0 || idx > _sectorMap.Length - 1)
        {
            throw new ArgumentException("Invalid index", nameof(idx));
        }

        long sectorOffset = _sectorMap[idx];
        long sectorSize = _sectorMap[idx + 1] - sectorOffset;

        if (sectorSize == _hdr.BlockSz2)
        {
            // fast case: uncompressed sector
            _accessor.Read(sectorOffset, output, 0, _hdr.BlockSz);
        }
        else if (sectorSize > _hdr.BlockSz2)
        {
            Array.Clear(output, 0, _hdr.BlockSz);
        }
        else
        {
            // slow case: compressed sector
            byte[] sectorBuf = new byte[(int)sectorSize - 2];

            _accessor.Read(sectorOffset + 2, sectorBuf, 0, (int)sectorSize - 2);

            using MemoryStream bufStream = new(sectorBuf);
            using DeflateStream ds = new(bufStream, CompressionMode.Decompress);

            ds.ReadExactly(output.AsSpan(0, _hdr.BlockSz));
        }
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="src">Src</param>
    /// <param name="count">Count</param>
    /// <param name="Write">Write</param>
    private void Read(
        long src,
        long count,
        Action<byte[], int, int> Write
    )
    {
        if (src + count > _hdr.DataLength)
        {
            throw new ArgumentException("Attempt to read beyond end of file");
        }

        int sectorSize = _hdr.BlockSz;
        byte[] sectorBuffer = new byte[sectorSize];
        int currentSector = (int)(src / sectorSize);
        int offsetIntoSector = (int)(src - (sectorSize * currentSector));

        ReadSector(currentSector, sectorBuffer);

        while (count > 0 && src < _hdr.DataLength)
        {
            if (offsetIntoSector >= sectorSize)
            {
                currentSector++;

                ReadSector(currentSector, sectorBuffer);

                offsetIntoSector = 0;
            }

            int bufferedRead = (int)Math.Min(sectorSize - offsetIntoSector, count);

            Write(sectorBuffer, offsetIntoSector, bufferedRead);

            count -= bufferedRead;

            offsetIntoSector += bufferedRead;

            src += bufferedRead;
        }
    }

    /// <summary>
    /// Read `count` bytes at location `src` into the writeable Stream `dest`
    /// </summary>
    /// <param name="src">Byte offset into PFSC</param>
    /// <param name="count">Number of bytes to read</param>
    /// <param name="dest">Output stream</param>
    public void Read(
        long src,
        long count,
        Stream dest
    )
    {
        Read(src, count, dest.Write);
    }

    /// <summary>
    /// Read `count` bytes at location `src` into the byte array at offset `offset`
    /// </summary>
    /// <param name="src">Byte offset into PFSC</param>
    /// <param name="buffer">Output byte array</param>
    /// <param name="offset">Offset into byte array</param>
    /// <param name="count">Number of bytes to read</param>
    public void Read(
        long src,
        byte[] buffer,
        int offset,
        int count
    )
    {
        Read(src, count, (sectorBuffer, offsetIntoSector, bufferedRead) =>
        {
            Buffer.BlockCopy(sectorBuffer, offsetIntoSector, buffer, offset, bufferedRead);

            offset += bufferedRead;
        });
    }

    /// <summary>
    /// Dispose
    /// </summary>
    public void Dispose()
    {
        _accessor.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// PFSC Hdr
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 0x30)]
    private struct PFSCHdr
    {
        /// <summary>
        /// Magic
        /// </summary>
        public int Magic;

        /// <summary>
        /// Unk4
        /// </summary>
        public int Unk4;

        /// <summary>
        /// Unk8
        /// </summary>
        public int Unk8;

        /// <summary>
        /// Block Sz
        /// </summary>
        public int BlockSz;

        /// <summary>
        /// Block Sz2
        /// </summary>
        public long BlockSz2;

        /// <summary>
        /// Block Offsets
        /// </summary>
        public long BlockOffsets;

        /// <summary>
        /// Data Start
        /// </summary>
        public ulong DataStart;

        /// <summary>
        /// Data Length
        /// </summary>
        public long DataLength;
    }
}
