using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Builders;
using PKGEditorRemastered.PKG.Entries;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.RIF;
using PKGEditorRemastered.RIF.Models;
using PKGEditorRemastered.SFO;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// PKG Builder
/// </summary>
public class PKGBuilder
{

    #region Fields

    /// <summary>
    /// Project
    /// </summary>
    private readonly PKGPropertiesModel _project;

    /// <summary>
    /// EKPFS
    /// </summary>
    private readonly byte[] _ekpfs;

    /// <summary>
    /// Logger
    /// </summary>
    private Action<string> _logger = Console.WriteLine;

    /// <summary>
    /// Inner PFS
    /// </summary>
    private PFSBuilder? _innerPfs;

    /// <summary>
    /// Outer PFS
    /// </summary>
    private PFSBuilder? _outerPfs;

    /// <summary>
    /// PKG
    /// </summary>
    private PKG? _pkg;

    /// <summary>
    /// Token Used to Cancel Package Generation
    /// </summary>
    private CancellationToken _cancellationToken;

    /// <summary>
    /// Reports File-Level Image-Writing Progress
    /// </summary>
    private IProgress<(int Completed, int Total, string Message)>? _progress;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// PKG Builder
    /// </summary>
    /// <param name="proj">Proj</param>
    public PKGBuilder(PKGPropertiesModel proj)
    {
        _project = proj;
        _ekpfs = Utilities.ComputeKeys(_project.ContentID, _project.Passcode, 1);
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes Your PKG to the Given File
    /// </summary>
    /// <param name="filename">Output Filename</param>
    /// <param name="logger">Optional Logger Callback</param>
    /// <param name="progress">File-Level Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>Completed PKG Structure</returns>
    public PKG Write(
        string filename,
        Action<string>? logger = null,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = logger ?? Console.WriteLine;
        _cancellationToken = cancellationToken;
        _progress = progress;
        _cancellationToken.ThrowIfCancellationRequested();

        InitPKG();

        long totalSize = (long)(_pkg.Header.BodyOffset + _pkg.Header.BodySize + _pkg.Header.PFS_image_size);

        _cancellationToken.ThrowIfCancellationRequested();

        using MemoryMappedFile pkgFile = MemoryMappedFile.CreateFromFile(
            filename,
            FileMode.Create,
            mapName: null,
            totalSize
        );

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            PFSBuilder outerPfs = _outerPfs
                ?? throw new InvalidOperationException("The outer PFS image was not initialized.");

            outerPfs.WriteImage(pkgFile, (long)_pkg.Header.PFS_image_offset);

            if (_pkg.Header.ContentType == CONTENT_TYPE.GD)
            {
                _logger("Calculating PlayGo digests in parallel...");
                CalcPlaygoDigests(_pkg, pkgFile, _cancellationToken);
            }
        }

        using (MemoryMappedViewStream pkgStream = pkgFile.CreateViewStream(
            0,
            totalSize,
            MemoryMappedFileAccess.ReadWrite
        ))
        {
            FinishPKG(pkgStream);
        }

        _cancellationToken.ThrowIfCancellationRequested();

        return _pkg;
    }

    /// <summary>
    /// Writes Your PKG to the Given Stream
    /// </summary>
    /// <remarks>
    /// Assumes exclusive use of the stream (writes are absolute, relative to 0)
    /// </remarks>
    /// <param name="s">Output PKG Stream</param>
    /// <param name="logger">Optional Logger Callback</param>
    /// <param name="progress">File-Level Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>Completed PKG Structure</returns>
    public PKG Write(
        Stream s,
        Action<string>? logger = null,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = logger ?? Console.WriteLine;
        _cancellationToken = cancellationToken;
        _progress = progress;
        _cancellationToken.ThrowIfCancellationRequested();

        s.SetLength(0);
        InitPKG();
        s.SetLength((long)(_pkg.Header.BodyOffset + _pkg.Header.BodySize + _pkg.Header.PFS_image_size));

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            PFSBuilder outerPfs = _outerPfs
                ?? throw new InvalidOperationException("The outer PFS image was not initialized.");

            s.Position = (long)_pkg.Header.PFS_image_offset;

            outerPfs.WriteImage(new OffsetStream(s, (long)_pkg.Header.PFS_image_offset), cancellationToken);

            if (_pkg.Header.ContentType == CONTENT_TYPE.GD)
            {
                _logger("Calculating PlayGo digests...");
                CalcPlaygoDigests(_pkg, s, _cancellationToken);
            }
        }

