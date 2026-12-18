using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using System.Diagnostics.CodeAnalysis;
using System.IO.MemoryMappedFiles;
using System.Security.Cryptography;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Contains the functionality to construct a PFS disk image.
/// </summary>
public class PFSBuilder
{

    #region Private Methods

    /// <summary>
    /// Ceil Div
    /// </summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <returns>Integer Result</returns>
    private static int CeilDiv(
        int a,
        int b
    ) => a / b
        + (a % b == 0
            ? 0
            : 1
        );

    /// <summary>
    /// Ceil Div
    /// </summary>
    /// <param name="a">A</param>
    /// <param name="b">B</param>
    /// <returns>Long Integer Result</returns>
    private static long CeilDiv(
        long a,
        long b
    ) => a / b
        + (a % b == 0
            ? 0
            : 1
        );

    #endregion Private Methods

    #region Fields

    /// <summary>
    /// Hdr
    /// </summary>
    private PFSHeaderModel _hdr;

    /// <summary>
    /// Inodes
    /// </summary>
    private List<InodeModel> _inodes;

    /// <summary>
    /// Super Root Dirents
    /// </summary>
    private List<PFSDirentModel> _superRootDirents;

    /// <summary>
    /// Super Root Inode
    /// </summary>
    private InodeModel _superrootino;

    /// <summary>
    /// Flat Path Table Inode
    /// </summary>
    private InodeModel _fptino;

    /// <summary>
    /// Collision Resolver Inode
    /// </summary>
    private InodeModel? _crIno;

    /// <summary>
    /// All Dirs
    /// </summary>
    private List<FSDir> _allDirs;

    /// <summary>
    /// All Files
    /// </summary>
    private List<FSFile> _allFiles;

    /// <summary>
    /// All Nodes
    /// </summary>
    private List<FSNode> _allNodes;

    /// <summary>
    /// FPT
    /// </summary>
    private FlatPathTable _fpt;

    /// <summary>
    /// Col Resolver
    /// </summary>
    private CollisionResolver? _colResolver;

    /// <summary>
    /// Properties
    /// </summary>
    private readonly PFSPropertiesModel _properties;

    /// <summary>
    /// Empty Block
    /// </summary>
    private int _emptyBlock = 0x4;

    #endregion Fields

    #region Constants

    /// <summary>
    /// XTS Sector Size
    /// </summary>
    private const int XTS_SECTOR_SIZE = 0x1000;

    #endregion Constants

    #region Nested Types

    /// <summary>
    /// Block Sig Info
    /// </summary>
    /// <param name="block">Block</param>
    /// <param name="offset">Offset</param>
    /// <param name="size">Size</param>
    private struct BlockSigInfo(long block, long offset, int size = 0x10000)
    {
        /// <summary>
        /// Block
        /// </summary>
        public long Block = block;

        /// <summary>
        /// Sig Offset
        /// </summary>
        public long SigOffset = offset;

        /// <summary>
        /// Size
        /// </summary>
        public int Size = size;
    }

    #endregion Nested Types

    #region Fields

    /// <summary>
    /// Final Sigs
    /// </summary>
    private readonly Stack<BlockSigInfo> _finalSigs = new();

    /// <summary>
    /// Data Sigs
    /// </summary>
    private readonly Stack<BlockSigInfo> _dataSigs = new();

    /// <summary>
    /// Logger
    /// </summary>
    private readonly Action<string>? _logger;

    #endregion Fields

    #region Private Methods

    /// <summary>
    /// Log
    /// </summary>
    /// <param name="s">S</param>
    private void Log(
        string s
    ) => _logger?.Invoke(s);

    #endregion Private Methods

    #region Constructors

