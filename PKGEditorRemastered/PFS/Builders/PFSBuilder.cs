using PKGEditorRemastered.Helpers;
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
/// Contains the functionality to construct a PlayStation file system disk image.
/// </summary>
public class PFSBuilder
{

    #region Private Fields

    /// <summary>
    /// Stores the PFS header model.
    /// </summary>
    private PFSHeaderModel _header;

    /// <summary>
    /// The PFS inode models managed by the builder.
    /// </summary>
    private List<PFSInodeModel> _inodes;

    /// <summary>
    ///The directory entries for the PFS super root.
    /// </summary>
    private List<PFSDirectoryEntryModel> _srdEntries;

    /// <summary>
    /// The inode model for the PFS super-root directory.
    /// </summary>
    private PFSInodeModel _srdInode;

    /// <summary>
    /// Stores the PFS inode model used for the flat path table inode.
    /// </summary>
    private PFSInodeModel _fptInode;

    /// <summary>
    /// Stores the collision resolver PFS inode model.
    /// </summary>
    private PFSInodeModel? _crInode;

    /// <summary>
    /// All PFS directories in the filesystem structure.
    /// </summary>
    private List<PFSDirectory> _allDirs;

    /// <summary>
    /// All PFS files in the filesystem structure.
    /// </summary>
    private List<PFSFile> _allFiles;

    /// <summary>
    /// All PFS nodes in the filesystem structure.
    /// </summary>
    private List<PFSNode> _allNodes;

    /// <summary>
    /// The flat path table used for resolving file paths in the PFS filesystem.
    /// </summary>
    private FlatPathTable _fpt;

    /// <summary>
    /// The collision resolver used for handling hash collisions in the PFS filesystem.
    /// </summary>
    private CollisionResolver? _colResolver;

    /// <summary>
    /// The properties for the PFS image being built.
    /// </summary>
    private readonly PFSPropertiesModel _properties;

    /// <summary>
    /// The empty block index, updated when the PFS layout assigns its final location.
    /// </summary>
    private int _emptyBlock = Constants.HEX_4;

    #endregion Private Fields

    #region Private Readonly Fields

    /// <summary>
    /// Stores the final PFS block signature information.
    /// </summary>
    private readonly Stack<PFSBlockSignatureInfoStruct> _finalSignatures = new();

    /// <summary>
    /// Stores PFS block signature information.
    /// </summary>
    private readonly Stack<PFSBlockSignatureInfoStruct> _dataSignatures = new();

    /// <summary>
    /// Optional callback used to report messages.
    /// </summary>
    private readonly Action<string>? _logger;

    #endregion Private Readonly Fields

    #region Constructors

