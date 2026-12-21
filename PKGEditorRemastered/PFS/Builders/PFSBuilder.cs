using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PFS.Structures;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Contains the Functionality to Construct a PlayStation File System Disk Image
/// </summary>
public class PFSBuilder
{

    #region Private Fields

    /// <summary>
    /// Stores the PFS Header Model
    /// </summary>
    private PFSHeaderModel _header;

    /// <summary>
    /// The PFS Inode Models Managed by the Builder
    /// </summary>
    private List<PFSInodeModel> _inodes;

    /// <summary>
    /// The PFS Superroot Directory
    /// </summary>
    private PFSDirectory _superRoot;

    /// <summary>
    /// The Inode Model for the PFS Super-Root Directory
    /// </summary>
    private PFSInodeModel _srdInode;

    /// <summary>
    /// Stores the PFS Inode Model Used for the Flat Path Table Inode
    /// </summary>
    private PFSInodeModel _fptInode;

    /// <summary>
    /// Stores the Collision Resolver PFS Inode Model
    /// </summary>
    private PFSInodeModel? _crInode;

    /// <summary>
    /// All PFS Directories in the Filesystem Structure
    /// </summary>
    private List<PFSDirectory> _allDirs;

    /// <summary>
    /// All PFS Files in the Filesystem Structure
    /// </summary>
    private List<PFSFile> _allFiles;

    /// <summary>
    /// All PFS Nodes in the Filesystem Structure
    /// </summary>
    private List<PFSNode> _allNodes;

    /// <summary>
    /// The Flat Path Table Used for Resolving File Paths in the PFS Filesystem
    /// </summary>
    private FlatPathTable _fpt;

    /// <summary>
    /// The Collision Resolver Used for Handling Hash Collisions in the PFS Filesystem
    /// </summary>
    private CollisionResolver? _colResolver;

    /// <summary>
    /// The Properties for the PFS Image Being Built
    /// </summary>
    private readonly PFSPropertiesModel _properties;

    /// <summary>
    /// The Empty Block Index, Updated When the PFS Layout Assigns Its Final Location
    /// </summary>
    private int _emptyBlock = Constants.HEX_4;

    #endregion Private Fields

    #region Private Readonly Fields

    /// <summary>
    /// Stores the Final PFS Block Signature Information
    /// </summary>
    private readonly Stack<PFSBlockSignatureInfoStruct> _finalSignatures = new();

    /// <summary>
    /// Stores PFS Block Signature Information
    /// </summary>
    private readonly Stack<PFSBlockSignatureInfoStruct> _dataSignatures = new();

    /// <summary>
    /// Optional Callback Used to Report Messages
    /// </summary>
    private readonly Action<string>? _logger;

    /// <summary>
    /// Token Used to Cancel Image Generation
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// Reports File-Level Image-Writing Progress
    /// </summary>
    private readonly IProgress<(int Completed, int Total, string Message)>? _progress;

    #endregion Private Readonly Fields

    #region Constructors

    /// <summary>
    /// Constructs a PFSBuilder with the Given Properties and Logger
    /// </summary>
    /// <param name="p">Properties for the image to be built</param>
    /// <param name="logger">Function that is called to report realtime PFS build status.</param>
    /// <param name="progress">File-Level Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public PFSBuilder(
        PFSPropertiesModel p,
        Action<string>? logger = null,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = logger;
        _cancellationToken = cancellationToken;
        _progress = progress;

        _properties = p;

        Setup();
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Computes the Final Size of This Image as It Will Be Written to Disk
    /// </summary>
    /// <returns>PFS Image size</returns>
    public long CalculatePFSSize()
    {
        return _header.TotalBlockCount * _header.BlockSize;
    }

    /// <summary>
    /// Writes the PFS Image Using a Memory Mapped File
    /// </summary>
    /// <remarks>
    /// This allows for parallelization of signing and encrypting.
    /// </remarks>
    /// <param name="file">Memory Mapped File</param>
    /// <param name="offset">Zero-Based Starting Offset</param>
    public void WriteImage(MemoryMappedFile file, long offset)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        using (
            MemoryMappedViewStream viewStream = file.CreateViewStream(
                offset,
                CalculatePFSSize(),
                MemoryMappedFileAccess.ReadWrite
            )
        )
        {
            WriteData(viewStream, _cancellationToken);
        }

