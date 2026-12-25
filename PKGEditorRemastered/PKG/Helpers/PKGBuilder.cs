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
using System.Numerics;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Builds and Writes Packages From a Set of PKG Properties
/// </summary>
/// <remarks>
/// Initializes the header and body, writes the PFS images and entries, and computes the final digests.
/// </remarks>
public class PKGBuilder
{

    #region Fields

    /// <summary>
    /// Package Properties for the Project
    /// </summary>
    private readonly PKGPropertiesModel _project;

    /// <summary>
    /// The PlayStation File System Encryption Key (EKPFS) for the Package
    /// </summary>
    private readonly byte[] _ekpfs;

    /// <summary>
    /// A Logger Callback for Reporting Progress
    /// </summary>
    private Action<string> _logger = Console.WriteLine;

    /// <summary>
    /// The Inner PlayStation File System (PFS) Image
    /// </summary>
    private PFSBuilder? _innerPFS;

    /// <summary>
    /// The Outer PlayStation File System (PFS) Image
    /// </summary>
    private PFSBuilder? _outerPFS;

    /// <summary>
    /// The PKG Structure Being Built
    /// </summary>
    private Package? _package;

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
    /// Creates a PKG Builder for the Specified Project
    /// </summary>
    /// <param name="project">Project Properties</param>
    public PKGBuilder(PKGPropertiesModel project)
    {
        _project = project;
        _ekpfs = Utilities.ComputeKeys(_project.ContentID, _project.Passcode, 1);
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes the Package to the Given File Path
    /// </summary>
    /// <param name="filePath">Output File Path</param>
    /// <param name="logger">Optional Logger Callback</param>
    /// <param name="progress">File-Level Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>Completed PKG Structure</returns>
    public Package Write(
        string filePath,
        Action<string>? logger = null,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = logger ?? Console.WriteLine;
        _cancellationToken = cancellationToken;
        _progress = progress;

        _cancellationToken.ThrowIfCancellationRequested();

        InitializePackage();

        // The total size is the sum of the body offset, body size, and PFS image size.
        long totalSize = (long)(_package.Header.BodyOffset + _package.Header.BodySize + _package.Header.PFS_image_size);

        _cancellationToken.ThrowIfCancellationRequested();

        using MemoryMappedFile pkgFile = MemoryMappedFile.CreateFromFile(
            filePath,
            FileMode.Create,
            mapName: null,
            totalSize
        );

        // If the content type is not an entitlement key or unlocker without any content, write the outer PFS image
        // to the PKG file.
        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            PFSBuilder outerPfs = _outerPFS
                ?? throw new InvalidOperationException("The outer PFS image was not initialized.");

            outerPfs.WriteImage(pkgFile, (long)_package.Header.PFS_image_offset);

            // If the content type is GD, calculate the PlayGo digests in parallel
            if (_package.Header.ContentType == CONTENT_TYPE.GD)
            {
                _logger("Calculating PlayGo digests in parallel...");
                CalcPlaygoDigests(_package, pkgFile, _cancellationToken);
            }
        }

        using (
            MemoryMappedViewStream pkgStream = pkgFile.CreateViewStream(
                0,
                totalSize,
                MemoryMappedFileAccess.ReadWrite
            )
        )
        {
            FinalizePackage(pkgStream);
        }

        _cancellationToken.ThrowIfCancellationRequested();

        return _package;
    }

    /// <summary>
    /// Writes The Package to the Given Stream
    /// </summary>
    /// <remarks>
    /// Assumes exclusive use of the stream (writes are absolute, relative to 0)
    /// </remarks>
    /// <param name="stream">Output PKG Stream</param>
    /// <param name="logger">Optional Logger Callback</param>
    /// <param name="progress">File-Level Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>Completed PKG Structure</returns>
    public Package Write(
        Stream stream,
        Action<string>? logger = null,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        _logger = logger ?? Console.WriteLine;
        _cancellationToken = cancellationToken;
        _progress = progress;

        _cancellationToken.ThrowIfCancellationRequested();

        stream.SetLength(0);
        InitializePackage();

        // The total size is the sum of the body offset, body size, and PFS image size.
        stream.SetLength((long)(_package.Header.BodyOffset + _package.Header.BodySize + _package.Header.PFS_image_size));

        // If the content type is not an entitlement key or unlocker without any content, write the outer PFS image
        // to the PKG stream.
        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            PFSBuilder outerPfs = _outerPFS
                ?? throw new InvalidOperationException("The outer PFS image was not initialized.");

            stream.Position = (long)_package.Header.PFS_image_offset;

            outerPfs.WriteImage(new OffsetStream(stream, (long)_package.Header.PFS_image_offset), cancellationToken);

            if (_package.Header.ContentType == CONTENT_TYPE.GD)
            {
                _logger("Calculating PlayGo digests...");
                CalcPlaygoDigests(_package, stream, _cancellationToken);
            }
        }

