using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using System.IO.MemoryMappedFiles;

namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Class allowing parallel readonly access to a PFS archive
/// </summary>
public class PFSReader
{

    #region Fields

    /// <summary>
    /// Reader
    /// </summary>
    private readonly IMemoryReader _reader;

    /// <summary>
    /// Hdr
    /// </summary>
    private readonly PFSHeaderModel _hdr;

    /// <summary>
    /// Dinodes
    /// </summary>
    private readonly PFSInodeModel[] _dinodes;

    /// <summary>
    /// Root
    /// </summary>
    private readonly PFSReaderDir _root;

    /// <summary>
    /// Uroot
    /// </summary>
    private readonly PFSReaderDir _uroot;

    /// <summary>
    /// Sector Buf
    /// </summary>
    private readonly byte[] _sectorBuf;

    /// <summary>
    /// Sector Stream
    /// </summary>
    private readonly MemoryStream _sectorStream;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// PFS Reader
    /// </summary>
    /// <param name="r">R</param>
    /// <param name="pfs_flags">PFS Flags</param>
    /// <param name="ekpfs">EKPFS</param>
    /// <param name="tweak">Tweak</param>
    /// <param name="data">Data</param>
    public PFSReader(
        MemoryMappedViewAccessor r,
        ulong pfs_flags = 0,
        byte[]? ekpfs = null,
        byte[]? tweak = null,
        byte[]? data = null
    ) : this(new MemoryMappedViewAccessorExtended(r), pfs_flags, ekpfs, tweak, data)
    {
    }

    /// <summary>
    /// PFS Reader
    /// </summary>
    /// <param name="r">R</param>
    /// <param name="pfs_flags">PFS Flags</param>
    /// <param name="ekpfs">EKPFS</param>
    /// <param name="tweak">Tweak</param>
    /// <param name="data">Data</param>
    public PFSReader(
        IMemoryReader r,
        ulong pfs_flags = 0,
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
            _hdr = PFSHeaderModel.ReadFromStream(ms);
        }

        int dinodeSize;
        Func<Stream, PFSInodeModel> dinodeReader;

        if (_hdr.Mode.HasFlag(PFS_MODE.Signed))
        {
            _dinodes = new Signed32BitInodeModel[_hdr.DiskInodeCount];

            dinodeReader = Signed32BitInodeModel.ReadFromStream;

            dinodeSize = 0x2C8;
        }
        else
        {
            _dinodes = new Unsigned32BitInodeModel[_hdr.DiskInodeCount];

            dinodeReader = Unsigned32BitInodeModel.ReadFromStream;

            dinodeSize = 0xA8;
        }