    /// <summary>
    /// Constructs a PFSBuilder with the given properties and logger.
    /// </summary>
    /// <param name="p">Properties for the image to be built</param>
    /// <param name="logger">Function that is called to report realtime PFS build status.</param>
    public PFSBuilder(PFSPropertiesModel p, Action<string>? logger = null)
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
        return _header.TotalBlockCount * _header.BlockSize;
    }

    /// <summary>
    /// Writes the PFS image using a memory mapped file. This allows for parallelization of signing and encrypting.
    /// </summary>
    /// <param name="file">Memory Mapped File</param>
    /// <param name="offset">Zero-Based Starting Offset</param>
    public void WriteImage(MemoryMappedFile file, long offset)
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

        if (_header.Mode.HasFlag(PFS_MODE.Signed))
        {
            Log("Signing in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Crypto.PFSGenSignKey(ekpfs, seed);

            // The data blocks can be signed in parallel, since they don't depend on each other.
            _ = Parallel.ForEach(
                _dataSignatures,

                () => new byte[_properties.BlockSize],

                (sig, status, signatureBuffer) =>
                {
                    long position = sig.Block * signatureBuffer.Length;

                    _ = view.ReadArray(position, signatureBuffer, 0, signatureBuffer.Length);

                    position = sig.Offset;

                    view.WriteArray(position, HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                    view.Write(position + 32, (int)sig.Block);

                    return signatureBuffer;
                },

                // Finalizer
                _ => { }
            );

            // The indirect blocks must be done after, since they rely on data block signatures
            foreach (PFSBlockSignatureInfoStruct sig in _finalSignatures)
            {
                byte[] signatureBuffer = new byte[sig.Size];
                long position = sig.Block * _properties.BlockSize;

                _ = view.ReadArray(position, signatureBuffer, 0, signatureBuffer.Length);

                position = sig.Offset;

                view.WriteArray(position, HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                view.Write(position + 32, (int)sig.Block);
            }
        }

        if (_header.Mode.HasFlag(PFS_MODE.Encrypted))
        {
            Log("Encrypting in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] tweakKey, byte[] dataKey) = Crypto.PFSGenEncKey(ekpfs, seed);

            _ = Parallel.ForEach(

                // generates sector indices for each sector to be encrypted
                XTSSectorGen(),

                // generates thread-local data
                () => Tuple.Create(new XTSBlockTransform(dataKey, tweakKey), new byte[Constants.HEX_1000]),

                // Loop body
                (xtsSector, loopState, localData) =>
                {
                    (XTSBlockTransform transformer, byte[] sectorBuffer) = localData;

                    long sectorOffset = xtsSector * Constants.HEX_1000;

                    _ = view.ReadArray(sectorOffset, sectorBuffer, 0, Constants.HEX_1000);

                    transformer.EncryptSector(sectorBuffer, (ulong)xtsSector);
                    view.WriteArray(sectorOffset, sectorBuffer, 0, Constants.HEX_1000);

                    return localData;
                },

                // Finalizer
                _ => {}
            );
        }
    }

    /// <summary>
    /// Writes the PFS image to the given stream
    /// </summary>
    public void WriteImage(Stream stream)
    {
        WriteData(stream);

        if (_header.Mode.HasFlag(PFS_MODE.Signed))
        {
            Log("Signing...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Crypto.PFSGenSignKey(ekpfs, seed);

            foreach (PFSBlockSignatureInfoStruct sig in _dataSignatures.Concat(_finalSignatures))
            {
                byte[] signatureBuffer = new byte[sig.Size];

                stream.Position = sig.Block * _properties.BlockSize;

                _ = stream.ReadAtLeast(signatureBuffer, signatureBuffer.Length, throwOnEndOfStream: false);

                stream.Position = sig.Offset;

                stream.Write(HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                stream.WriteLE((int)sig.Block);
            }
        }

        if (_header.Mode.HasFlag(PFS_MODE.Encrypted))
        {
            Log("Encrypting...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] tweakKey, byte[] dataKey) = Crypto.PFSGenEncKey(ekpfs, seed);

            XTSBlockTransform transformer = new(dataKey, tweakKey);
            byte[] sectorBuffer = new byte[Constants.HEX_1000];

            foreach (long xtsSector in XTSSectorGen())
            {
                stream.Position = xtsSector * Constants.HEX_1000;

                // Preserve existing output when the final sector is shorter than the buffer.
                _ = stream.ReadAtLeast(sectorBuffer, sectorBuffer.Length, throwOnEndOfStream: false);

                transformer.EncryptSector(sectorBuffer, (ulong)xtsSector);

                stream.Position = xtsSector * Constants.HEX_1000;

                stream.Write(sectorBuffer, 0, Constants.HEX_1000);
            }
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// This gets called by the constructor.
    /// </summary>
    [MemberNotNull(nameof(_header), nameof(_inodes), nameof(_srdEntries), nameof(_srdInode), nameof(_fptInode))]
    [MemberNotNull(nameof(_allDirs), nameof(_allFiles), nameof(_allNodes), nameof(_fpt))]
    private void Setup()
    {
        // TODO: Combine the superroot-specific stuff with the rest of the data block writing.
        // I think this is as simple as adding superroot and flat_path_table to allNodes

        // Insert header digest to be calculated with the rest of the digests
        _finalSignatures.Push(new PFSBlockSignatureInfoStruct(0, 0x380, 0x5A0));

        _header = new PFSHeaderModel
        {
            BlockSize = _properties.BlockSize,

            ReadOnly = 1,

            Mode = (_properties.Sign ? PFS_MODE.Signed: 0)
                | (_properties.Encrypt ? PFS_MODE.Encrypted : 0)
                | PFS_MODE.UnknownFlagAlwaysSet,

            UnknownIndex = 1,

            Seed = _properties.Encrypt || _properties.Sign
                ? _properties.Seed
                : null
        };

        _inodes = [];

        Log("Setting up filesystem structure...");

        _allDirs = _properties.Root.AllChildrenDirs;

        _allFiles =
        [
            .. _properties.Root.AllChildrenFiles.Where(
                f => f.Parent?.Name != Constants.DIRECTORY_SCE_SYS || !PKG.Helpers.EntryNames.NameToID.ContainsKey(
                    f.Name ?? throw new InvalidDataException("A PFS file is missing its name.")
                )
            )
        ];

        _allNodes = [..
            _allDirs.OrderBy(d => d.FullPath()).ToList()
        ];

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

    /// <summary>
    /// Get Cryptographic Material
    /// </summary>
    /// <returns>EKPFS Key And Seed</returns>
    private (byte[] Key, byte[] Seed) GetCryptographicMaterial()
    {
        byte[] key = _properties.EKPFS
            ?? throw new InvalidOperationException("The PFS signing or encryption key is missing.");

        byte[] seed = _header.Seed
            ?? throw new InvalidOperationException("The PFS signing or encryption seed is missing.");

        return (key, seed);
    }

    /// <summary>
    /// Write Data
    /// </summary>
    /// <param name="stream">Stream</param>
    private void WriteData(Stream stream)
    {
        Log("Writing data...");

        _header.WriteToStream(stream);
        WriteInodes(stream);
        WriteSuperRootDirectoryEntries(stream);

        _allNodes.Insert(
            0,
            new PFSFile(_fpt.WriteToStream, Constants.FILE_FLAT_PATH_TABLE, _fpt.Size)
            {
                Inode = _fptInode
            }
        );

        if (_colResolver is not null)
        {
            PFSInodeModel collisionInode = _crInode
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            _allNodes.Insert(
                1,
                new PFSFile(_colResolver.WriteToStream, Constants.FILE_COLLISION_RESOLVER, _colResolver.Size)
                {
                    Inode = collisionInode
                }
            );
        }

        for (int x = 0; x < _allNodes.Count; x++)
        {
            PFSNode f = _allNodes[x];

            stream.Position = f.Inode.StartBlock * _header.BlockSize;

            WriteFSNode(stream, f);
        }
    }

    /// <summary>
    /// Enumerates the sectors that should be encrypted with AES-XTS
    /// </summary>
    /// <returns>Sector indices</returns>
    private IEnumerable<long> XTSSectorGen()
    {
        long totalSectors = (CalculatePFSSize() + 0xFFF) / Constants.HEX_1000;
        long xtsSector = 16;

        while (xtsSector < totalSectors)
        {
            if (xtsSector / Constants.HEX_10 == _emptyBlock)
            {
                xtsSector += 16;
            }

            yield return xtsSector;

            xtsSector += 1;
        }
    }

    /// <summary>
    /// Adds inodes for each dir.
    /// </summary>
    private void AddDirInodes()
    {
        _inodes.Add(_properties.Root.Inode);

        foreach (PFSDirectory dir in _allDirs.OrderBy(x => x.FullPath()))
        {
            PFSDirectory parent = dir.Parent
                ?? throw new InvalidDataException($"The PFS directory '{dir.Name}' has no parent.");

            PFSInodeModel ino = MakeInode(

                inodeMode: INODE_MODE.Dir | PFSInodeModel.RX_ONLY,

                iNodeNumber: (uint)_inodes.Count,

                allocBlockCount: 1,

                sizeUncompressed: 65536,

                inodeFlags: INODE_FLAGS.Readonly,

                hardLinkCount: 2 // 1 link each for its own dirent and its . dirent
            );

            dir.Inode = ino;

            dir.DirectoryEntries.Add(
                new PFSDirectoryEntryModel
                {
                    Name = Constants.DOT,
                    InodeNumber = ino.Number,
                    Type = DIRECTORY_ENTRY_TYPE.Dot
                }
            );

            dir.DirectoryEntries.Add(
                new PFSDirectoryEntryModel
                {
                    Name = Constants.DOT_DOT,
                    InodeNumber = parent.Inode.Number,
                    Type = DIRECTORY_ENTRY_TYPE.DotDot
                }
            );

            PFSDirectoryEntryModel directoryEntry = new()
            {
                Name = dir.Name ?? throw new InvalidDataException("A PFS directory is missing its name."),
                InodeNumber = (uint)_inodes.Count,
                Type = DIRECTORY_ENTRY_TYPE.Directory
            };

            parent.DirectoryEntries.Add(directoryEntry);

            parent.Inode.Nlink++;

            _inodes.Add(ino);
        }
    }

    /// <summary>
    /// Adds an inode and directory entry for each file, assigning it to its parent directory.
    /// </summary>
    /// <exception cref="InvalidDataException">A file has no parent or its name is missing.</exception>
    private void AddFileInodes()
    {
        foreach (PFSFile file in _allFiles.OrderBy(x => x.FullPath()))
        {
            PFSDirectory parent = file.Parent
                ?? throw new InvalidDataException($"The PFS file '{file.Name}' has no parent.");

            PFSInodeModel ino = MakeInode(
                inodeMode: INODE_MODE.File | PFSInodeModel.RX_ONLY,

                sizeUncompressed: file.Size,

                sizeCompressed: file.CompressedSize,

                iNodeNumber: (uint)_inodes.Count,

                allocBlockCount: (uint)DivideRoundUp(file.Size, _header.BlockSize),

                inodeFlags: (_properties.Sign ? 0 : INODE_FLAGS.Readonly)
                    | (file.Compress ? INODE_FLAGS.Compressed : 0)
            );

            file.Inode = ino;

            PFSDirectoryEntryModel directoryEntry = new()
            {
                Name = file.Name ?? throw new InvalidDataException("A PFS file is missing its name."),
                Type = DIRECTORY_ENTRY_TYPE.File,
                InodeNumber = (uint)_inodes.Count
            };

            parent.DirectoryEntries.Add(directoryEntry);
            _inodes.Add(ino);
        }
    }

    /// <summary>
    /// Round Up Size To Block
    /// </summary>
    /// <param name="size">Size</param>
    /// <returns>Long Integer Result</returns>
    private long RoundUpSizeToBlock(long size)
    {
        return DivideRoundUp(size, _header.BlockSize) * _header.BlockSize;
    }

    /// <summary>
    /// Calculates the number of indirect blocks required for the specified size.
    /// </summary>
    /// <remarks>
    /// Accounts for direct blocks, a single indirect block, and any additional double-indirect blocks.
    /// </remarks>
    /// <param name="size">Size In Bytes</param>
    /// <returns>The number of indirect blocks required.</returns>
    private long CalculateIndirectBlocks(long size)
    {
        uint signaturesPerBlock = _header.BlockSize / 36;
        long blocks = DivideRoundUp(size, _header.BlockSize);
        long retVal = 0L;

        if (blocks > 12)
        {
            blocks -= 12;

            retVal++;
        }

        if (blocks > signaturesPerBlock)
        {
            blocks -= signaturesPerBlock;

            retVal += 1 + DivideRoundUp(blocks, signaturesPerBlock);
        }

        return retVal;
    }

    /// <summary>
    /// Converts an inode number to its offset within the file system.
    /// </summary>
    /// <param name="number">Inode Number</param>
    /// <param name="db">Database Index</param>
    /// <returns>The calculated byte offset.</returns>
    private long InodeNumberToOffset(uint number, int db = 0)
    {
        return _header.BlockSize + (Signed32BitInodeModel.SIZE_OF * number) + 0x64 + (36 * db);
    }

    /// <summary>
    /// Calculates the data block layout for the PFS header, inodes, path table, collision resolver, and nodes.
    /// </summary>
    /// <remarks>
    /// Updates the header block count and applies the minimum block requirement.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// The collision resolver is missing or exceeds the supported direct block count.
    /// </exception>
    private void CalculateDataBlockLayout()
    {
        // Include the header block in the total count.
        _header.TotalBlockCount = 1;

        long inodeSize = _properties.Sign
            ? Signed32BitInodeModel.SIZE_OF
            : Unsigned32BitInodeModel.SIZE_OF;

        long inodesPerBlock = _header.BlockSize / inodeSize;

        _header.DiskInodeCount = _inodes.Count;

        _header.DiskInodeBlockCount = DivideRoundUp(_inodes.Count, inodesPerBlock);

        _header.InodeBlockSignature.Blocks = (uint)_header.DiskInodeBlockCount;
        _header.InodeBlockSignature.Size = _header.DiskInodeBlockCount * _header.BlockSize;
        _header.InodeBlockSignature.SizeCompressed = _header.InodeBlockSignature.Size;

        _ = _header.InodeBlockSignature.SetTime(_properties.FileTime);

        _fptInode.Size = _fpt.Size;
        _fptInode.SizeCompressed = _fpt.Size;
        _fptInode.Blocks = (uint)DivideRoundUp(_fpt.Size, _header.BlockSize);

        if (_crInode is not null)
        {
            CollisionResolver collisionResolver = _colResolver
                ?? throw new InvalidOperationException("The collision resolver is missing.");

            _crInode.Size = collisionResolver.Size;
            _crInode.SizeCompressed = collisionResolver.Size;
            _crInode.Blocks = (uint)DivideRoundUp(collisionResolver.Size, _header.BlockSize);
        }

        if (_properties.Sign)
        {
            _header.InodeBlockSignature.Flags = 0;

            for (int i = 0; i < _header.DiskInodeBlockCount; i++)
            {
                _header.InodeBlockSignature.SetDirectBlock(i, 1 + i);
                _finalSignatures.Push(new PFSBlockSignatureInfoStruct(1 + i, 0xB8 + (36 * i)));
            }

            _header.TotalBlockCount += _header.DiskInodeBlockCount;

            _srdInode.SetDirectBlock(0, (int)(_header.DiskInodeBlockCount + 1));

            _finalSignatures.Push(
                new PFSBlockSignatureInfoStruct(_srdInode.StartBlock, InodeNumberToOffset(_srdInode.Number))
            );

            _header.TotalBlockCount += _srdInode.Blocks;

            // Flat path table
            _fptInode.SetDirectBlock(0, _srdInode.StartBlock + 1);

            _finalSignatures.Push(
                new PFSBlockSignatureInfoStruct(_fptInode.StartBlock, InodeNumberToOffset(_fptInode.Number))
            );

            // The flat path table can have multiple blocks, so we need to iterate through the remaining blocks
            // and push their signature information onto the _finalSignatures stack.
            for (int i = 1; i < _fptInode.Blocks && i < 12; i++)
            {
                _fptInode.SetDirectBlock(i, (int)_header.TotalBlockCount++);

                _finalSignatures.Push(
                    new PFSBlockSignatureInfoStruct(
                        _fptInode.StartBlock,
                        InodeNumberToOffset(_fptInode.Number, i)
                    )
                );
            }

            // Add an empty block after the FPT to match the behavior of DATs without a collision resolver.
            _header.TotalBlockCount++;

            if (_crInode is not null)
            {
                if (_crInode.Blocks > 12)
                {
                    throw new InvalidOperationException(
                        "The collision resolver exceeds the supported direct block count."
                    );
                }

                // Add the collision resolver block(s) to the layout and push their signature information onto the
                // _finalSignatures stack.
                for (int i = 0; i < _crInode.Blocks; i++)
                {
                    int block = (int)_header.TotalBlockCount++;

                    _crInode.SetDirectBlock(i, block);

                    _finalSignatures.Push(
                        new PFSBlockSignatureInfoStruct(block, InodeNumberToOffset(_crInode.Number, i))
                    );
                }
            }

            // Note: outer PFS has a block of zeroes that is not encrypted???
            _emptyBlock = (int)_header.TotalBlockCount;

            _header.TotalBlockCount++;

            // Calculate the number of indirect blocks needed for each node and update the total block count accordingly.
            long ibStartBlock = _header.TotalBlockCount;

            _header.TotalBlockCount += _allNodes.Sum(node => CalculateIndirectBlocks(node.Size));

            uint signaturesPerBlock = _header.BlockSize / 36;

            // For each node, initialize its data layout and push the necessary block signature information
            // onto the appropriate stacks.
            foreach (PFSNode node in _allNodes)
            {
                long blocks = InitializeNodeDataLayout(node);

                for (int i = 0; (blocks - i) > 0 && i < 12; i++)
                {
                    _dataSignatures.Push(
                        new PFSBlockSignatureInfoStruct(
                            (int)_header.TotalBlockCount++,
                            InodeNumberToOffset(node.Inode.Number, i)
                        )
                    );
                }

                if (blocks > 12)
                {
                    // More than 12 blocks -> use 1 indirect block
                    // ib[0]
                    _finalSignatures.Push(
                        new PFSBlockSignatureInfoStruct(ibStartBlock, InodeNumberToOffset(node.Inode.Number, 12))
                    );

                    // The indirect block can hold signatures for a limited number of data blocks, so we need to
                    // iterate through the remaining blocks and push their signature information onto the
                    // _dataSignatures stack.
                    for (
                        int i = 12, pointerOffset = 0;
                        (blocks - i) > 0 && i < (12 + signaturesPerBlock);
                        i++, pointerOffset += 36
                    )
                    {
                        // ib[0][i]
                        _dataSignatures.Push(
                            new PFSBlockSignatureInfoStruct(
                                (int)_header.TotalBlockCount++,
                                ibStartBlock * _header.BlockSize + pointerOffset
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
                    _finalSignatures.Push(
                        new PFSBlockSignatureInfoStruct(ibStartBlock, InodeNumberToOffset(node.Inode.Number, 13))
                    );

                    long ib1Block = ibStartBlock;

                    // Iterate through the signatures for the doubly-indirect block and push their signature
                    // information onto the _dataSignatures stack.
                    for (int i = 0; i < signaturesPerBlock && blockSigsDone < blocks; i++)
                    {
                        // ib[1][i] = signature for block of signatures for data blocks
                        _finalSignatures.Push(
                            new PFSBlockSignatureInfoStruct(
                                (int)++ibStartBlock,
                                ib1Block * _header.BlockSize + i * 36
                            )
                        );

                        for (int j = 0; j < signaturesPerBlock && blockSigsDone < blocks; j++, blockSigsDone++)
                        {
                            // ib[1][i][j] = signature for data block
                            _dataSignatures.Push(
                                new PFSBlockSignatureInfoStruct(
                                    (int)_header.TotalBlockCount++,
                                    ibStartBlock * _header.BlockSize + (j * 36)
                                )
                            );
                        }
                    }
                }
            }
        }
        else
        {
            _header.InodeBlockSignature.SetDirectBlock(0, (int)_header.TotalBlockCount++);

            for (int i = 1; i < _header.DiskInodeBlockCount; i++)
            {
                if (i < 12)
                {
                    _header.InodeBlockSignature.SetDirectBlock(i, -1);
                }

                _header.TotalBlockCount++;
            }

            _srdInode.SetDirectBlock(0, (int)_header.TotalBlockCount);

            _header.TotalBlockCount += _srdInode.Blocks;

            // Flat path table
            _fptInode.SetDirectBlock(0, (int)_header.TotalBlockCount++);

            for (int i = 1; i < _fptInode.Blocks && i < 12; i++)
            {
                _fptInode.SetDirectBlock(i, (int)_header.TotalBlockCount++);
            }

            // DATs I've found include an empty block after the FPT if there's no collision resolver
            if (_crInode is null)
            {
                _header.TotalBlockCount++;
            }
            else
            {
                // Collision resolver
                _crInode.SetDirectBlock(0, (int)_header.TotalBlockCount++);

                for (int i = 1; i < _crInode.Blocks && i < 12; i++)
                {
                    _crInode.SetDirectBlock(i, (int)_header.TotalBlockCount++);
                }
            }

            // Calculate length of all dirent blocks
            foreach (PFSNode n in _allNodes)
            {
                long blocks = InitializeNodeDataLayout(n);

                for (int i = 1; i < blocks && i < 12; i++)
                {
                    n.Inode.SetDirectBlock(i, -1);
                }

                _header.TotalBlockCount += blocks;
            }
        }

        // Ensure that the total block count is at least the minimum required by the properties.
        _header.TotalBlockCount = Math.Max(_header.TotalBlockCount, _properties.MinimumBlocks);
    }

    /// <summary>
    /// Initializes a node's starting data block and inode sizes without allocating its remaining blocks.
    /// </summary>
    /// <param name="node">PFS Node</param>
    /// <returns>The number of data blocks required by the node.</returns>
    private long InitializeNodeDataLayout(PFSNode node)
    {
        long blocks = DivideRoundUp(node.Size, _header.BlockSize);

        node.Inode.SetDirectBlock(0, (int)_header.TotalBlockCount);
        node.Inode.Blocks = (uint)blocks;

        node.Inode.Size = node is PFSDirectory
            ? RoundUpSizeToBlock(node.Size)
            : node.Size;

        if (node.Inode.SizeCompressed == 0)
        {
            node.Inode.SizeCompressed = node.Inode.Size;
        }

        return blocks;
    }

    /// <summary>
    /// Creates an inode model configured for the current PFS properties.
    /// </summary>
    /// <param name="inodeMode">Inode Mode</param>
    /// <param name="allocBlockCount">Allocated Block Count</param>
    /// <param name="sizeUncompressed">Uncompressed Size In Bytes</param>
    /// <param name="sizeCompressed">Compressed Size In Bytes</param>
    /// <param name="hardLinkCount">Hard Link Count</param>
    /// <param name="iNodeNumber">Inode Number</param>
    /// <param name="inodeFlags">Inode Flags</param>
    /// <returns>
    /// A signed 32-bit or standard 32-bit inode model with the configured properties and file time.
    /// </returns>
    private PFSInodeModel MakeInode(
        INODE_MODE inodeMode,
        uint allocBlockCount,
        long sizeUncompressed = 0,
        long sizeCompressed = 0,
        ushort hardLinkCount = 1,
        uint iNodeNumber = 0,
        INODE_FLAGS inodeFlags = 0
    )
    {
        PFSInodeModel retVal;

        if (_properties.Sign)
        {
            retVal = new Signed32BitInodeModel()
            {
                Mode = inodeMode,
                Blocks = allocBlockCount,
                Size = sizeUncompressed,
                SizeCompressed = sizeCompressed,
                Nlink = hardLinkCount,
                Number = iNodeNumber,
                Flags = inodeFlags | INODE_FLAGS.Unknown2 | INODE_FLAGS.Unknown3,
            };
        }
        else
        {
            retVal = new Unsigned32BitInodeModel()
            {
                Mode = inodeMode,
                Blocks = allocBlockCount,
                Size = sizeUncompressed,
                SizeCompressed = sizeCompressed,
                Nlink = hardLinkCount,
                Number = iNodeNumber,
                Flags = inodeFlags
            };
        }

        _ = retVal.SetTime(_properties.FileTime);

        return retVal;
    }

    /// <summary>
    /// Creates the root filesystem structure and initializes the associated inodes and directory entries.
    /// </summary>
    /// <remarks>
    /// Adds the flat path table and uroot entries, and removes read-only flags from internal inodes when signing.
    /// </remarks>
    /// <param name="hasCollision">Register Collision Resolver Flag</param>
    /// <exception cref="InvalidOperationException">
    /// The collision resolver inode is missing while collision handling is enabled.
    /// </exception>
    [MemberNotNull(nameof(_srdInode), nameof(_fptInode), nameof(_srdEntries))]
    private void SetupRootStructure(bool hasCollision)
    {
        uint inodeNum = Constants.UINT32_ZERO;

        _srdInode = MakeInode(
            inodeMode: INODE_MODE.Dir | PFSInodeModel.RX_ONLY,
            allocBlockCount: 1,
            sizeUncompressed: 65536,
            sizeCompressed: 65536,
            hardLinkCount: 1,
            iNodeNumber: inodeNum++,
            inodeFlags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
        );

        _inodes.Add(_srdInode);

        _fptInode = MakeInode(
            inodeMode: INODE_MODE.File | PFSInodeModel.RX_ONLY,
            allocBlockCount: 1,
            iNodeNumber: inodeNum++,
            inodeFlags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
        );

        _inodes.Add(_fptInode);

        if (hasCollision)
        {
            _crInode = MakeInode(
                inodeMode: INODE_MODE.File | PFSInodeModel.RX_ONLY,
                allocBlockCount: 1,
                iNodeNumber: inodeNum++,
                inodeFlags: INODE_FLAGS.Internal | INODE_FLAGS.Readonly
            );

            _inodes.Add(_crInode);
        }

        PFSInodeModel rootInode = MakeInode(
            inodeMode: INODE_MODE.Dir | PFSInodeModel.RX_ONLY,
            iNodeNumber: inodeNum++,
            sizeUncompressed: 65536,
            sizeCompressed: 65536,
            allocBlockCount: 1,
            inodeFlags: INODE_FLAGS.Readonly,
            hardLinkCount: 3
        );

        _srdEntries =
        [
            new()
            {
                InodeNumber = _fptInode.Number,
                Name = Constants.FILE_FLAT_PATH_TABLE,
                Type = DIRECTORY_ENTRY_TYPE.File
            },
        ];

        if (hasCollision)
        {
            PFSInodeModel collisionInode = _crInode
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            _srdEntries.Add(
                new PFSDirectoryEntryModel
                {
                    InodeNumber = collisionInode.Number,
                    Name = Constants.FILE_COLLISION_RESOLVER,
                    Type = DIRECTORY_ENTRY_TYPE.File
                }
            );
        }

        _srdEntries.Add(
            new PFSDirectoryEntryModel
            {
                InodeNumber = rootInode.Number,
                Name = Constants.DIRECTORY_UROOT,
                Type = DIRECTORY_ENTRY_TYPE.Directory
            }
        );

        _properties.Root.Name = Constants.DIRECTORY_UROOT;

        _properties.Root.Inode = rootInode;

        _properties.Root.DirectoryEntries =
        [
            new()
            {
                Name = Constants.DOT,
                Type = DIRECTORY_ENTRY_TYPE.Dot,
                InodeNumber = rootInode.Number
            },
            new()
            {
                Name = Constants.DOT_DOT,
                Type = DIRECTORY_ENTRY_TYPE.DotDot,
                InodeNumber = rootInode.Number
            }
        ];

        if (_properties.Sign) // Note: Outer PFS lacks readonly flags
        {
            _srdInode.Flags &= ~INODE_FLAGS.Readonly;
            _fptInode.Flags &= ~INODE_FLAGS.Readonly;
            rootInode.Flags &= ~INODE_FLAGS.Readonly;
        }
    }

    /// <summary>
    /// Writes all the inodes to the image file.
    /// </summary>
    /// <param name="s">Output Stream</param>
    private void WriteInodes(Stream s)
    {
        s.Position = _header.BlockSize;

        foreach (PFSInodeModel di in _inodes)
        {
            di.WriteToStream(s);

            // If the current position is not aligned to the block size, move the position to the next block boundary.
            if (
                s.Position % _header.BlockSize >
                    _header.BlockSize - (
                        _properties.Sign ? Signed32BitInodeModel.SIZE_OF : Unsigned32BitInodeModel.SIZE_OF
                    )
            )
            {
                s.Position += _header.BlockSize - (s.Position % _header.BlockSize);
            }
        }
    }

    /// <summary>
    /// Writes the superroot directory entries to the stream.
    /// </summary>
    /// <remarks>
    /// The stream position is set to the superroot directory-entry offset before each entry is written.
    /// </remarks>
    /// <param name="stream">Stream</param>
    private void WriteSuperRootDirectoryEntries(Stream stream)
    {
        stream.Position = _header.BlockSize * (_header.DiskInodeBlockCount + 1);

        foreach (PFSDirectoryEntryModel d in _srdEntries)
        {
            d.WriteToStream(stream);
        }
    }

    /// <summary>
    /// Writes a file-system node to the specified stream.
    /// </summary>
    /// <remarks>Writes directory entries or file content based on the node type.</remarks>
    /// <param name="s">Stream</param>
    /// <param name="f">File-System Node</param>
    private void WriteFSNode(Stream s, PFSNode f)
    {
        // Write the directory entries if the node is a directory, or write the file content if it's a file.
        if (f is PFSDirectory dir)
        {
            int startBlock = f.Inode.StartBlock;

            foreach (PFSDirectoryEntryModel d in dir.DirectoryEntries)
            {
                d.WriteToStream(s);

                if (s.Position % _header.BlockSize > _header.BlockSize - PFSDirectoryEntryModel.MaxSize)
                {
                    s.Position = ++startBlock * _header.BlockSize;
                }
            }
        }
        else if (f is PFSFile file)
        {
            file.Write(s);
        }
    }

    /// <summary>
    /// Divides a non-negative dividend by a positive divisor, rounding up to the nearest integer.
    /// </summary>
    /// <param name="n">Non-Negative Dividend</param>
    /// <param name="d">Positive Divisor</param>
    /// <returns>The quotient rounded up to the nearest integer.</returns>
    /// <exception cref="DivideByZeroException">The divisor is zero.</exception>
    private static long DivideRoundUp(long n, long d)
    {
        return n / d + (n % d == 0 ? 0 : 1);
    }

    /// <summary>
    /// Sends a message to the configured logger if the logger is available.
    /// </summary>
    /// <param name="msg">Log Message</param>
    private void Log(string msg)
    {
        _logger?.Invoke(msg);
    }

    #endregion Private Methods

}