        FinishPKG(s);
        _cancellationToken.ThrowIfCancellationRequested();

        return _pkg;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Sets up the PKG Header, Body, and PFS Images
    /// </summary>
    [MemberNotNull(nameof(_pkg))]
    private void InitPKG()
    {
        if (_project.VolumeType == VOLUME_TYPE.PKGPS4ACNoData)
        {
            _logger("Preparing PKG header and body...");
            BuildPKG(0);
        }
        else
        {
            // Write PFS first, to get stream length
            _logger("Preparing inner PFS...");

            _innerPfs = new PFSBuilder(
                PFS.Models.PFSPropertiesModel.MakeInnerPFSProps(_project),
                x => _logger($" [innerpfs] {x}"),
                _progress,
                _cancellationToken
            );

            _logger("Preparing outer PFS...");

            _outerPfs = new PFSBuilder(
                PFS.Models.PFSPropertiesModel.MakeOuterPFSProps(_project, _innerPfs, _ekpfs),
                x => _logger($" [outerpfs] {x}"),
                _progress,
                _cancellationToken
            );

            _logger("Preparing PKG header and body...");
            BuildPKG(_outerPfs.CalculatePFSSize());
        }
    }

    /// <summary>
    /// Computes the Final Digests and Writes Them to the PKG
    /// </summary>
    /// <param name="pkgStream">PKG file stream</param>
    private void FinishPKG(Stream pkgStream)
    {
        if (_pkg is null)
        {
            throw new InvalidOperationException("The package was not initialized.");
        }

        _cancellationToken.ThrowIfCancellationRequested();

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            _logger("Calculating SHA256 of finished outer PFS...");

            // Set PFS Image 1st block and full SHA256 hashes (mount image)
            _pkg.Header.PFS_signed_digest = ComputeSHA256(
                pkgStream,
                (long)_pkg.Header.PFS_image_offset,
                Constants.HEX_10000,
                _cancellationToken
            );

            _pkg.Header.PFS_image_digest = ComputeSHA256(
                pkgStream,
                (long)_pkg.Header.PFS_image_offset,
                (long)_pkg.Header.PFS_image_size,
                _cancellationToken
            );
        }

        GeneralDigestsEntry generalDigests = _pkg.GeneralDigests
            ?? throw new InvalidOperationException("The general digest entry was not initialized.");

        foreach (KeyValuePair<GENERAL_DIGEST, byte[]> digest in _pkg.CalcGeneralDigests())
        {
            _cancellationToken.ThrowIfCancellationRequested();
            generalDigests.Set(digest.Key, digest.Value);
        }

        // Write body now because it will make calculating hashes easier.
        _cancellationToken.ThrowIfCancellationRequested();
        PKGWriter writer = new(pkgStream);

        writer.WriteBody(_pkg, _project.ContentID, _project.Passcode, _progress, _cancellationToken);

        CalcBodyDigests(_pkg, pkgStream, _cancellationToken);

        // Now write header
        pkgStream.Position = 0;

        writer.WriteHeader(_pkg.Header);

        // Final PKG digest and signature
        _pkg.HeaderDigest = Utilities.ComputeSHA256Hash(pkgStream, 0, 0xFE0);

        pkgStream.Position = 0xFE0;

        pkgStream.Write(_pkg.HeaderDigest, 0, _pkg.HeaderDigest.Length);

        byte[] headerSHA256 = Utilities.ComputeSHA256Hash(pkgStream, 0, Constants.HEX_1000);

        pkgStream.Position = Constants.HEX_1000;

