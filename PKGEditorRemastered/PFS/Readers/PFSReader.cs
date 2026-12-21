using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;

namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Class Allowing Parallel Readonly Access to a PFS Archive
/// </summary>
public class PFSReader
{

    #region Fields

    /// <summary>
    /// Reader
    /// </summary>
    private readonly IMemoryReader _reader;

    /// <summary>
    /// PFS Header
    /// </summary>
    private readonly PFSHeaderModel _header;

    /// <summary>
    /// PFS Disk Inodes
    /// </summary>
    private readonly PFSInodeModel[] _diskInodes;

    /// <summary>
    /// PFS Root Directory
    /// </summary>
    private readonly PFSReaderDirectory _rootDirectory;

    /// <summary>
    /// PFS URoot Directory
    /// </summary>
    private readonly PFSReaderDirectory _urootDirectory;

    /// <summary>
    /// Sector Buffer
    /// </summary>
    private readonly byte[] _sectorBuffer;

    /// <summary>
    /// Sector Stream
    /// </summary>
    private readonly MemoryStream _sectorStream;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Header
    /// </summary>
    /// <value>PFS Header Model</value>
    public PFSHeaderModel Header
    {
        get => _header;
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// PFS Reader Using a Memory Mapped View Accessor
    /// </summary>
    /// <param name="a">Memory Mapped View Accessor</param>
    /// <param name="pfsFlags">PFS Flags</param>
    /// <param name="ekpfs">EKPFS</param>
    /// <param name="tweak">Tweak</param>
    /// <param name="data">Data</param>
    public PFSReader(
        MemoryMappedViewAccessor a,
        ulong pfsFlags = 0,
        byte[]? ekpfs = null,
        byte[]? tweak = null,
        byte[]? data = null
    ) : this(new MemoryMappedViewAccessorExtended(a), pfsFlags, ekpfs, tweak, data)
    {
    }

    /// <summary>
    /// PFS Reader Using a Memory Reader
    /// </summary>
    /// <param name="r">Memory Reader</param>
    /// <param name="pfsFlags">PFS Flags</param>
    /// <param name="ekpfs">EKPFS</param>
    /// <param name="tweak">Tweak</param>
    /// <param name="data">Data</param>
    public PFSReader(
        IMemoryReader r,
        ulong pfsFlags = 0,
        byte[]? ekpfs = null,
        byte[]? tweak = null,
        byte[]? data = null
    )
    {
        _reader = r;

        byte[] buf = new byte[Constants.HEX_400];

        _reader.Read(0, buf, 0, Constants.HEX_400);

        using (MemoryStream ms = new(buf))
        {
            _header = PFSHeaderModel.ReadFromStream(ms);
        }

        int diskInodeSize;
        Func<Stream, PFSInodeModel> diskInodeReader;

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Signed))
        {
            _diskInodes = new Signed32BitInodeModel[_header.DiskInodeCount];

            diskInodeReader = Signed32BitInodeModel.ReadFromStream;

            diskInodeSize = 0x2C8;
        }
        else
        {
            _diskInodes = new Unsigned32BitInodeModel[_header.DiskInodeCount];

            diskInodeReader = Unsigned32BitInodeModel.ReadFromStream;

            diskInodeSize = 0xA8;
        }

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Encrypted))
        {
            uint xtsStartSector = _header.BlockSize / Constants.HEX_1000;

            if (ekpfs is not null)
            {
                byte[] headerSeed = _header.Seed
                    ?? throw new InvalidDataException("The encrypted PFS image is missing its seed.");

                (byte[] dataKey, byte[] tweakKey) = Utilities.GeneratePFSEncryptionKey(
                    ekpfs,
                    headerSeed,
                    (pfsFlags & 0x2000000000000000UL) != 0
                );

                _reader = new XTSDecryptReader(_reader, dataKey, tweakKey, xtsStartSector, Constants.HEX_1000);
            }
            else if (data is not null && tweak is not null)
            {
                _reader = new XTSDecryptReader(_reader, data, tweak, xtsStartSector, Constants.HEX_1000);
            }
            else
            {
                throw new ArgumentException("PFS image is encrypted but no decryption key was provided");
            }
        }

        int total = 0;

        long maxPerSector = _header.BlockSize / diskInodeSize;

        _sectorBuffer = new byte[_header.BlockSize];

        _sectorStream = new MemoryStream(_sectorBuffer);

        // Load all the disk inodes into memory
        for (int i = 0; i < _header.DiskInodeBlockCount; i++)
        {
            long position = _header.BlockSize + _header.BlockSize * i;

            _reader.Read(position, _sectorBuffer, 0, _sectorBuffer.Length);

            _sectorStream.Position = 0;

            for (int j = 0; j < maxPerSector && total < _header.DiskInodeCount; j++)
            {
                _diskInodes[total++] = diskInodeReader(_sectorStream);
            }
        }

        _rootDirectory = LoadDir(0, null, string.Empty);

        _urootDirectory = _rootDirectory.GetChildNodeByName(Constants.DIRECTORY_UROOT) as PFSReaderDirectory
            ?? throw new Exception($"Invalid PFS image (no {Constants.DIRECTORY_UROOT})");

        _urootDirectory.Name = Constants.DIRECTORY_UROOT;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Retrieve a File by its Full Path From the URoot Directory
    /// </summary>
    /// <param name="fullPath">Full Path</param>
    /// <returns>PFS Reader File, or <see langword="null"/> if the path does not identify a file</returns>
    public PFSReaderFile? GetFile(string fullPath)
    {
        return _urootDirectory.GetChildNodeFromPath(fullPath) as PFSReaderFile;
    }

    /// <summary>
    /// Retrieve All Files From the URoot Directory
    /// </summary>
    /// <returns>I Enumerable&lt;PFS Reader File&gt; Result</returns>
    public IEnumerable<PFSReaderFile> GetAllFiles()
    {
        return _urootDirectory.GetAllFiles();
    }

    /// <summary>
    /// Retrieves the URoot Directory
    /// </summary>
    /// <returns>PFS Reader Dir Result</returns>
    public PFSReaderDirectory GetURoot()
    {
        return _urootDirectory;
    }

    /// <summary>
    /// Retrieves the Super Root Directory
    /// </summary>
    /// <returns>PFS Reader Dir Result</returns>
    public PFSReaderDirectory GetSuperRoot()
    {
        return _rootDirectory;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Loads a Directory and its Children Recursively
    /// </summary>
    /// <param name="diskInode">Disk Inode</param>
    /// <param name="parentDirectory">Parent Directory</param>
    /// <param name="directoryName">Directory Name</param>
    /// <returns>PFS Directory</returns>
    private PFSReaderDirectory LoadDir(
        uint diskInode,
        PFSReaderDirectory? parentDirectory,
        string directoryName
    )
    {
        // 100M blocks is enough for a 6TB file.
        const int MAX_BLOCKS = 100_000_000;

        PFSReaderDirectory retVal = new()
        {
            Name = directoryName,
            Parent = parentDirectory
        };

        PFSInodeModel inode = _diskInodes[diskInode];
        List<Func<PFSReaderDirectory>> postLoad = [];
        int blocks = (int)inode.Blocks;

        if (
            blocks < 1
            || inode.StartBlock < 1
            || inode.StartBlock > MAX_BLOCKS
            || blocks > MAX_BLOCKS
        )
        {
            throw new Exception($"inode {diskInode} is corrupt. ");
        }

        // Read each block of the directory
        foreach (int block in Enumerable.Range(inode.StartBlock, blocks))
        {
            long position = _header.BlockSize * block;

            _reader.Read(position, _sectorBuffer, 0, _sectorBuffer.Length);

            _sectorStream.Position = 0;

            // Read directory entries until we reach the end of the block or encounter a directory entry with size 0
            while (position < _header.BlockSize * (block + 1))
            {
                PFSDirectoryEntryModel directoryEntry = PFSDirectoryEntryModel.ReadFromStream(_sectorStream);

                if (directoryEntry.Size == 0)
                {
                    break;
                }

                switch (directoryEntry.Type)
                {
                    case DIRECTORY_ENTRY_TYPE.File:
                        retVal.Children.Add(LoadFile(directoryEntry.InodeNumber, retVal, directoryEntry.Name));
                        break;
                    case DIRECTORY_ENTRY_TYPE.Directory:
                        postLoad.Add(() => LoadDir(directoryEntry.InodeNumber, retVal, directoryEntry.Name));
                        break;
                    case DIRECTORY_ENTRY_TYPE.Dot:
                        break;
                    case DIRECTORY_ENTRY_TYPE.DotDot:
                        break;
                    default:
                        break;
                }

                position += directoryEntry.Size;
            }
        }

        foreach (Func<PFSReaderDirectory> p in postLoad)
        {
            retVal.Children.Add(p());
        }

        return retVal;
    }

    /// <summary>
    /// Loads a File at a Given Disk Inode and Returns a PFSReaderFile Object
    /// </summary>
    /// <param name="diskInode">Disk Inode</param>
    /// <param name="parentDirectory">Parent Directory</param>
    /// <param name="fileName">File Name</param>
    /// <returns>PFS File</returns>
    private PFSReaderFile LoadFile(
        uint diskInode,
        PFSReaderDirectory parentDirectory,
        string fileName
    )
    {
        int[]? blocks = null;

        // If the file has more than one block and the second direct block number is not -1, we need to read
        // the indirect blocks
        if (_diskInodes[diskInode].Blocks > 1 && _diskInodes[diskInode].DirectBlockNumbers[1] != -1)
        {
            if (!_header.Mode.HasFlag(PFS_MODE_FLAGS.Signed))
            {
                throw new Exception("Unsigned PFS images probably shouldn't have noncontiguous blocks");
            }

            blocks = new int[_diskInodes[diskInode].Blocks];

            long remainingBlocks = _diskInodes[diskInode].Blocks;
            uint sigsPerBlock = _header.BlockSize / 36;

            // Read the direct blocks first
            for (int i = 0; i < 12 && i < remainingBlocks; i++)
            {
                blocks[i] = _diskInodes[diskInode].DirectBlockNumbers[i];
            }

            BufferedMemoryReader bufferedReader = new(_reader, Constants.HEX_10000);

            remainingBlocks -= 12;

            long blockIndexOffset = 12;

            // Read the first indirect block
            for (int i = 0; i < remainingBlocks && i < sigsPerBlock; i++)
            {
                bufferedReader.Read(
                    _diskInodes[diskInode].IndirectBlockNumbers[0] * _header.BlockSize + (i * 36) + 32,
                    out blocks[i + blockIndexOffset]
                );
            }

            remainingBlocks -= sigsPerBlock;

            blockIndexOffset += sigsPerBlock;

            // Read the second indirect block
            for (int j = 0; j * sigsPerBlock < remainingBlocks; j++)
            {
                bufferedReader.Read(
                    _diskInodes[diskInode].IndirectBlockNumbers[1] * _header.BlockSize + (j * 36) + 32,
                    out int indirectBlockOffset
                );

                // Read the blocks from the indirect block
                for (int i = 0; i < sigsPerBlock && i + (j * sigsPerBlock) < remainingBlocks; i++)
                {
                    bufferedReader.Read(
                        indirectBlockOffset * _header.BlockSize + (i * 36) + 32,
                        out blocks[i + blockIndexOffset]
                    );
                }

                blockIndexOffset += sigsPerBlock;
            }

            bool contiguous = true;

            _ = blocks[0] - 1;

            // Check if the blocks are contiguous
            for (int i = 1; i < blocks.Length; i++)
            {
                if (blocks[i - 1] + 1 != blocks[i])
                {
                    contiguous = false;

                    break;
                }
            }

            if (contiguous)
            {
                blocks = null;
            }
        }

        return new PFSReaderFile(_reader)
        {
            Name = fileName,
            Parent = parentDirectory,
            Offset = _diskInodes[diskInode].StartBlock * _header.BlockSize,
            Size = _diskInodes[diskInode].Size,
            CompressedSize = _diskInodes[diskInode].SizeCompressed,
            InodeNumber = diskInode,
            Blocks = blocks,
        };
    }

    #endregion Private Methods

}