        using MemoryMappedViewAccessor view = file.CreateViewAccessor(
            offset,
            CalculatePFSSize(),
            MemoryMappedFileAccess.ReadWrite
        );

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Signed))
        {
            Log("Signing in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Utilities.PFSGenSignKey(ekpfs, seed);

            // The data blocks can be signed in parallel, since they don't depend on each other.
            _ = Parallel.ForEach(
                _dataSignatures,
                new ParallelOptions { CancellationToken = _cancellationToken },
                () => new byte[_properties.BlockSize],

                (sig, status, signatureBuffer) =>
                {
                    _cancellationToken.ThrowIfCancellationRequested();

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
                _cancellationToken.ThrowIfCancellationRequested();

                byte[] signatureBuffer = new byte[sig.Size];
                long position = sig.Block * _properties.BlockSize;

                _ = view.ReadArray(position, signatureBuffer, 0, signatureBuffer.Length);

                position = sig.Offset;

                view.WriteArray(position, HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                view.Write(position + 32, (int)sig.Block);
            }
        }

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Encrypted))
        {
            Log("Encrypting in parallel...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] dataKey, byte[] tweakKey) = Utilities.GeneratePFSEncryptionKey(ekpfs, seed);

            _ = Parallel.ForEach(

                // generates sector indices for each sector to be encrypted
                XTSSectorGen(),
                new ParallelOptions { CancellationToken = _cancellationToken },

                // generates thread-local data
                () => Tuple.Create(new XTSBlockTransform(dataKey, tweakKey), new byte[Constants.HEX_1000]),

                // Loop body
                (xtsSector, loopState, localData) =>
                {
                    _cancellationToken.ThrowIfCancellationRequested();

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
    /// Writes the PFS Image to the Given Stream
    /// </summary>
    public void WriteImage(Stream stream, CancellationToken cancellationToken = default)
    {
        using CancellationTokenSource? linkedCancellation = cancellationToken.CanBeCanceled
            && _cancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _cancellationToken)
                : null;

        CancellationToken token = linkedCancellation?.Token
            ?? (cancellationToken.CanBeCanceled ? cancellationToken : _cancellationToken);

        token.ThrowIfCancellationRequested();

        WriteData(stream, token);

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Signed))
        {
            Log("Signing...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            byte[] signKey = Utilities.PFSGenSignKey(ekpfs, seed);

            foreach (PFSBlockSignatureInfoStruct sig in _dataSignatures.Concat(_finalSignatures))
            {
                token.ThrowIfCancellationRequested();

                byte[] signatureBuffer = new byte[sig.Size];

                stream.Position = sig.Block * _properties.BlockSize;

                _ = stream.ReadAtLeast(signatureBuffer, signatureBuffer.Length, throwOnEndOfStream: false);

                stream.Position = sig.Offset;

                stream.Write(HMACSHA256.HashData(signKey, signatureBuffer), 0, 32);
                stream.WriteSignedInt((int)sig.Block, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            }
        }

        if (_header.Mode.HasFlag(PFS_MODE_FLAGS.Encrypted))
        {
            Log("Encrypting...");

            (byte[] ekpfs, byte[] seed) = GetCryptographicMaterial();

            (byte[] dataKey, byte[] tweakKey) = Utilities.GeneratePFSEncryptionKey(ekpfs, seed);

            XTSBlockTransform transformer = new(dataKey, tweakKey);
            byte[] sectorBuffer = new byte[Constants.HEX_1000];

            foreach (long xtsSector in XTSSectorGen())
            {
                token.ThrowIfCancellationRequested();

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
    /// This Gets Called by the Constructor
    /// </summary>
    [MemberNotNull(nameof(_header), nameof(_inodes), nameof(_superRoot), nameof(_srdInode), nameof(_fptInode))]
    [MemberNotNull(nameof(_allDirs), nameof(_allFiles), nameof(_allNodes), nameof(_fpt))]
    private void Setup()
    {
        // Insert header digest to be calculated with the rest of the digests
        _finalSignatures.Push(new PFSBlockSignatureInfoStruct(0, 0x380, 0x5A0));

        _header = new PFSHeaderModel
        {
            BlockSize = _properties.BlockSize,

            ReadOnly = 1,

            Mode = (_properties.Sign ? PFS_MODE_FLAGS.Signed: 0)
                | (_properties.Encrypt ? PFS_MODE_FLAGS.Encrypted : 0)
                | PFS_MODE_FLAGS.CaseInsensitiveFilenames,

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
    private void WriteData(Stream stream, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Log("Writing data...");

        _header.WriteToStream(stream);
        WriteInodes(stream, cancellationToken);

        List<PFSNode> writeNodes =
        [
            _superRoot,

            new PFSFile(_fpt.WriteToStream, Constants.FILE_FLAT_PATH_TABLE, _fpt.Size)
            {
                Inode = _fptInode
            }
        ];

        if (_colResolver is not null)
        {
            PFSInodeModel collisionInode = _crInode
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            writeNodes.Add(
                new PFSFile(_colResolver.WriteToStream, Constants.FILE_COLLISION_RESOLVER, _colResolver.Size)
                {
                    Inode = collisionInode
                }
            );
        }

        writeNodes.AddRange(_allNodes);

        int completedFiles = 0;
        HashSet<PFSNode> trackedFiles = [.. _allFiles];

        foreach (PFSNode f in writeNodes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (f is PFSFile && trackedFiles.Contains(f))
            {
                _progress?.Report(
                    (
                        completedFiles,
                        _allFiles.Count,
                        $"Writing file {completedFiles + 1} of {_allFiles.Count}: {f.FullPath()}"
                    )
                );
            }

            stream.Position = f.Inode.StartBlock * _header.BlockSize;

            WriteFSNode(stream, f, cancellationToken);

            if (f is PFSFile && trackedFiles.Contains(f))
            {
                completedFiles++;

                _progress?.Report(
                        (
                        completedFiles,
                        _allFiles.Count,
                        $"Wrote file {completedFiles} of {_allFiles.Count}: {f.FullPath()}"
                    )
                );
            }
        }
    }

    /// <summary>
    /// Enumerates the Sectors That Should Be Encrypted with AES-XTS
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
    /// Adds Inodes for Each Dir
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

                inodeFlags: INODE_FLAG.Readonly,

                hardLinkCount: 2 // 1 link each for its own dirent and its . dirent
            );

            dir.Inode = ino;

            dir.DirectoryEntries.Add(
                new PFSDirectoryEntryModel
                {
                    Name = Constants.DOT,
                    InodeNumber = ino.Index,
                    Type = DIRECTORY_ENTRY_TYPE.Dot
                }
            );

            dir.DirectoryEntries.Add(
                new PFSDirectoryEntryModel
                {
                    Name = Constants.DOT_DOT,
                    InodeNumber = parent.Inode.Index,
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

            parent.Inode.NumberOfLinks++;

            _inodes.Add(ino);
        }
    }

    /// <summary>
    /// Adds an Inode and Directory Entry for Each File, Assigning It to Its Parent Directory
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

                inodeFlags: (_properties.Sign ? 0 : INODE_FLAG.Readonly)
                    | (file.Compress ? INODE_FLAG.Compressed : 0)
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
    /// Round up Size to Block
    /// </summary>
    /// <param name="size">Size</param>
    /// <returns>Long Integer Result</returns>
    private long RoundUpSizeToBlock(long size)
    {
        return DivideRoundUp(size, _header.BlockSize) * _header.BlockSize;
    }

    /// <summary>
    /// Calculates the Number of Indirect Blocks Required for the Specified Size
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
    /// Converts an Inode Number to Its Offset Within the File System
    /// </summary>
    /// <param name="number">Inode Number</param>
    /// <param name="db">Database Index</param>
    /// <returns>The calculated byte offset.</returns>
    private long InodeNumberToOffset(uint number, int db = 0)
    {
        return _header.BlockSize + (Signed32BitInodeModel.SIGNED_32BIT_INODE_SIZE * number) + 0x64 + (36 * db);
    }

    /// <summary>
    /// Calculates the Data Block Layout for the PFS Header, Inodes, Path Table, Collision Resolver, and Nodes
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
            ? Signed32BitInodeModel.SIGNED_32BIT_INODE_SIZE
            : Unsigned32BitInodeModel.UNSIGNED_32BIT_INODE_SIZE;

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
            _header.InodeBlockSignature.Flag = 0;

            for (int i = 0; i < _header.DiskInodeBlockCount; i++)
            {
                _header.InodeBlockSignature.SetDirectBlock(i, 1 + i);
                _finalSignatures.Push(new PFSBlockSignatureInfoStruct(1 + i, 0xB8 + (36 * i)));
            }

            _header.TotalBlockCount += _header.DiskInodeBlockCount;

            _srdInode.SetDirectBlock(0, (int)(_header.DiskInodeBlockCount + 1));

            _finalSignatures.Push(
                new PFSBlockSignatureInfoStruct(_srdInode.StartBlock, InodeNumberToOffset(_srdInode.Index))
            );

            _header.TotalBlockCount += _srdInode.Blocks;

            // Flat path table
            _fptInode.SetDirectBlock(0, _srdInode.StartBlock + 1);

            _finalSignatures.Push(
                new PFSBlockSignatureInfoStruct(_fptInode.StartBlock, InodeNumberToOffset(_fptInode.Index))
            );

            // The flat path table can have multiple blocks, so we need to iterate through the remaining blocks
            // and push their signature information onto the _finalSignatures stack.
            for (int i = 1; i < _fptInode.Blocks && i < 12; i++)
            {
                _fptInode.SetDirectBlock(i, (int)_header.TotalBlockCount++);

                _finalSignatures.Push(
                    new PFSBlockSignatureInfoStruct(
                        _fptInode.StartBlock,
                        InodeNumberToOffset(_fptInode.Index, i)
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
                        new PFSBlockSignatureInfoStruct(block, InodeNumberToOffset(_crInode.Index, i))
                    );
                }
            }

            // Note: outer PFS has a block of zeroes that is not encrypted???
            _emptyBlock = (int)_header.TotalBlockCount;

            _header.TotalBlockCount++;

            // Calculate the number of indirect blocks needed for each node and update the total block
            // count accordingly.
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
                            InodeNumberToOffset(node.Inode.Index, i)
                        )
                    );
                }

                if (blocks > 12)
                {
                    // More than 12 blocks -> use 1 indirect block
                    // ib[0]
                    _finalSignatures.Push(
                        new PFSBlockSignatureInfoStruct(ibStartBlock, InodeNumberToOffset(node.Inode.Index, 12))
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
                        new PFSBlockSignatureInfoStruct(ibStartBlock, InodeNumberToOffset(node.Inode.Index, 13))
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
    /// Initializes a Node's Starting Data Block and Inode Sizes Without Allocating Its Remaining Blocks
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
    /// Creates an Inode Model Configured for the Current PFS Properties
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
        INODE_FLAG inodeFlags = 0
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
                NumberOfLinks = hardLinkCount,
                Index = iNodeNumber,
                Flag = inodeFlags | INODE_FLAG.Unknown2 | INODE_FLAG.Unknown3,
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
                NumberOfLinks = hardLinkCount,
                Index = iNodeNumber,
                Flag = inodeFlags
            };
        }

        _ = retVal.SetTime(_properties.FileTime);

        return retVal;
    }

    /// <summary>
    /// Creates the Root Filesystem Structure and Initializes the Associated Inodes and Directory Entries
    /// </summary>
    /// <remarks>
    /// Adds the flat path table and uroot entries, and removes read-only flags from internal inodes when signing.
    /// </remarks>
    /// <param name="hasCollision">Register Collision Resolver Flag</param>
    /// <exception cref="InvalidOperationException">
    /// The collision resolver inode is missing while collision handling is enabled.
    /// </exception>
    [MemberNotNull(nameof(_srdInode), nameof(_fptInode), nameof(_superRoot))]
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
            inodeFlags: INODE_FLAG.Internal | INODE_FLAG.Readonly
        );

        _inodes.Add(_srdInode);

        _fptInode = MakeInode(
            inodeMode: INODE_MODE.File | PFSInodeModel.RX_ONLY,
            allocBlockCount: 1,
            iNodeNumber: inodeNum++,
            inodeFlags: INODE_FLAG.Internal | INODE_FLAG.Readonly
        );

        _inodes.Add(_fptInode);

        if (hasCollision)
        {
            _crInode = MakeInode(
                inodeMode: INODE_MODE.File | PFSInodeModel.RX_ONLY,
                allocBlockCount: 1,
                iNodeNumber: inodeNum++,
                inodeFlags: INODE_FLAG.Internal | INODE_FLAG.Readonly
            );

            _inodes.Add(_crInode);
        }

        PFSInodeModel rootInode = MakeInode(
            inodeMode: INODE_MODE.Dir | PFSInodeModel.RX_ONLY,
            iNodeNumber: inodeNum++,
            sizeUncompressed: 65536,
            sizeCompressed: 65536,
            allocBlockCount: 1,
            inodeFlags: INODE_FLAG.Readonly,
            hardLinkCount: 3
        );

        _superRoot = new PFSDirectory
        {
            Inode = _srdInode,

            DirectoryEntries =
            [
                new()
                {
                    InodeNumber = _fptInode.Index,
                    Name = Constants.FILE_FLAT_PATH_TABLE,
                    Type = DIRECTORY_ENTRY_TYPE.File
                }
            ]
        };

        if (hasCollision)
        {
            PFSInodeModel collisionInode = _crInode
                ?? throw new InvalidOperationException("The collision resolver inode is missing.");

            _superRoot.DirectoryEntries.Add(
                new PFSDirectoryEntryModel
                {
                    InodeNumber = collisionInode.Index,
                    Name = Constants.FILE_COLLISION_RESOLVER,
                    Type = DIRECTORY_ENTRY_TYPE.File
                }
            );
        }

        _superRoot.DirectoryEntries.Add(
            new PFSDirectoryEntryModel
            {
                InodeNumber = rootInode.Index,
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
                InodeNumber = rootInode.Index
            },
            new()
            {
                Name = Constants.DOT_DOT,
                Type = DIRECTORY_ENTRY_TYPE.DotDot,
                InodeNumber = rootInode.Index
            }
        ];

        if (_properties.Sign) // Note: Outer PFS lacks readonly flags
        {
            _srdInode.Flag &= ~INODE_FLAG.Readonly;
            _fptInode.Flag &= ~INODE_FLAG.Readonly;
            rootInode.Flag &= ~INODE_FLAG.Readonly;
        }
    }

    /// <summary>
    /// Writes All the Inodes to the Image File
    /// </summary>
    /// <param name="s">Output Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private void WriteInodes(Stream s, CancellationToken cancellationToken)
    {
        s.Position = _header.BlockSize;

        foreach (PFSInodeModel di in _inodes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            di.WriteToStream(s);

            // If the current position is not aligned to the block size, move the position to the next block boundary.
            if (
                s.Position % _header.BlockSize > _header.BlockSize - (
                    _properties.Sign ? Signed32BitInodeModel.SIGNED_32BIT_INODE_SIZE : Unsigned32BitInodeModel.UNSIGNED_32BIT_INODE_SIZE
                )
            )
            {
                s.Position += _header.BlockSize - (s.Position % _header.BlockSize);
            }
        }
    }

    /// <summary>
    /// Writes a File-System Node to the Specified Stream
    /// </summary>
    /// <remarks>Writes directory entries or file content based on the node type.</remarks>
    /// <param name="s">Stream</param>
    /// <param name="f">File-System Node</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private void WriteFSNode(Stream s, PFSNode f, CancellationToken cancellationToken)
    {
        // Write the directory entries if the node is a directory, or write the file content if it's a file.
        if (f is PFSDirectory dir)
        {
            int startBlock = f.Inode.StartBlock;

            foreach (PFSDirectoryEntryModel d in dir.DirectoryEntries)
            {
                cancellationToken.ThrowIfCancellationRequested();

                d.WriteToStream(s);

                if (s.Position % _header.BlockSize > _header.BlockSize - PFSDirectoryEntryModel.MaxSize)
                {
                    s.Position = ++startBlock * _header.BlockSize;
                }
            }
        }
        else if (f is PFSFile file)
        {
            file.WriteToStream(s, cancellationToken);
        }
    }

    /// <summary>
    /// Divides a Non-Negative Dividend by a Positive Divisor, Rounding up to the Nearest Integer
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
    /// Sends a Message to the Configured Logger If the Logger Is Available
    /// </summary>
    /// <param name="msg">Log Message</param>
    private void Log(string msg)
    {
        _logger?.Invoke(msg);
    }

    #endregion Private Methods

}