    /// <summary>
    /// Constructs a PFSBuilder with the given properties and logger.
    /// </summary>
    /// <param name="p">Properties for the image to be built</param>
    /// <param name="logger">Function that is called to report realtime PFS build status.</param>
    public PFSBuilder(
        PFSPropertiesModel p,
        Action<string>? logger = null
    )
    {
        _logger = logger;

        _properties = p;

        Setup();
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Computes the final size of this image as it will be written to disk.
    /// </summary>
    /// <returns>PFS Image size</returns>
    public long CalculatePFSSize()
    {
        return _hdr.Ndblock * _hdr.BlockSize;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// This gets called by the constructor.
    /// </summary>
    [MemberNotNull(nameof(_hdr), nameof(_inodes), nameof(_superRootDirents), nameof(_superrootino), nameof(_fptino))]
    [MemberNotNull(nameof(_allDirs), nameof(_allFiles), nameof(_allNodes), nameof(_fpt))]
    private void Setup()
    {
        // TODO: Combine the superroot-specific stuff with the rest of the data block writing.
        // I think this is as simple as adding superroot and flat_path_table to allNodes

        // Insert header digest to be calculated with the rest of the digests
        _finalSigs.Push(new BlockSigInfo(0, 0x380, 0x5A0));

        _hdr = new PFSHeaderModel
        {
            BlockSize = _properties.BlockSize,
            ReadOnly = 1,
            Mode = (
                _properties.Sign
                    ? PFS_MODE.Signed
                    : 0
            )
                | (
                    _properties.Encrypt
                        ? PFS_MODE.Encrypted
                        : 0
                )
                | PFS_MODE.UnknownFlagAlwaysSet,
            UnknownIndex = 1,

            Seed = _properties.Encrypt || _properties.Sign
                ? _properties.Seed
                : null
        };

        _inodes = [];

        Log("Setting up filesystem structure...");

        _allDirs = _properties.Root.GetAllChildrenDirs();

        _allFiles =
        [
            .. _properties.Root.GetAllChildrenFiles().Where(
                f => f.Parent?.Name != "sce_sys" || !PKG.Helpers.EntryNames.NameToID.ContainsKey(
                    f.Name ?? throw new InvalidDataException("A PFS file is missing its name.")
                )
            )
        ];

        _allNodes = [.. _allDirs.OrderBy(d => d.FullPath()).ToList()];

        _allNodes.AddRange(_allFiles);

        SetupRootStructure(FlatPathTable.HasCollision(_allNodes));

        Log($"Creating inodes ({_allDirs.Count} dirs and {_allFiles.Count} files)...");
        AddDirInodes();
        AddFileInodes();

        (_fpt, _colResolver) = FlatPathTable.Create(_allNodes);

        Log("Calculating data block layout...");
        _allNodes.Insert(0, _properties.Root);
        CalculateDataBlockLayout();
    }

    #endregion Private Methods

    #region Private Methods

    /// <summary>
    /// Get Cryptographic Material
    /// </summary>
    /// <returns>EKPFS Key And Seed</returns>
    private (byte[] Key, byte[] Seed) GetCryptographicMaterial()
    {
        byte[] key = _properties.EKPFS
            ?? throw new InvalidOperationException("The PFS signing or encryption key is missing.");

        byte[] seed = _hdr.Seed
            ?? throw new InvalidOperationException("The PFS signing or encryption seed is missing.");

        return (key, seed);
    }

    /// <summary>
    /// Write Data
    /// </summary>
    /// <param name="stream">Stream</param>
    private void WriteData(
        Stream stream
    )
    {
        Log("Writing data...");
        _hdr.WriteToStream(stream);
        WriteInodes(stream);
        WriteSuperrootDirents(stream);

        _allNodes.Insert(
            0,
            new FSFile(s => _fpt.WriteToStream(s), "flat_path_table", _fpt.Size)
            {
                Inode = _fptino
            }
        );

        if (_colResolver is not null)
        {
            InodeModel collisionInode = _crIno
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            _allNodes.Insert(
                1,
                new FSFile(s => _colResolver.WriteToStream(s), "collision_resolver", _colResolver.Size)
                {
                    Inode = collisionInode
                }
            );
        }

        for (int x = 0; x < _allNodes.Count; x++)
        {
            FSNode f = _allNodes[x];

            stream.Position = f.Inode.StartBlock * _hdr.BlockSize;

            WriteFSNode(stream, f);
        }
    }

    /// <summary>
    /// Enumerates the sectors that should be encrypted with AES-XTS
    /// </summary>
    /// <returns>Sector indices</returns>
    private IEnumerable<long> XTSSectorGen()
    {
        long totalSectors = (CalculatePFSSize() + 0xFFF) / XTS_SECTOR_SIZE;
        long xtsSector = 16;

        while (xtsSector < totalSectors)
        {
            if (xtsSector / 0x10 == _emptyBlock)
            {
                xtsSector += 16;
            }

            yield return xtsSector;

            xtsSector += 1;
        }
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Writes the PFS image using a memory mapped file. This allows for parallelization of signing and encrypting.
    /// </summary>
    /// <param name="file">The memory mapped file</param>
    /// <param name="offset">Start offset of the PFS image in the file</param>
    public void WriteImage(
        MemoryMappedFile file,
        long offset
    )
    {
        using (
            MemoryMappedViewStream viewStream = file.CreateViewStream(
                offset,
                CalculatePFSSize(),
                MemoryMappedFileAccess.ReadWrite
            )
        )
        {
            WriteData(viewStream);
        }

        using MemoryMappedViewAccessor view = file.CreateViewAccessor(
            offset,
            CalculatePFSSize(),
            MemoryMappedFileAccess.ReadWrite
        );

        if (_hdr.Mode.HasFlag(PFS_MODE.Signed))
        {
            Log("Signing in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Crypto.PFSGenSignKey(ekpfs, seed);

            // We can do the actual data blocks in parallel
            Parallel.ForEach(
                _dataSigs,
                () => Tuple.Create(new byte[_properties.BlockSize], new HMACSHA256(signKey)),
                (sig, status, local) =>
                    {
                        (byte[] signatureBuffer, HMACSHA256 hmac) = local;

                        long position = sig.Block * signatureBuffer.Length;

                        view.ReadArray(position, signatureBuffer, 0, signatureBuffer.Length);

                        position = sig.SigOffset;

                        view.WriteArray(position, HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                        view.Write(position + 32, (int)sig.Block);

                        return local;
                    },
                local => local.Item2.Dispose()
            );

            // The indirect blocks must be done after, since they rely on data block signatures
            foreach (BlockSigInfo sig in _finalSigs)
            {
                byte[] signatureBuffer = new byte[sig.Size];
                long position = sig.Block * _properties.BlockSize;

                view.ReadArray(position, signatureBuffer, 0, signatureBuffer.Length);

                position = sig.SigOffset;

                view.WriteArray(position, HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                view.Write(position + 32, (int)sig.Block);
            }
        }

        if (_hdr.Mode.HasFlag(PFS_MODE.Encrypted))
        {
            Log("Encrypting in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] tweakKey, byte[] dataKey) = Crypto.PFSGenEncKey(ekpfs, seed);

            Parallel.ForEach(

                // generates sector indices for each sector to be encrypted
                XTSSectorGen(),

                // generates thread-local data
                () => Tuple.Create(new XTSBlockTransform(dataKey, tweakKey), new byte[XTS_SECTOR_SIZE]),

                // Loop body
                (xtsSector, loopState, localData) =>
                    {
                        (XTSBlockTransform Transformer, byte[] sectorBuffer) = localData;

                        long sectorOffset = xtsSector * XTS_SECTOR_SIZE;

                        view.ReadArray(sectorOffset, sectorBuffer, 0, XTS_SECTOR_SIZE);
                        Transformer.EncryptSector(sectorBuffer, (ulong)xtsSector);
                        view.WriteArray(sectorOffset, sectorBuffer, 0, XTS_SECTOR_SIZE);

                        return localData;
                    },

                // Finalizer
                local =>
                    {
                    }
            );
        }
    }

    /// <summary>
    /// Writes the PFS image to the given stream
    /// </summary>
    public void WriteImage(
        Stream stream
    )
    {
        WriteData(stream);

        if (_hdr.Mode.HasFlag(PFS_MODE.Signed))
        {
            Log("Signing...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Crypto.PFSGenSignKey(ekpfs, seed);

            foreach (BlockSigInfo sig in _dataSigs.Concat(_finalSigs))
            {
                byte[] signatureBuffer = new byte[sig.Size];

                stream.Position = sig.Block * _properties.BlockSize;

                stream.ReadAtLeast(signatureBuffer, signatureBuffer.Length, throwOnEndOfStream: false);

                stream.Position = sig.SigOffset;

                stream.Write(HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                stream.WriteLE((int)sig.Block);
            }
        }

        if (_hdr.Mode.HasFlag(PFS_MODE.Encrypted))
        {
            Log("Encrypting...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] tweakKey, byte[] dataKey) = Crypto.PFSGenEncKey(ekpfs, seed);

            XTSBlockTransform Transformer = new(dataKey, tweakKey);
            byte[] sectorBuffer = new byte[XTS_SECTOR_SIZE];

            foreach (long xtsSector in XTSSectorGen())
            {
                stream.Position = xtsSector * XTS_SECTOR_SIZE;

                // Preserve existing output when the final sector is shorter than the buffer.
                stream.ReadAtLeast(sectorBuffer, sectorBuffer.Length, throwOnEndOfStream: false);
                Transformer.EncryptSector(sectorBuffer, (ulong)xtsSector);

                stream.Position = xtsSector * XTS_SECTOR_SIZE;

                stream.Write(sectorBuffer, 0, XTS_SECTOR_SIZE);
            }
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Adds inodes for each dir.
    /// </summary>
    private void AddDirInodes()
    {
        _inodes.Add(_properties.Root.Inode);

        foreach (FSDir dir in _allDirs.OrderBy(x => x.FullPath()))
        {
            FSDir parent = dir.Parent
                ?? throw new InvalidDataException($"The PFS directory '{dir.Name}' has no parent.");

            InodeModel ino = MakeInode(
                Mode: INODE_MODE.Dir | InodeModel.RX_ONLY,
                Number: (uint)_inodes.Count,
                Blocks: 1,
                Size: 65536,
                Flags: INODE_FLAGS.Readonly,
                Nlink: 2 // 1 link each for its own dirent and its . dirent
            );

            dir.Inode = ino;

            dir.Dirents.Add(new PFSDirentModel { Name = ".", InodeNumber = ino.Number, Type = DIRENT_TYPE.Dot });

            dir.Dirents.Add(
                new PFSDirentModel
                {
                    Name = "..",
                    InodeNumber = parent.Inode.Number,
                    Type = DIRENT_TYPE.DotDot
                }
            );

            PFSDirentModel dirent = new()
            {
                Name = dir.Name ?? throw new InvalidDataException("A PFS directory is missing its name."),
                InodeNumber = (uint)_inodes.Count,
                Type = DIRENT_TYPE.Directory
            };

            parent.Dirents.Add(dirent);

            parent.Inode.Nlink++;

            _inodes.Add(ino);
        }
    }

    /// <summary>
    /// Adds inodes for each file.
    /// </summary>
    private void AddFileInodes()
    {
        foreach (FSFile file in _allFiles.OrderBy(x => x.FullPath()))
        {
            FSDir parent = file.Parent
                ?? throw new InvalidDataException($"The PFS file '{file.Name}' has no parent.");

            InodeModel ino = MakeInode(
                Mode: INODE_MODE.File | InodeModel.RX_ONLY,
                Size: file.Size,
                SizeCompressed: file.CompressedSize,
                Number: (uint)_inodes.Count,
                Blocks: (uint)CeilDiv(file.Size, _hdr.BlockSize),
                Flags: INODE_FLAGS.Readonly | (
                    file.Compress
                        ? INODE_FLAGS.Compressed
                        : 0
                )
            );

            if (_properties.Sign) // HACK: Outer PFS images don't use readonly?
            {
                ino.Flags &= ~INODE_FLAGS.Readonly;
            }

            file.Inode = ino;

            PFSDirentModel dirent = new()
            {
                Name = file.Name ?? throw new InvalidDataException("A PFS file is missing its name."),
                Type = DIRENT_TYPE.File,
                InodeNumber = (uint)_inodes.Count
            };

            parent.Dirents.Add(dirent);
            _inodes.Add(ino);
        }
    }

    /// <summary>
    /// Round Up Size To Block
    /// </summary>
    /// <param name="size">Size</param>
    /// <returns>Long Integer Result</returns>
    private long RoundUpSizeToBlock(
        long size
    ) => CeilDiv(size, _hdr.BlockSize) * _hdr.BlockSize;

    /// <summary>
    /// Calculate Indirect Blocks
    /// </summary>
    /// <param name="size">Size</param>
    /// <returns>Long Integer Result</returns>
    private long CalculateIndirectBlocks(
        long size
    )
    {
        uint signaturesPerBlock = _hdr.BlockSize / 36;
        long blocks = CeilDiv(size, _hdr.BlockSize);
        long retVal = 0L;

        if (blocks > 12)
        {
            blocks -= 12;

            retVal++;
        }

        if (blocks > signaturesPerBlock)
        {
            blocks -= signaturesPerBlock;

            retVal += 1 + CeilDiv(blocks, signaturesPerBlock);
        }

        return retVal;
    }

    ///<summary>
    ///Given an InodeModel number and an index into the db[] array, returns the absolute offset of that array value
    ///</summary>
    private long InoNumberToOffset(
        uint number,
        int db = 0
    )
        => _hdr.BlockSize + (DinodeS32Model.SIZE_OF * number) + 0x64 + (36 * db);

    /// <summary>
    /// Sets the data blocks. Also updates header for total number of data blocks.
    /// </summary>
    private void CalculateDataBlockLayout()
    {
        // TODO: Consolidate of all this duplicate code
        if (_properties.Sign)
        {
            // Include the header block in the total count
            _hdr.Ndblock = 1;

            long inodesPerBlock = _hdr.BlockSize / DinodeS32Model.SIZE_OF;

            _hdr.DinodeCount = _inodes.Count;

            _hdr.DinodeBlockCount = CeilDiv(_inodes.Count, inodesPerBlock);

            _hdr.InodeBlockSig.Blocks = (uint)_hdr.DinodeBlockCount;

            _hdr.InodeBlockSig.Size = _hdr.DinodeBlockCount * _hdr.BlockSize;

            _hdr.InodeBlockSig.SizeCompressed = _hdr.DinodeBlockCount * _hdr.BlockSize;

            _hdr.InodeBlockSig.SetTime(_properties.FileTime);

            _hdr.InodeBlockSig.Flags = 0;

            for (int i = 0; i < _hdr.DinodeBlockCount; i++)
            {
                _hdr.InodeBlockSig.SetDirectBlock(i, 1 + i);
                _finalSigs.Push(new BlockSigInfo(1 + i, 0xB8 + (36 * i)));
            }

            _hdr.Ndblock += _hdr.DinodeBlockCount;

            _superrootino.SetDirectBlock(0, (int)(_hdr.DinodeBlockCount + 1));
            _finalSigs.Push(new BlockSigInfo(_superrootino.StartBlock, InoNumberToOffset(_superrootino.Number)));

            _hdr.Ndblock += _superrootino.Blocks;

            // flat path table
            _fptino.SetDirectBlock(0, _superrootino.StartBlock + 1);

            _fptino.Size = _fpt.Size;

            _fptino.SizeCompressed = _fpt.Size;

            _fptino.Blocks = (uint)CeilDiv(_fpt.Size, _hdr.BlockSize);

            _finalSigs.Push(new BlockSigInfo(_fptino.StartBlock, InoNumberToOffset(_fptino.Number)));

            for (int i = 1; i < _fptino.Blocks && i < 12; i++)
            {
                _fptino.SetDirectBlock(i, (int)_hdr.Ndblock++);
                _finalSigs.Push(new BlockSigInfo(_fptino.StartBlock, InoNumberToOffset(_fptino.Number, i)));
            }

            // DATs I've found include an empty block after the FPT
            _hdr.Ndblock++;

            if (_crIno is not null)
            {
                CollisionResolver collisionResolver = _colResolver
                    ?? throw new InvalidOperationException("The collision resolver is missing.");

                _crIno.Size = collisionResolver.Size;

                _crIno.SizeCompressed = collisionResolver.Size;

                _crIno.Blocks = (uint)CeilDiv(collisionResolver.Size, _hdr.BlockSize);

                if (_crIno.Blocks > 12)
                {
                    throw new InvalidOperationException(
                        "The collision resolver exceeds the supported direct block count."
                    );
                }

                for (int i = 0; i < _crIno.Blocks; i++)
                {
                    int block = (int)_hdr.Ndblock++;

                    _crIno.SetDirectBlock(i, block);
                    _finalSigs.Push(new BlockSigInfo(block, InoNumberToOffset(_crIno.Number, i)));
                }
            }

            // HACK: outer PFS has a block of zeroes that is not encrypted???
            _emptyBlock = (int)_hdr.Ndblock;

            _hdr.Ndblock++;

            long ibStartBlock = _hdr.Ndblock;

            _hdr.Ndblock += _allNodes.Sum(node => CalculateIndirectBlocks(node.Size));

            uint signaturesPerBlock = _hdr.BlockSize / 36;

            // Fill in DB/IB pointers
            foreach (FSNode n in _allNodes)
            {
                long blocks = CeilDiv(n.Size, _hdr.BlockSize);

                n.Inode.SetDirectBlock(0, (int)_hdr.Ndblock);

                n.Inode.Blocks = (uint)blocks;

                n.Inode.Size = n is FSDir
                    ? RoundUpSizeToBlock(n.Size)
                    : n.Size;

                if (n.Inode.SizeCompressed == 0)
                {
                    n.Inode.SizeCompressed = n.Inode.Size;
                }

                for (int i = 0; (blocks - i) > 0 && i < 12; i++)
                {
                    _dataSigs.Push(new BlockSigInfo((int)_hdr.Ndblock++, InoNumberToOffset(n.Inode.Number, i)));
                }

                if (blocks > 12)
                {
                    // More than 12 blocks -> use 1 indirect block
                    // ib[0]
                    _finalSigs.Push(new BlockSigInfo(ibStartBlock, InoNumberToOffset(n.Inode.Number, 12)));

                    for (
                        int i = 12, pointerOffset = 0;
                        (blocks - i) > 0 && i < (12 + signaturesPerBlock);
                        i++, pointerOffset += 36
                    )
                    {
                        // ib[0][i]
                        _dataSigs.Push(
                            new BlockSigInfo(
                                (int)_hdr.Ndblock++,
                                ibStartBlock * _hdr.BlockSize + pointerOffset
                            )
                        );
                    }

                    ibStartBlock++;
                }

                if (blocks > 12 + signaturesPerBlock)
                {
                    uint blockSigsDone = 12 + signaturesPerBlock;

                    // More than 12 + one block of pointers -> use 1 doubly-indirect block + any number of
                    // indirect blocks.
                    // ib[1] = signature for block of signatures for block of signatures for data blocks
                    _finalSigs.Push(new BlockSigInfo(ibStartBlock, InoNumberToOffset(n.Inode.Number, 13)));

                    long ib1Block = ibStartBlock;

                    for (int i = 0; i < signaturesPerBlock && blockSigsDone < blocks; i++)
                    {
                        // ib[1][i] = signature for block of signatures for data blocks
                        _finalSigs.Push(new BlockSigInfo((int)++ibStartBlock, ib1Block * _hdr.BlockSize + i * 36));

                        for (int j = 0; j < signaturesPerBlock && blockSigsDone < blocks; j++, blockSigsDone++)
                        {
                            // ib[1][i][j] = signature for data block
                            _dataSigs.Push(
                                new BlockSigInfo(
                                    (int)_hdr.Ndblock++,
                                    ibStartBlock * _hdr.BlockSize + (j * 36)
                                )
                            );
                        }
                    }
                }
            }
        }
        else
        {
            // Include the header block in the total count
            _hdr.Ndblock = 1;

            long inodesPerBlock = _hdr.BlockSize / DinodeD32Model.SIZE_OF;

            _hdr.DinodeCount = _inodes.Count;

            _hdr.DinodeBlockCount = CeilDiv(_inodes.Count, inodesPerBlock);

            _hdr.InodeBlockSig.Blocks = (uint)_hdr.DinodeBlockCount;

            _hdr.InodeBlockSig.Size = _hdr.DinodeBlockCount * _hdr.BlockSize;

            _hdr.InodeBlockSig.SizeCompressed = _hdr.DinodeBlockCount * _hdr.BlockSize;

            _hdr.InodeBlockSig.SetDirectBlock(0, (int)_hdr.Ndblock++);
            _hdr.InodeBlockSig.SetTime(_properties.FileTime);

            for (int i = 1; i < _hdr.DinodeBlockCount; i++)
            {
                if (i < 12)
                {
                    _hdr.InodeBlockSig.SetDirectBlock(i, -1);
                }

                _hdr.Ndblock++;
            }

            _superrootino.SetDirectBlock(0, (int)_hdr.Ndblock);

            _hdr.Ndblock += _superrootino.Blocks;

            // flat path table
            _fptino.SetDirectBlock(0, (int)_hdr.Ndblock++);

            _fptino.Size = _fpt.Size;

            _fptino.SizeCompressed = _fpt.Size;

            _fptino.Blocks = (uint)CeilDiv(_fpt.Size, _hdr.BlockSize);

            for (int i = 1; i < _fptino.Blocks && i < 12; i++)
            {
                _fptino.SetDirectBlock(i, (int)_hdr.Ndblock++);
            }

            // DATs I've found include an empty block after the FPT if there's no collision resolver
            if (_crIno is null)
            {
                _hdr.Ndblock++;
            }
            else
            {
                CollisionResolver collisionResolver = _colResolver
                    ?? throw new InvalidOperationException("The collision resolver is missing.");

                // collision resolver
                _crIno.SetDirectBlock(0, (int)_hdr.Ndblock++);

                _crIno.Size = collisionResolver.Size;

                _crIno.SizeCompressed = collisionResolver.Size;

                _crIno.Blocks = (uint)CeilDiv(collisionResolver.Size, _hdr.BlockSize);

                for (int i = 1; i < _crIno.Blocks && i < 12; i++)
                {
                    _crIno.SetDirectBlock(i, (int)_hdr.Ndblock++);
                }
            }

            // Calculate length of all dirent blocks
            foreach (FSNode n in _allNodes)
            {
                long blocks = CeilDiv(n.Size, _hdr.BlockSize);

                n.Inode.SetDirectBlock(0, (int)_hdr.Ndblock);

                n.Inode.Blocks = (uint)blocks;

                n.Inode.Size = n is FSDir
                    ? RoundUpSizeToBlock(n.Size)
                    : n.Size;

                if (n.Inode.SizeCompressed == 0)
                {
                    n.Inode.SizeCompressed = n.Inode.Size;
                }

                for (int i = 1; i < blocks && i < 12; i++)
                {
                    n.Inode.SetDirectBlock(i, -1);
                }

                _hdr.Ndblock += blocks;
            }
        }

        // Hack: set a minimum size for the PFS image.
        _hdr.Ndblock = Math.Max(_hdr.Ndblock, _properties.MinBlocks);
    }

    /// <summary>
    /// Make Inode
    /// </summary>
    /// <param name="Mode">Mode</param>
    /// <param name="Blocks">Blocks</param>
    /// <param name="Size">Size</param>
    /// <param name="SizeCompressed">Size Compressed</param>
    /// <param name="Nlink">Nlink</param>
    /// <param name="Number">Number</param>
    /// <param name="Flags">Flags</param>
    /// <returns>Inode Model Result</returns>
    private InodeModel MakeInode(
        INODE_MODE Mode,
        uint Blocks,
        long Size = 0,
        long SizeCompressed = 0,
        ushort Nlink = 1,
        uint Number = 0,
        INODE_FLAGS Flags = 0
    )
    {
        InodeModel ret;

        if (_properties.Sign)
        {
            ret = new DinodeS32Model()
            {
                Mode = Mode,
                Blocks = Blocks,
                Size = Size,
                SizeCompressed = SizeCompressed,
                Nlink = Nlink,
                Number = Number,
                Flags = Flags | INODE_FLAGS.Unk2 | INODE_FLAGS.Unk3,
            };
        }
        else
        {
            ret = new DinodeD32Model()
            {
                Mode = Mode,
                Blocks = Blocks,
                Size = Size,
                SizeCompressed = SizeCompressed,
                Nlink = Nlink,
                Number = Number,
                Flags = Flags
            };
        }

        ret.SetTime(_properties.FileTime);

        return ret;
    }

    /// <summary>
    /// Creates inodes and dirents for superroot, flat_path_table, and uroot.
    /// Also, creates the root node for the FS tree.
    /// </summary>
    [MemberNotNull(nameof(_superrootino), nameof(_fptino), nameof(_superRootDirents))]
    private void SetupRootStructure(
        bool hasCollision
    )
    {
        uint inodeNum = 0u;

        _superrootino = MakeInode(
            Mode: INODE_MODE.Dir | InodeModel.RX_ONLY,
            Blocks: 1,
            Size: 65536,
            SizeCompressed: 65536,
            Nlink: 1,
            Number: inodeNum++,
            Flags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
        );

        _inodes.Add(_superrootino);

        _fptino = MakeInode(
            Mode: INODE_MODE.File | InodeModel.RX_ONLY,
            Blocks: 1,
            Number: inodeNum++,
            Flags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
        );

        _inodes.Add(_fptino);

        if (hasCollision)
        {
            _crIno = MakeInode(
                Mode: INODE_MODE.File | InodeModel.RX_ONLY,
                Blocks: 1,
                Number: inodeNum++,
                Flags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
            );

            _inodes.Add(_crIno);
        }

        InodeModel rootInode = MakeInode(
            Mode: INODE_MODE.Dir | InodeModel.RX_ONLY,
            Number: inodeNum++,
            Size: 65536,
            SizeCompressed: 65536,
            Blocks: 1,
            Flags: INODE_FLAGS.Readonly,
            Nlink: 3
        );

        _superRootDirents =
        [
            new() { InodeNumber = _fptino.Number, Name = "flat_path_table", Type = DIRENT_TYPE.File },
        ];

        if (hasCollision)
        {
            InodeModel collisionInode = _crIno
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            _superRootDirents.Add(
                new PFSDirentModel
                {
                    InodeNumber = collisionInode.Number,
                    Name = "collision_resolver",
                    Type = DIRENT_TYPE.File
                }
            );
        }

        _superRootDirents.Add(
            new PFSDirentModel { InodeNumber = rootInode.Number, Name = "uroot", Type = DIRENT_TYPE.Directory }
        );

        _properties.Root.Name = "uroot";

        _properties.Root.Inode = rootInode;

        _properties.Root.Dirents =
        [
            new() { Name = ".", Type = DIRENT_TYPE.Dot, InodeNumber = rootInode.Number },
            new() { Name = "..", Type = DIRENT_TYPE.DotDot, InodeNumber = rootInode.Number }
        ];

        if (_properties.Sign) // HACK: Outer PFS lacks readonly flags
        {
            _superrootino.Flags &= ~INODE_FLAGS.Readonly;

            _fptino.Flags &= ~INODE_FLAGS.Readonly;

            rootInode.Flags &= ~INODE_FLAGS.Readonly;
        }
    }

    /// <summary>
    /// Writes all the inodes to the image file.
    /// </summary>
    /// <param name="s">Output Stream</param>
    private void WriteInodes(
        Stream s
    )
    {
        s.Position = _hdr.BlockSize;

        foreach (InodeModel di in _inodes)
        {
            di.WriteToStream(s);

            if (s.Position % _hdr.BlockSize > _hdr.BlockSize - (_properties.Sign
                ? DinodeS32Model.SIZE_OF
                : DinodeD32Model.SIZE_OF))
            {
                s.Position += _hdr.BlockSize - (s.Position % _hdr.BlockSize);
            }
        }
    }

    /// <summary>
    /// Writes the dirents for the superroot, which precede the flat_path_table.
    /// </summary>
    /// <param name="stream"></param>
    private void WriteSuperrootDirents(
        Stream stream
    )
    {
        stream.Position = _hdr.BlockSize * (_hdr.DinodeBlockCount + 1);

        foreach (PFSDirentModel d in _superRootDirents)
        {
            d.WriteToStream(stream);
        }
    }

    /// <summary>
    /// Write Filesystem Node Data Blocks
    /// </summary>
    /// <param name="s">Output Stream</param>
    /// <param name="f">Filesystem Node</param>
    private void WriteFSNode(
        Stream s,
        FSNode f
    )
    {
        if (f is FSDir dir)
        {
            int startBlock = f.Inode.StartBlock;

            foreach (PFSDirentModel d in dir.Dirents)
            {
                d.WriteToStream(s);

                if (s.Position % _hdr.BlockSize > _hdr.BlockSize - PFSDirentModel.MaxSize)
                {
                    s.Position = ++startBlock * _hdr.BlockSize;
                }
            }
        }
        else if (f is FSFile file)
        {
            file.Write(s);
        }
    }

    #endregion Private Methods

}