        pkgStream.Write(_pkg.HeaderSignature = Utilities.GenerateRSA2048EncryptKey(Keys.PKGSignKey, headerSHA256), 0, 256);
    }

    /// <summary>
    /// Computes a SHA256 Digest While Checking for Cancellation Between Input Chunks
    /// </summary>
    /// <param name="stream">Input Stream</param>
    /// <param name="start">Start Offset</param>
    /// <param name="length">Input Length</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>SHA256 Digest</returns>
    private static byte[] ComputeSHA256(
        Stream stream,
        long start,
        long length,
        CancellationToken cancellationToken
    )
    {
        using SubStream input = new(stream, start, length);
        using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        byte[] buffer = new byte[Constants.HEX_10000];
        int bytesRead;

        while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            hash.AppendData(buffer, 0, bytesRead);
        }

        cancellationToken.ThrowIfCancellationRequested();

        return hash.GetHashAndReset();
    }

    /// <summary>
    /// Calculates and Writes the Digests for the Body (Entries / SC Filesystem)
    /// </summary>
    /// <param name="pkg"></param>
    /// <param name="s"></param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CalcBodyDigests(PKG pkg, Stream s, CancellationToken cancellationToken)
    {
        // Entry digests
        GenericEntry digests = pkg.Digests ?? throw new InvalidDataException("The package is missing its digest table.");

        byte[] digestData = digests.FileData
            ?? throw new InvalidOperationException("The PKG digest table has no data.");

        uint digestsOffset = pkg.Metas.Metas.First(m => m.ID == ENTRY_ID.Digests).DataOffset;

        for (int i = 1; i < pkg.Metas.Metas.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            MetaEntryModel meta = pkg.Metas.Metas[i];
            byte[] hash = ComputeSHA256(s, meta.DataOffset, meta.DataSize, cancellationToken);

            Buffer.BlockCopy(hash, 0, digestData, 32 * i, 32);

            s.Position = digestsOffset + 32 * i;

            s.Write(hash, 0, 32);
        }

        // Body Digest: SHA256 hash of entire body segment
        pkg.Header.BodyDigest = ComputeSHA256(
            s,
            (long)pkg.Header.BodyOffset,
            (long)pkg.Header.BodySize,
            cancellationToken
        );

        // Digest table hash: SHA256 hash of digest table
        pkg.Header.DigestTableHash = SHA256.HashData(digestData);

        using MemoryStream ms = new();

        // SC Entries Hash 1: Hash of 5 SC entries
        KeysEntry entryKeys = pkg.EntryKeys ?? throw new InvalidDataException("The package is missing entry keys.");
        GenericEntry imageKey = pkg.ImageKey ?? throw new InvalidDataException("The package is missing its image key.");

        GeneralDigestsEntry generalDigests = pkg.GeneralDigests
            ?? throw new InvalidDataException("The package is missing general digests.");

        foreach (Entry entry in new Entry[] { entryKeys, imageKey, generalDigests, pkg.Metas, digests })
        {
            cancellationToken.ThrowIfCancellationRequested();
            new SubStream(s, entry.Metadata.DataOffset, entry.Metadata.DataSize).CopyTo(ms);
        }

        pkg.Header.SCEntries1Hash = Utilities.ComputeSHA256Hash(ms);

        if (ms.Length != pkg.Header.MainEntDataSize)
        {
            throw new Exception("main_ent_data_size did not match SC entries 1 size. Report this bug.");
        }

        // SC Entries Hash 2: Hash of 4 SC entries
        ms.SetLength(0);

        foreach (Entry entry in new Entry[] { entryKeys, imageKey, generalDigests, pkg.Metas })
        {
            cancellationToken.ThrowIfCancellationRequested();

            long size = entry.Metadata.DataSize;

            if (entry.ID == ENTRY_ID.Metas)
            {
                size = pkg.Header.SCEntryCount * 0x20;
            }

            new SubStream(s, entry.Metadata.DataOffset, size).CopyTo(ms);
        }

        pkg.Header.SCEntries2Hash = Utilities.ComputeSHA256Hash(ms);
    }

    /// <summary>
    /// Calc Playgo Digests
    /// </summary>
    /// <param name="pkg">PKG</param>
    /// <param name="s">S</param>
    private static void CalcPlaygoDigests(PKG pkg, Stream s, CancellationToken cancellationToken)
    {
        const int CHUNK_SIZE = Constants.HEX_10000;

        byte[] fileData = pkg.ChunkSha?.FileData
            ?? throw new InvalidOperationException("The PlayGo chunk hash table has no data.");

        for (long i = (long)pkg.Header.PFS_image_offset / CHUNK_SIZE; i < s.Length / CHUNK_SIZE; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Buffer.BlockCopy(
                ComputeSHA256(s, i * CHUNK_SIZE, CHUNK_SIZE, cancellationToken),
                0,
                fileData,
                (int)i * 4,
                4
            );
        }
    }

    /// <summary>
    /// Calc Playgo Digests
    /// </summary>
    /// <param name="pkg">PKG</param>
    /// <param name="file">File</param>
    private static void CalcPlaygoDigests(PKG pkg, MemoryMappedFile file, CancellationToken cancellationToken)
    {
        const int CHUNK_SIZE = Constants.HEX_10000;
        int totalChunks = (int)(pkg.Header.PFS_image_size / CHUNK_SIZE);
        int chunkOffset = (int)(pkg.Header.PFS_image_offset / CHUNK_SIZE);

        byte[] fileData = pkg.ChunkSha?.FileData
            ?? throw new InvalidOperationException("The PlayGo chunk hash table has no data.");

        using MemoryMappedViewAccessor view = file.CreateViewAccessor(
            0,
            (long)pkg.Header.PackageSize,
            MemoryMappedFileAccess.Read
        );

        _ = Parallel.ForEach(
            Enumerable.Range(chunkOffset, totalChunks),
            new ParallelOptions { CancellationToken = cancellationToken },
            () => Tuple.Create(SHA256.Create(), new byte[CHUNK_SIZE]),
            (chunk, loopState, local) =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    (SHA256 sha, byte[] buffer) = local;

                    _ = view.ReadArray((long)chunk * CHUNK_SIZE, buffer, 0, CHUNK_SIZE);
                    Buffer.BlockCopy(sha.ComputeHash(buffer), 0, fileData, chunk * 4, 4);

                    return local;
                },
            buffer => buffer.Item1.Dispose()
        );
    }

    /// <summary>
    /// Align
    /// </summary>
    /// <param name="value">Value</param>
    /// <param name="align">Align</param>
    /// <returns>Ulong</returns>
    private static ulong Align(ulong value, ulong align)
    {
        ulong remainder = value % align;

        if (remainder != 0)
        {
            value += align - remainder;
        }

        return value;
    }

    /// <summary>
    /// Align
    /// </summary>
    /// <param name="value">Value</param>
    /// <param name="align">Align</param>
    /// <returns>Long Integer Result</returns>
    private static long Align(long value, long align)
    {
        long remainder = value % align;

        if (remainder != 0)
        {
            value += align - remainder;
        }

        return value;
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Creates the PKG Object
    /// </summary>
    /// <remarks>
    /// Initializes the header and body.
    /// </remarks>
    [MemberNotNull(nameof(_pkg))]
    public void BuildPKG(long pfsSize)
    {
        _pkg = new PKG
        {
            HeaderDigest = new byte[32],
            HeaderSignature = new byte[0x100],
            Metas = new MetasEntry()
        };

        VOLUME_TYPE volumeType = _project.VolumeType;

        _pkg.Header = new HeaderModel
        {
            CNTMagic = "\u007fCNT",
            Flags = PKG_FLAGS.Unknown,
            Unk0x08 = 0,
            Unk0x0C = 0xF,
            EntryCount = 6,
            SCEntryCount = 6,
            EntryCount2 = 6,
            EntryTableOffset = 0x2A80,
            MainEntDataSize = 0xD00,
            BodyOffset = 0x2000,
            BodySize = 0x7E000,
            ContentID = _project.ContentID,
            DRMType = DRM_TYPE.PS4,
            ContentType = VolTypeToContentType(volumeType),
            ContentFlags = CONTENT_FLAGS.UnkX8000000 | VolTypeToContentFlags(volumeType),

            // TODO
            PromoteSize = 0,
            VersionDate = 0x20161020,
            VersionHash = 0x1738551,
            Unk0x88 = 0,
            Unk0x8C = 0,
            Unk0x90 = 0,
            Unk0x94 = 0,
            IROTag = IRO_TAG.None,
            EKCVersion = 1,
            SCEntries1Hash = new byte[32],
            SCEntries2Hash = new byte[32],
            DigestTableHash = new byte[32],
            BodyDigest = new byte[32],
            Unk0x400 = 1
        };

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            _pkg.Header.PFS_image_count = 1;

            _pkg.Header.PFS_flags = 0x80000000000003CC;

            _pkg.Header.PFS_image_offset = 0x80000;

            _pkg.Header.PFS_image_size = (ulong)pfsSize;

            _pkg.Header.MountImageOffset = 0;

            _pkg.Header.MountImageSize = 0;

            _pkg.Header.PackageSize = (ulong)(0x80000 + pfsSize);

            _pkg.Header.PFS_signed_size = Constants.HEX_10000;

            _pkg.Header.PFS_cache_size = 0xD0000;

            _pkg.Header.PFS_image_digest = new byte[32];

            _pkg.Header.PFS_signed_digest = new byte[32];

            _pkg.Header.PFS_split_size_nth_0 = 0;

            _pkg.Header.PFS_split_size_nth_1 = 0;
        }

        _pkg.EntryKeys = new KeysEntry(
            _project.ContentID,
            _project.Passcode
        );

        byte[] imageKeyModulus = RSAKeysetFakePKG.Parameters.Modulus
            ?? throw new InvalidOperationException("The image-key RSA modulus is missing.");

        _pkg.ImageKey = new GenericEntry(ENTRY_ID.ImageKey)
        {
            FileData = Utilities.GenerateRSA2048EncryptKey(imageKeyModulus, _ekpfs)
        };

        _pkg.GeneralDigests = new GeneralDigestsEntry();

        _pkg.Digests = new GenericEntry(ENTRY_ID.Digests);

        _pkg.EntryNames = new NameTableEntry();

        _pkg.LicenseDat = GenLicense();

        _pkg.LicenseInfo = new GenericEntry(ENTRY_ID.LicenseInfo) { FileData = GenLicenseInfo() };

        PFSFile paramSfoFile = _project.RootDirectory.GetPFSFile($"{Constants.DIRECTORY_SCE_SYS}/param.sfo")
            ?? throw new Exception("Missing param.sfo!");

        using (MemoryStream paramSFO = new())
        {
            paramSfoFile.Write(paramSFO);

            paramSFO.Position = 0;

            ParamSFO sfo = ParamSFO.FromStream(paramSFO);

            _pkg.ParamSFO = new SFOEntry(sfo);

            string date = string.Empty;
            string time = string.Empty;

            if (_project.CreationDate == default)
            {
                date = "c_date=" + DateTime.UtcNow.ToString("yyyyMMdd");

                if (_project.UseCreationTime)
                {
                    time = ",c_time=" + DateTime.UtcNow.ToString("HHmmss");
                }
            }
            else
            {
                date = "c_date=" + _project.CreationDate.ToString("yyyyMMdd");

                if (_project.UseCreationTime)
                {
                    time = ",c_time=" + _project.CreationDate.ToString("HHmmss");
                }
            }

            string sizeInfo = _pkg.Header.ContentType != CONTENT_TYPE.AL
                ? $",img0_l0_size={(_pkg.Header.PackageSize + 0xFFFFF) / (1024 * 1024)}"
                    + ",img0_l1_size=0"
                    + ",img0_sc_ksize=512"
                    + ",img0_pc_ksize=832"
                : string.Empty;

            sfo["PUBTOOLINFO"] = new SFO.Models.UTF8ValueModel("PUBTOOLINFO", date + time + sizeInfo, 0x200);

            sfo["PUBTOOLVER"] = new SFO.Models.IntegerValueModel("PUBTOOLVER", 0x02890000);
        }

        _pkg.PsReservedDat = new GenericEntry(ENTRY_ID.PSReservedDAT) { FileData = new byte[0x2000] };

        _pkg.Entries =
        [
            _pkg.EntryKeys,
            _pkg.ImageKey,
            _pkg.GeneralDigests,
            _pkg.Metas,
            _pkg.Digests,
            _pkg.EntryNames
        ];

        if (_pkg.Header.ContentType == CONTENT_TYPE.GD)
        {
            _pkg.ChunkDat = PlayGo.ChunkDat.FromProject(_project.ContentID);
            _pkg.ChunkSha = new GenericEntry(ENTRY_ID.PlayGoChunkSHA, ENTRY_ID.PlayGoChunkSHA.GetDescription());

            _pkg.ChunkXml = new GenericEntry(ENTRY_ID.PlayGoManifestXML, ENTRY_ID.PlayGoManifestXML.GetDescription())
            {
                FileData = PlayGo.Models.ManifestModel.Default
            };

            // Add playgo entries for GD PKGs
            _pkg.Entries.AddRange(
                [
                    _pkg.ChunkDat,
                    _pkg.ChunkSha,
                    _pkg.ChunkXml
                ]
            );
        }

        _pkg.Entries.AddRange(
            [
                _pkg.LicenseDat,
                _pkg.LicenseInfo,
                _pkg.ParamSFO,
                _pkg.PsReservedDat
            ]
        );

        foreach (
            PFSFile file in _project.RootDirectory.Dirs
                .First(f => f.Name == Constants.DIRECTORY_SCE_SYS)
                .Files
                .Where(f =>
                    EntryNames.NameToID.ContainsKey(
                        f.Name ?? throw new InvalidDataException("A PFS file is missing its name.")
                    )
                )
        )
        {
            string name = file.Name ?? throw new InvalidDataException("A PFS file is missing its name.");

            if (name == "param.sfo")
            {
                continue;
            }

            FileEntry entry = new(EntryNames.NameToID[name], file.Write, (uint)file.Size);

            _pkg.Entries.Add(entry);
        }

        _pkg.Digests.FileData = new byte[_pkg.Entries.Count * PKG.HASH_SIZE];

        // 1st pass: set names
        foreach (Entry entry in _pkg.Entries.OrderBy(e => e.Name))
        {
            _ = _pkg.EntryNames.GetOffset(entry.Name);
        }

        // 2nd pass: set sizes, offsets in meta table
        ulong dataOffset = _pkg.Header.BodyOffset;

        Dictionary<ENTRY_ID, uint> flagMap = new()
        {
            { ENTRY_ID.Digests, 0x40000000 },
            { ENTRY_ID.EntryKeys, 0x60000000 },
            { ENTRY_ID.ImageKey, 0xE0000000 },
            { ENTRY_ID.GeneralDigests, 0x60000000 },
            { ENTRY_ID.Metas, 0x60000000 },
            { ENTRY_ID.EntryNames, 0x40000000 },
            { ENTRY_ID.LicenseDAT, Constants.HEX_80000000 },
            { ENTRY_ID.LicenseInfo, Constants.HEX_80000000 },
        };

        Dictionary<ENTRY_ID, uint> keyMap = new()
        {
            { ENTRY_ID.ImageKey, 3u << 12 },
            { ENTRY_ID.LicenseDAT, 3u << 12 },
            { ENTRY_ID.LicenseInfo, 2u << 12 },
        };

        foreach (Entry entry in _pkg.Entries)
        {
            MetaEntryModel e = new()
            {
                ID = entry.ID,
                NameTableOffset = _pkg.EntryNames.GetOffset(entry.Name),
                DataOffset = (uint)dataOffset,
                DataSize = entry.Length,
                Flags1 = flagMap.GetValueOrDefault(entry.ID),
                Flags2 = keyMap.GetValueOrDefault(entry.ID)
            };

            _pkg.Metas.Metas.Add(e);

            if (entry == _pkg.Metas)
            {
                e.DataSize = (uint)_pkg.Entries.Count * 32;
            }

            if (entry == _pkg.ChunkSha)
            {
                // Estimate size of PKG without the ChunkSHA
                long pkgSize = Align(
                    (long)_pkg.Header.BodyOffset + _pkg.Entries.Sum(x => Align(x.Length, 16)),
                    0x80000
                ) + pfsSize;

                // Add the size of the chunk SHAs, plus an extra 16 bytes for good measure
                pkgSize += (pkgSize + 16) / Constants.HEX_10000 * 4;

                e.DataSize = (uint)(pkgSize / Constants.HEX_10000) * 4;
            }

            dataOffset = Align(dataOffset + e.DataSize, 16);

            entry.Metadata = e;
        }

        ulong bodySize = dataOffset - _pkg.Header.BodyOffset;

        _pkg.Metas.Metas.Sort((e1, e2) => e1.ID.CompareTo(e2.ID));

        _pkg.Header.EntryCount = (uint)_pkg.Entries.Count;

        _pkg.Header.EntryCount2 = (ushort)_pkg.Entries.Count;

        _pkg.Header.BodySize = Align(_pkg.Header.BodyOffset + bodySize, 0x80000) - _pkg.Header.BodyOffset;

        _pkg.Header.MainEntDataSize = (uint)new Entry[]
        {
            _pkg.EntryKeys,
            _pkg.ImageKey,
            _pkg.GeneralDigests,
            _pkg.Metas,
            _pkg.Digests
        }.Sum(entry => entry.Length);

        if (_pkg.Header.ContentType != CONTENT_TYPE.AL)
        {
            _pkg.Header.PFS_image_offset = _pkg.Header.BodyOffset + _pkg.Header.BodySize;

            _pkg.Header.PackageSize = _pkg.Header.MountImageSize =
                _pkg.Header.BodySize + _pkg.Header.BodyOffset + _pkg.Header.PFS_image_size;
        }

        if (_pkg.Header.ContentType == CONTENT_TYPE.GD)
        {
            // Important sizes for PlayGo ChunkDat
            GenericEntry chunkSha = _pkg.ChunkSha
                ?? throw new InvalidOperationException("The PlayGo chunk hash entry was not initialized.");

            PlayGo.ChunkDat chunkDat = _pkg.ChunkDat
                ?? throw new InvalidOperationException("The PlayGo chunk data entry was not initialized.");

            chunkSha.FileData = new byte[4 * (_pkg.Header.PackageSize / Constants.HEX_10000)];

            if (chunkSha.FileData.Length > chunkSha.Metadata.DataSize)
            {
                throw new Exception("Playgo Chunk hash file was not allocated enough space. Report this as a bug");
            }

            chunkSha.Metadata.DataSize = (uint)chunkSha.FileData.Length;

            PFSBuilder innerPfs = _innerPfs
                ?? throw new InvalidOperationException("The inner PFS image was not initialized.");

            chunkDat.MChunkAttrs[0].Size = _pkg.Header.PackageSize;

            chunkDat.InnerMChunkAttrs[0].Size = (ulong)innerPfs.CalculatePFSSize();

            // GD pkgs set promote_size to the size of the PKG before the PFS image?
            _pkg.Header.PromoteSize = (uint)(_pkg.Header.BodySize + _pkg.Header.BodyOffset);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Gen License
    /// </summary>
    /// <returns>License DAT Result</returns>
    private LicenseDat GenLicense()
    {
        PKG pkg = _pkg ?? throw new InvalidOperationException("The package was not initialized.");

        return new(
            pkg.Header.ContentID,
            pkg.Header.ContentType,
            _project.EntitlementKey?.FromHexCompact()
        );
    }

    /// <summary>
    /// Gen License Info
    /// </summary>
    /// <returns>Byte[] Result</returns>
    private byte[] GenLicenseInfo()
    {
        PKG pkg = _pkg ?? throw new InvalidOperationException("The package was not initialized.");

        LicenseInfoModel info = new(
            pkg.Header.ContentID,
            pkg.Header.ContentType,
            _project.EntitlementKey?.FromHexCompact()
        );

        using MemoryStream ms = new();

        new LicenseInfoWriter(ms).Write(info);
        ms.SetLength(0x200);

        return ms.ToArray();
    }

    /// <summary>
    /// Vol Type to Content Type
    /// </summary>
    /// <param name="t">T</param>
    /// <returns>Content Type Result</returns>
    private static CONTENT_TYPE VolTypeToContentType(VOLUME_TYPE t)
    {
        return t switch
        {
            VOLUME_TYPE.PKGPS4App => CONTENT_TYPE.GD,

            VOLUME_TYPE.PKGPS4Patch => CONTENT_TYPE.DP,

            VOLUME_TYPE.PKGPS4Remaster => CONTENT_TYPE.DP,

            VOLUME_TYPE.PKGPS4ACData
                or VOLUME_TYPE.PKGPS4SfTheme
                or VOLUME_TYPE.PKGPS4Theme => CONTENT_TYPE.AC,

            VOLUME_TYPE.PKGPS4ACNoData => CONTENT_TYPE.AL,
            _ => 0,
        };
    }

    /// <summary>
    /// Vol Type to Content Flags
    /// </summary>
    /// <param name="t">T</param>
    /// <returns>Content Flags Result</returns>
    private static CONTENT_FLAGS VolTypeToContentFlags(VOLUME_TYPE t)
    {
        return t switch
        {
            VOLUME_TYPE.PKGPS4App
                or VOLUME_TYPE.PKGPS4ACData
                or VOLUME_TYPE.PKGPS4SfTheme
                or VOLUME_TYPE.PKGPS4Theme => CONTENT_FLAGS.GDAC,

            VOLUME_TYPE.PKGPS4Patch
                or VOLUME_TYPE.PKGPS4Remaster => CONTENT_FLAGS.SubsequentPatch, // TODO

            VOLUME_TYPE.PKGPS4ACNoData => 0, // TODO
            _ => 0,
        };
    }

    #endregion Private Methods

}