        if (_hdr.Mode.HasFlag(PFS_MODE.Encrypted))
        {
            uint xtsStartSector = _hdr.BlockSize / Constants.HEX_1000;

            if (ekpfs is not null)
            {
                byte[] seed = _hdr.Seed
                    ?? throw new InvalidDataException("The encrypted PFS image is missing its seed.");

                (byte[] tweakKey, byte[] dataKey) = Crypto.PFSGenEncKey(
                    ekpfs,
                    seed,
                    (pfs_flags & 0x2000000000000000UL) != 0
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

        long maxPerSector = _hdr.BlockSize / dinodeSize;

        _sectorBuf = new byte[_hdr.BlockSize];

        _sectorStream = new MemoryStream(_sectorBuf);

        for (int i = 0; i < _hdr.DiskInodeBlockCount; i++)
        {
            long position = _hdr.BlockSize + _hdr.BlockSize * i;

            _reader.Read(position, _sectorBuf, 0, _sectorBuf.Length);

            _sectorStream.Position = 0;

            for (int j = 0; j < maxPerSector && total < _hdr.DiskInodeCount; j++)
            {
                _dinodes[total++] = dinodeReader(_sectorStream);
            }
        }

        _root = LoadDir(0, null, string.Empty);

        _uroot = _root.Get(Constants.DIRECTORY_UROOT) as PFSReaderDir
            ?? throw new Exception($"Invalid PFS image (no {Constants.DIRECTORY_UROOT})");

        _uroot.Name = Constants.DIRECTORY_UROOT;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Header
    /// </summary>
    /// <value>PFS Header Model</value>
    public PFSHeaderModel Header => _hdr;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Get File
    /// </summary>
    /// <param name="fullPath">Full Path</param>
    /// <returns>PFS Reader File, or <see langword="null"/> if the path does not identify a file</returns>
    public PFSReaderFile? GetFile(string fullPath)
    {
        return _uroot.GetPath(fullPath) as PFSReaderFile;
    }

    /// <summary>
    /// Get All Files
    /// </summary>
    /// <returns>I Enumerable&lt;PFS Reader File&gt; Result</returns>
    public IEnumerable<PFSReaderFile> GetAllFiles()
    {
        return _uroot.GetAllFiles();
    }

    /// <summary>
    /// Get U Root
    /// </summary>
    /// <returns>PFS Reader Dir Result</returns>
    public PFSReaderDir GetURoot()
    {
        return _uroot;
    }

    /// <summary>
    /// Get Super Root
    /// </summary>
    /// <returns>PFS Reader Dir Result</returns>
    public PFSReaderDir GetSuperRoot()
    {
        return _root;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Load Dir
    /// </summary>
    /// <param name="dinode">Dinode</param>
    /// <param name="parent">Parent</param>
    /// <param name="name">Name</param>
    /// <returns>PFS Reader Dir Result</returns>
    private PFSReaderDir LoadDir(
        uint dinode,
        PFSReaderDir? parent,
        string name
    )
    {
        // 100M blocks is enough for a 6TB file.
        const int MAX_BLOCKS = 100_000_000;

        PFSReaderDir ret = new()
        {
            Name = name,
            Parent = parent
        };

        PFSInodeModel ino = _dinodes[dinode];
        List<Func<PFSReaderDir>> postLoad = [];
        int blocks = (int)ino.Blocks;

        if (
            blocks < 1
            || ino.StartBlock < 1
            || ino.StartBlock > MAX_BLOCKS
            || blocks > MAX_BLOCKS
        )
        {
            throw new Exception($"inode {dinode} is corrupt. ");
        }

        foreach (int x in Enumerable.Range(ino.StartBlock, blocks))
        {
            long position = _hdr.BlockSize * x;

            _reader.Read(position, _sectorBuf, 0, _sectorBuf.Length);

            _sectorStream.Position = 0;

            while (position < _hdr.BlockSize * (x + 1))
            {
                PFSDirectoryEntryModel dirent = PFSDirectoryEntryModel.ReadFromStream(_sectorStream);

                if (dirent.EntSize == 0)
                {
                    break;
                }

                switch (dirent.Type)
                {
                    case DIRECTORY_ENTRY_TYPE.File:
                        ret.Children.Add(LoadFile(dirent.InodeNumber, ret, dirent.Name));
                        break;
                    case DIRECTORY_ENTRY_TYPE.Directory:
                        postLoad.Add(() => LoadDir(dirent.InodeNumber, ret, dirent.Name));
                        break;
                    case DIRECTORY_ENTRY_TYPE.Dot:
                        break;
                    case DIRECTORY_ENTRY_TYPE.DotDot:
                        break;
                    default:
                        break;
                }

                position += dirent.EntSize;
            }
        }

        foreach (Func<PFSReaderDir> p in postLoad)
        {
            ret.Children.Add(p());
        }

        return ret;
    }

    /// <summary>
    /// Load File
    /// </summary>
    /// <param name="dinode">Dinode</param>
    /// <param name="parent">Parent</param>
    /// <param name="name">Name</param>
    /// <returns>PFS Reader File Result</returns>
    private PFSReaderFile LoadFile(
        uint dinode,
        PFSReaderDir parent,
        string name
    )
    {
        int[]? blocks = null;

        if (_dinodes[dinode].Blocks > 1 && _dinodes[dinode].DirectBlocks[1] != -1)
        {
            if (!_hdr.Mode.HasFlag(PFS_MODE.Signed))
            {
                throw new Exception("Unsigned PFS images probably shouldn't have noncontiguous blocks");
            }

            blocks = new int[_dinodes[dinode].Blocks];

            long remainingBlocks = _dinodes[dinode].Blocks;
            uint sigsPerBlock = _hdr.BlockSize / 36;

            for (int i = 0; i < 12 && i < remainingBlocks; i++)
            {
                blocks[i] = _dinodes[dinode].DirectBlocks[i];
            }

            BufferedMemoryReader bufferedReader = new(_reader, Constants.HEX_10000);

            remainingBlocks -= 12;

            long blockIndexOffset = 12;

            for (int i = 0; i < remainingBlocks && i < sigsPerBlock; i++)
            {
                bufferedReader.Read(
                    _dinodes[dinode].IndirectBlocks[0] * _hdr.BlockSize + (i * 36) + 32,
                    out blocks[i + blockIndexOffset]
                );
            }

            remainingBlocks -= sigsPerBlock;

            blockIndexOffset += sigsPerBlock;

            for (int j = 0; j * sigsPerBlock < remainingBlocks; j++)
            {
                bufferedReader.Read(
                    _dinodes[dinode].IndirectBlocks[1] * _hdr.BlockSize + (j * 36) + 32,
                    out int indirectBlockOffset
                );

                for (int i = 0; i < sigsPerBlock && i + (j * sigsPerBlock) < remainingBlocks; i++)
                {
                    bufferedReader.Read(
                        indirectBlockOffset * _hdr.BlockSize + (i * 36) + 32,
                        out blocks[i + blockIndexOffset]
                    );
                }

                blockIndexOffset += sigsPerBlock;
            }

            bool contiguous = true;

            _ = blocks[0] - 1;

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
            Name = name,
            Parent = parent,
            Offset = _dinodes[dinode].StartBlock * _hdr.BlockSize,
            Size = _dinodes[dinode].Size,
            CompressedSize = _dinodes[dinode].SizeCompressed,
            InodeNumber = dinode,
            Blocks = blocks,
        };
    }

    #endregion Private Methods

}