        FinalizePackage(stream);
        _cancellationToken.ThrowIfCancellationRequested();

        return _package;
    }

    /// <summary>
    /// Builds the Package, Including the Header and Body
    /// </summary>
    /// <param name="pfsSize">PFS Image Size</param>
    [MemberNotNull(nameof(_package))]
    public void BuildPKG(long pfsSize)
    {
        _package = new Package {
            HeaderDigest = new byte[32],
            HeaderSignature = new byte[Constants.HEX_100],
            Metas = new MetadataEntry()
        };

        VOLUME_TYPE volumeType = _project.VolumeType;

        _package.Header = new HeaderModel {
            ContainerMagicNumber = "\u007fCNT", // The magic number used to identify the PKG file format
            Flags = PKG_FLAGS.Unknown,
            Unknown0x008 = 0,
            Unknown0x00C = 0xF,
            EntryCount = 6,
            SCEntryCount = 6,
            EntryCount2 = 6,
            EntryTableOffset = 0x2A80,
            MainEntDataSize = 0xD00,
            BodyOffset = Constants.HEX_2000,
            BodySize = 0x7E000,
            ContentID = _project.ContentID,
            DRMType = DRM_TYPE.PS4,
            ContentType = MapVolumeTypeToContentType(volumeType),
            ContentFlags = CONTENT_FLAGS.Unknown0x8000000 | MapVolumeTypeToContentFlags(volumeType),

            // The meaning of this field is not publicly documented. GD content types set it to the size of
            // the PKG before the PFS image (BodySize + BodyOffset); all other content types leave it at 0.
            PromoteSize = 0,

            VersionDate = 0x20161020,
            VersionHash = 0x1738551,
            Unknown0x088 = 0,
            Unknown0x08C = 0,
            Unknown0x090 = 0,
            Unknown0x094 = 0,
            IROTag = IRO_TAG.None,
            EKCVersion = 1,
            SCEntries1Hash = new byte[32],
            SCEntries2Hash = new byte[32],
            DigestTableHash = new byte[32],
            BodyDigest = new byte[32],
            Unknown0x400 = 1
        };

        // If the content type is not an entitlement key or unlocker without any content, set the PFS image
        // properties in the header.
        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            _package.Header.PFS_cache_size = 0xD0000;

            _package.Header.PFS_flags = 0x80000000000003CC;

            _package.Header.PFS_image_count = 1;
            _package.Header.PFS_image_digest = new byte[32];
            _package.Header.PFS_image_offset = Constants.HEX_80000;
            _package.Header.PFS_image_size = (ulong)pfsSize;

            _package.Header.PFS_signed_digest = new byte[32];
            _package.Header.PFS_signed_size = Constants.HEX_10000;

            _package.Header.PFS_split_size_nth_0 = 0;
            _package.Header.PFS_split_size_nth_1 = 0;

            _package.Header.MountImageOffset = 0;
            _package.Header.MountImageSize = 0;

            _package.Header.PackageSize = (ulong)(Constants.HEX_80000 + pfsSize);
        }

        _package.EntryKeys = new KeysEntry(_project.ContentID, _project.Passcode);

        byte[] imageKeyModulus = RSAKeysetFakePKG.Parameters.Modulus
            ?? throw new InvalidOperationException("The image-key RSA modulus is missing.");

        _package.ImageKey = new GenericEntry(ENTRY_ID.ImageKey) {
            FileData = Utilities.GenerateRSA2048EncryptKey(imageKeyModulus, _ekpfs)
        };

        _package.GeneralDigests = new GeneralDigestsEntry();
        _package.Digests = new GenericEntry(ENTRY_ID.Digests);
        _package.EntryNames = new NameTableEntry();
        _package.LicenseDAT = GenerateLicenseDATEntry();

        _package.LicenseInfo = new GenericEntry(ENTRY_ID.LicenseInfo) {
            FileData = GenerateLicenseInfoEntry()
        };

        PFSFile paramSfoFile = _project.RootDirectory.GetPFSFile(
            $"{Constants.DIRECTORY_SCE_SYS}/{Constants.FILE_PARAM_SFO}"
        ) ?? throw new Exception("Missing param.sfo!");

        using (MemoryStream paramSFO = new())
        {
            paramSfoFile.Write(paramSFO);

            paramSFO.Position = 0;

            ParamSFO sfo = ParamSFO.FromStream(paramSFO);

            _package.ParamSFO = new SFOEntry(sfo);

            string date = string.Empty;
            string time = string.Empty;

            // If the creation date is not set, use the current UTC date and time. Otherwise, use the specified
            // creation date and time.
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

            // If the content type is not an entitlement key or unlocker without any content, add the image size
            // information to the PUBTOOLINFO field.
            string sizeInfo = _package.Header.ContentType != CONTENT_TYPE.AL
                ? $",img0_l0_size={(_package.Header.PackageSize + 0xFFFFF) / (1024 * 1024)}"
                    + ",img0_l1_size=0"
                    + ",img0_sc_ksize=512"
                    + ",img0_pc_ksize=832"
                : string.Empty;

            sfo[Constants.SFO_KEY_PUBTOOLINFO] = new SFO.Models.UTF8ValueModel(
                Constants.SFO_KEY_PUBTOOLINFO,
                date + time + sizeInfo,
                Constants.HEX_200
            );

            sfo[Constants.SFO_KEY_PUBTOOLVER] = new SFO.Models.IntegerValueModel(
                Constants.SFO_KEY_PUBTOOLVER,
                0x02890000
            );
        }

        _package.PSReservedDAT = new GenericEntry(ENTRY_ID.PSReservedDAT) {
            FileData = new byte[Constants.HEX_2000]
        };

        _package.Entries =
        [
            _package.EntryKeys,
            _package.ImageKey,
            _package.GeneralDigests,
            _package.Metas,
            _package.Digests,
            _package.EntryNames
        ];

        // If the content type is GD, add the PlayGo entries to the package.
        if (_package.Header.ContentType == CONTENT_TYPE.GD)
        {
            _package.ChunkDAT = PlayGo.ChunkDAT.FromProject(_project.ContentID);
            _package.ChunkSHA = new GenericEntry(ENTRY_ID.PlayGoChunkSHA, ENTRY_ID.PlayGoChunkSHA.GetDescription());

            _package.ChunkXML = new GenericEntry(ENTRY_ID.PlayGoManifestXML, ENTRY_ID.PlayGoManifestXML.GetDescription()) {
                FileData = PlayGo.Models.ManifestModel.Default
            };

            // Add PlayGo entries for GD PKGs
            _package.Entries.AddRange(
                [
                    _package.ChunkDAT,
                    _package.ChunkSHA,
                    _package.ChunkXML
                ]
            );
        }

        // Add the license and param.sfo entries to the package.
        _package.Entries.AddRange(
            [
                _package.LicenseDAT,
                _package.LicenseInfo,
                _package.ParamSFO,
                _package.PSReservedDAT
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
            string fileName = file.Name ?? throw new InvalidDataException("A PFS file is missing its name.");

            if (fileName == Constants.FILE_PARAM_SFO)
            {
                continue;
            }

            FileEntry entry = new(
                EntryNames.NameToID[fileName],
                file.Write,
                (uint)file.Size
            );

            _package.Entries.Add(entry);
        }

        _package.Digests.FileData = new byte[_package.Entries.Count * Package.HASH_SIZE];

        // 1st pass: set names
        foreach (Entry entry in _package.Entries.OrderBy(e => e.Name))
        {
            _ = _package.EntryNames.GetNameOffset(entry.Name);
        }

        // 2nd pass: set sizes, offsets in meta table
        ulong dataOffset = _package.Header.BodyOffset;

        Dictionary<ENTRY_ID, uint> flagMap = new()
        {
            { ENTRY_ID.Digests, Constants.HEX_40000000 },
            { ENTRY_ID.EntryKeys, Constants.HEX_60000000 },
            { ENTRY_ID.ImageKey, 0xE0000000 },
            { ENTRY_ID.GeneralDigests, Constants.HEX_60000000 },
            { ENTRY_ID.Metas, Constants.HEX_60000000 },
            { ENTRY_ID.EntryNames, Constants.HEX_40000000 },
            { ENTRY_ID.LicenseDAT, Constants.HEX_80000000 },
            { ENTRY_ID.LicenseInfo, Constants.HEX_80000000 },
        };

        Dictionary<ENTRY_ID, uint> keyMap = new()
        {
            { ENTRY_ID.ImageKey, 3u << 12 },
            { ENTRY_ID.LicenseDAT, 3u << 12 },
            { ENTRY_ID.LicenseInfo, 2u << 12 },
        };

        foreach (Entry entry in _package.Entries)
        {
            MetaEntryModel metaEntry = new() {
                ID = entry.ID,
                NameTableOffset = _package.EntryNames.GetNameOffset(entry.Name),
                DataOffset = (uint)dataOffset,
                DataSize = entry.Length,
                Flags1 = flagMap.GetValueOrDefault(entry.ID),
                Flags2 = keyMap.GetValueOrDefault(entry.ID)
            };

            _package.Metas.Metadata.Add(metaEntry);

            if (entry == _package.Metas)
            {
                metaEntry.DataSize = (uint)_package.Entries.Count * 32;
            }

            if (entry == _package.ChunkSHA)
            {
                // Estimate size of PKG without the ChunkSHA
                long pkgSize = Align(
                    (long)_package.Header.BodyOffset + _package.Entries.Sum(x => Align<long>(x.Length, 16)),
                    Constants.HEX_80000
                ) + pfsSize;

                // Add the size of the chunk SHAs, plus an extra 16 bytes for good measure
                pkgSize += (pkgSize + 16) / Constants.HEX_10000 * 4;

                metaEntry.DataSize = (uint)(pkgSize / Constants.HEX_10000) * 4;
            }

            dataOffset = Align<ulong>(dataOffset + metaEntry.DataSize, 16);

            entry.EntryMetadata = metaEntry;
        }

        ulong bodySize = dataOffset - _package.Header.BodyOffset;

        _package.Metas.Metadata.Sort((e1, e2) => e1.ID.CompareTo(e2.ID));

        _package.Header.EntryCount = (uint)_package.Entries.Count;
        _package.Header.EntryCount2 = (ushort)_package.Entries.Count;

        _package.Header.BodySize = Align<ulong>(
            _package.Header.BodyOffset + bodySize,
            Constants.HEX_80000
        ) - _package.Header.BodyOffset;

        _package.Header.MainEntDataSize = (uint)new Entry[]
        {
            _package.EntryKeys,
            _package.ImageKey,
            _package.GeneralDigests,
            _package.Metas,
            _package.Digests
        }.Sum(entry => entry.Length);

        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            _package.Header.PFS_image_offset = _package.Header.BodyOffset + _package.Header.BodySize;

            _package.Header.PackageSize = _package.Header.MountImageSize =
                _package.Header.BodySize + _package.Header.BodyOffset + _package.Header.PFS_image_size;
        }

        if (_package.Header.ContentType == CONTENT_TYPE.GD)
        {
            // Important sizes for PlayGo ChunkDat
            GenericEntry chunkSHA = _package.ChunkSHA
                ?? throw new InvalidOperationException("The PlayGo chunk hash entry was not initialized.");

            PlayGo.ChunkDAT chunkDAT = _package.ChunkDAT
                ?? throw new InvalidOperationException("The PlayGo chunk data entry was not initialized.");

            chunkSHA.FileData = new byte[4 * (_package.Header.PackageSize / Constants.HEX_10000)];

            if (chunkSHA.FileData.Length > chunkSHA.EntryMetadata.DataSize)
            {
                throw new Exception("PlayGo Chunk hash file was not allocated enough space. Report this as a bug");
            }

            chunkSHA.EntryMetadata.DataSize = (uint)chunkSHA.FileData.Length;

            PFSBuilder innerPFS = _innerPFS
                ?? throw new InvalidOperationException("The inner PFS image was not initialized.");

            chunkDAT.MChunkAttrs[0].Size = _package.Header.PackageSize;
            chunkDAT.InnerMChunkAttrs[0].Size = (ulong)innerPFS.CalculatePFSSize();

            // GD pkgs set promote_size to the size of the PKG before the PFS image?
            _package.Header.PromoteSize = (uint)(_package.Header.BodySize + _package.Header.BodyOffset);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Sets up the Package Header, Body, and PFS Images
    /// </summary>
    [MemberNotNull(nameof(_package))]
    private void InitializePackage()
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

            _innerPFS = new PFSBuilder(
                PFS.Models.PFSPropertiesModel.MakeInnerPFSProps(_project),
                x => _logger($" [innerpfs] {x}"),
                _progress,
                _cancellationToken
            );

            _logger("Preparing outer PFS...");

            _outerPFS = new PFSBuilder(
                PFS.Models.PFSPropertiesModel.MakeOuterPFSProps(_project, _innerPFS, _ekpfs),
                x => _logger($" [outerpfs] {x}"),
                _progress,
                _cancellationToken
            );

            _logger("Preparing PKG header and body...");
            BuildPKG(_outerPFS.CalculatePFSSize());
        }
    }

    /// <summary>
    /// Computes the Final Digests and Writes Them to the Package
    /// </summary>
    /// <param name="stream">Package File Stream</param>
    private void FinalizePackage(Stream stream)
    {
        if (_package is null)
        {
            throw new InvalidOperationException("The package was not initialized.");
        }

        _cancellationToken.ThrowIfCancellationRequested();

        if (_package.Header.ContentType != CONTENT_TYPE.AL)
        {
            _logger("Calculating SHA-256 of finished outer PFS...");

            // Set PFS Image 1st block and full SHA-256 hashes (mount image)
            _package.Header.PFS_signed_digest = ComputeSHA256(
                stream,
                (long)_package.Header.PFS_image_offset,
                Constants.HEX_10000,
                _cancellationToken
            );

            _package.Header.PFS_image_digest = ComputeSHA256(
                stream,
                (long)_package.Header.PFS_image_offset,
                (long)_package.Header.PFS_image_size,
                _cancellationToken
            );
        }

        GeneralDigestsEntry generalDigests = _package.GeneralDigests
            ?? throw new InvalidOperationException("The general digest entry was not initialized.");

        foreach (KeyValuePair<GENERAL_DIGEST, byte[]> digest in _package.CalcGeneralDigests())
        {
            _cancellationToken.ThrowIfCancellationRequested();
            generalDigests.SetDigestValue(digest.Key, digest.Value);
        }

        // Write body now because it will make calculating hashes easier.
        _cancellationToken.ThrowIfCancellationRequested();

        PKGWriter writer = new(stream);

        writer.WriteBody(
            _package,
            _project.ContentID,
            _project.Passcode,
            _progress,
            _cancellationToken
        );

        CalculateBodyDigests(
            _package,
            stream,
            _cancellationToken
        );

        // Now write header
        stream.Position = 0;

        writer.WriteHeader(_package.Header);

        // Final package digest and signature
        _package.HeaderDigest = Utilities.ComputeSHA256Hash(
            stream,
            0,
            Constants.HEX_FE0
        );

        stream.Position = Constants.HEX_FE0;

        stream.Write(
            _package.HeaderDigest,
            0,
            _package.HeaderDigest.Length
        );

        byte[] headerSHA256 = Utilities.ComputeSHA256Hash(
            stream,
            0,
            Constants.HEX_1000
        );

        stream.Position = Constants.HEX_1000;

        stream.Write(
            _package.HeaderSignature = Utilities.GenerateRSA2048EncryptKey(Keys.PKGSignKey, headerSHA256),
            0,
            256
        );
    }

    /// <summary>
    /// Computes a SHA-256 Digest While Checking for Cancellation Between Input Chunks
    /// </summary>
    /// <param name="stream">Input Stream</param>
    /// <param name="start">Start Offset</param>
    /// <param name="length">Input Length</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    /// <returns>SHA-256 Digest</returns>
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

        // Read the input stream in chunks and update the hash incrementally, checking for cancellation after each chunk.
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
    /// <param name="package">Package</param>
    /// <param name="stream">Package Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CalculateBodyDigests(
        Package package,
        Stream stream,
        CancellationToken cancellationToken
    )
    {
        // Entry digests
        GenericEntry digests = package.Digests
            ?? throw new InvalidDataException("The package is missing its digest table.");

        byte[] digestData = digests.FileData
            ?? throw new InvalidOperationException("The PKG digest table has no data.");

        uint digestsOffset = package.Metas.Metadata.First(m => m.ID == ENTRY_ID.Digests).DataOffset;

        // Loop through each entry in the package's metadata, starting from the second entry (index 1), and compute
        // its SHA-256 hash. The computed hash is then copied into the digestData array and written to the
        // appropriate position in the stream.
        for (int i = 1; i < package.Metas.Metadata.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            MetaEntryModel meta = package.Metas.Metadata[i];
            byte[] hash = ComputeSHA256(stream, meta.DataOffset, meta.DataSize, cancellationToken);

            Buffer.BlockCopy(hash, 0, digestData, 32 * i, 32);

            stream.Position = digestsOffset + 32 * i;

            stream.Write(hash, 0, 32);
        }

        // Body Digest: SHA-256 hash of entire body segment
        package.Header.BodyDigest = ComputeSHA256(
            stream,
            (long)package.Header.BodyOffset,
            (long)package.Header.BodySize,
            cancellationToken
        );

        // Digest table hash: SHA-256 hash of digest table
        package.Header.DigestTableHash = SHA256.HashData(digestData);

        using MemoryStream memStream = new();

        // SC Entries Hash 1: Hash of 5 SC entries
        KeysEntry entryKeys = package.EntryKeys
            ?? throw new InvalidDataException("The package is missing entry keys.");

        GenericEntry imageKey = package.ImageKey
            ?? throw new InvalidDataException("The package is missing its image key.");

        GeneralDigestsEntry generalDigests = package.GeneralDigests
            ?? throw new InvalidDataException("The package is missing general digests.");

        foreach (
            Entry entry in new Entry[]
            {
                entryKeys,
                imageKey,
                generalDigests,
                package.Metas,
                digests
            }
        )
        {
            cancellationToken.ThrowIfCancellationRequested();

            new SubStream(
                stream,
                entry.EntryMetadata.DataOffset,
                entry.EntryMetadata.DataSize
            ).CopyTo(memStream);
        }

        package.Header.SCEntries1Hash = Utilities.ComputeSHA256Hash(memStream);

        if (memStream.Length != package.Header.MainEntDataSize)
        {
            throw new Exception("main_ent_data_size did not match SC entries 1 size. Report this bug.");
        }

        // SC Entries Hash 2: Hash of 4 SC entries
        memStream.SetLength(0);

        foreach (
            Entry entry in new Entry[]
            {
                entryKeys,
                imageKey,
                generalDigests,
                package.Metas
            }
        )
        {
            cancellationToken.ThrowIfCancellationRequested();

            long size = entry.EntryMetadata.DataSize;

            if (entry.ID == ENTRY_ID.Metas)
            {
                size = package.Header.SCEntryCount * Constants.HEX_20;
            }

            new SubStream(
                stream,
                entry.EntryMetadata.DataOffset,
                size
            ).CopyTo(memStream);
        }

        package.Header.SCEntries2Hash = Utilities.ComputeSHA256Hash(memStream);
    }

    /// <summary>
    /// Calculates and Writes the PlayGo Chunk Digests for the PKG Stream
    /// </summary>
    /// <param name="package">Package</param>
    /// <param name="stream">Package Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CalcPlaygoDigests(
        Package package,
        Stream stream,
        CancellationToken cancellationToken
    )
    {
        const int CHUNK_SIZE = Constants.HEX_10000;

        byte[] fileData = package.ChunkSHA?.FileData
            ?? throw new InvalidOperationException("The PlayGo chunk hash table has no data.");

        // Loop through each chunk of the PFS image in the package stream, compute its SHA-256 hash, and copy the first
        // four bytes of the hash into the fileData array at the appropriate position.
        for (long i = (long)package.Header.PFS_image_offset / CHUNK_SIZE; i < stream.Length / CHUNK_SIZE; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Buffer.BlockCopy(
                ComputeSHA256(stream, i * CHUNK_SIZE, CHUNK_SIZE, cancellationToken),
                0,
                fileData,
                (int)i * 4,
                4
            );
        }
    }

    /// <summary>
    /// Calculates and Writes the PlayGo Chunk Digests for a Memory-Mapped File
    /// </summary>
    /// <param name="package">Package</param>
    /// <param name="file">Memory-Mapped File</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CalcPlaygoDigests(
        Package package,
        MemoryMappedFile file,
        CancellationToken cancellationToken
    )
    {
        const int CHUNK_SIZE = Constants.HEX_10000;
        int totalChunks = (int)(package.Header.PFS_image_size / CHUNK_SIZE);
        int chunkOffset = (int)(package.Header.PFS_image_offset / CHUNK_SIZE);

        byte[] fileData = package.ChunkSHA?.FileData
            ?? throw new InvalidOperationException("The PlayGo chunk hash table has no data.");

        using MemoryMappedViewAccessor view = file.CreateViewAccessor(
            0,
            (long)package.Header.PackageSize,
            MemoryMappedFileAccess.Read
        );

        _ = Parallel.ForEach(

            Enumerable.Range(chunkOffset, totalChunks),

            new ParallelOptions {
                CancellationToken = cancellationToken
            },

            () => Tuple.Create(SHA256.Create(), new byte[CHUNK_SIZE]),

            (chunk, loopState, retVal) => {
                cancellationToken.ThrowIfCancellationRequested();

                (SHA256 sha, byte[] buffer) = retVal;

                _ = view.ReadArray((long)chunk * CHUNK_SIZE, buffer, 0, CHUNK_SIZE);

                Buffer.BlockCopy(sha.ComputeHash(buffer), 0, fileData, chunk * 4, 4);

                return retVal;
            },

            buffer => buffer.Item1.Dispose()
        );
    }

    /// <summary>
    /// Aligns the Value Up to the Specified Alignment
    /// </summary>
    /// <typeparam name="T">The 64-bit Integer Type to Align</typeparam>
    /// <param name="value">Value to Align</param>
    /// <param name="align">Alignment</param>
    /// <returns>The aligned value</returns>
    /// <exception cref="NotSupportedException">The type is neither ulong nor long</exception>
    private static T Align<T>(T value, T align) where T : struct, INumber<T>
    {
        // Ensure that the type is either ulong or long, as these are the only supported types for alignment.
        if (typeof(T) != typeof(ulong) && typeof(T) != typeof(long))
        {
            throw new NotSupportedException($"The type {typeof(T).Name} is not supported for alignment.");
        }

        T remainder = value % align;

        if (remainder != T.Zero)
        {
            value += align - remainder;
        }

        return value;
    }

    /// <summary>
    /// Generates the "license.dat" Entry
    /// </summary>
    /// <returns>The generated license DAT</returns>
    private LicenseDAT GenerateLicenseDATEntry()
    {
        Package package = _package ?? throw new InvalidOperationException("The package was not initialized.");

        return new(
            package.Header.ContentID,
            package.Header.ContentType,
            _project.EntitlementKey?.FromHexCompact()
        );
    }

    /// <summary>
    /// Generates the "license.info" Entry
    /// </summary>
    /// <returns>The serialized license info bytes</returns>
    private byte[] GenerateLicenseInfoEntry()
    {
        Package package = _package ?? throw new InvalidOperationException("The package was not initialized.");

        LicenseInfoModel info = new(
            package.Header.ContentID,
            package.Header.ContentType,
            _project.EntitlementKey?.FromHexCompact()
        );

        using MemoryStream memStream = new();

        new LicenseInfoWriter(memStream).Write(info);
        memStream.SetLength(Constants.HEX_200);

        return memStream.ToArray();
    }

    /// <summary>
    /// Maps a Volume Type to a Content Type
    /// </summary>
    /// <param name="volType">Volume Type</param>
    /// <returns>The mapped content type</returns>
    private static CONTENT_TYPE MapVolumeTypeToContentType(VOLUME_TYPE volType)
    {
        return volType switch {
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
    /// Maps a Volume Type to Content Flags
    /// </summary>
    /// <param name="volType">Volume Type</param>
    /// <returns>The mapped content flags</returns>
    private static CONTENT_FLAGS MapVolumeTypeToContentFlags(VOLUME_TYPE volType)
    {
        return volType switch {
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
