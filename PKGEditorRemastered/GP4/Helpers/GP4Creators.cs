using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PFS.Helpers;
using PKGEditorRemastered.PFS.Readers;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.RIF;
using PKGEditorRemastered.SFO;
using PKGEditorRemastered.SFO.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Threading;
using PKGData = PKGEditorRemastered.PKG.Package;

namespace PKGEditorRemastered.GP4.Helpers;

/// <summary>
/// Contains Functionality to Create a GP4 From a PKG
/// </summary>
public static class GP4Creators
{

    #region Properties

    /// <summary>
    /// Gets or Sets the Generated Entry Identifiers
    /// </summary>
    /// <value>The entry identifiers generated for the PKG.</value>
    public static ENTRY_ID[] GeneratedEntries { get; set; } =
    [
        ENTRY_ID.Digests,
        ENTRY_ID.EntryKeys,
        ENTRY_ID.ImageKey,
        ENTRY_ID.GeneralDigests,
        ENTRY_ID.Metas,
        ENTRY_ID.EntryNames,
        ENTRY_ID.LicenseDAT,
        ENTRY_ID.LicenseInfo,
        ENTRY_ID.PSReservedDAT,
        ENTRY_ID.PlayGoChunkDAT,
        ENTRY_ID.PlayGoChunkSHA,
        ENTRY_ID.PlayGoManifestXML
    ];

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Creates a GP4 Project in the Given Output Directory From the Given PKG
    /// </summary>
    /// <param name="outputDir">Output Dir</param>
    /// <param name="pkgFile">PKG File</param>
    /// <param name="passcode">Passcode</param>
    public static void CreateProjectFromPKG(
        string outputDir,
        MemoryMappedFile pkgFile,
        string? passcode = null
    )
    {
        CreateProjectFromPKG(outputDir, pkgFile, passcode, null);
    }

    /// <summary>
    /// Creates a GP4 Project in the Given Output Directory From the Given PKG
    /// </summary>
    /// <param name="outputDir">Output Dir</param>
    /// <param name="pkgFile">PKG File</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="progress">Progress</param>
    /// <param name="projectPath">Optional Project File Path</param>
    /// <param name="EKPFSKey">Optional EKPFS Key</param>
    /// <param name="dataKey">Optional XTS Data Key</param>
    /// <param name="tweakKey">Optional XTS Tweak Key</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public static void CreateProjectFromPKG(
        string outputDir,
        MemoryMappedFile pkgFile,
        string? passcode,
        IProgress<(int Completed, int Total, string Message)>? progress,
        string? projectPath = null,
        byte[]? ekpfsKey = null,
        byte[]? dataKey = null,
        byte[]? tweakKey = null,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();
        int count = 0;

        _ = Directory.CreateDirectory(outputDir);

        PKGData pkg;

        using (MemoryMappedViewStream f = pkgFile.CreateViewStream(0, 0, MemoryMappedFileAccess.Read))
        {
            pkg = new PKGReader(f).ReadPackage();
        }

        int total = pkg.Metas.Metadata.Count(
            meta => !GeneratedEntries.Contains(meta.ID) && EntryNames.IDToName.ContainsKey(meta.ID)
        );

        progress?.Report((count, 0, "Counting package files..."));

        passcode ??= Constants.DEFAULT_CODE_KEY;

        if (
            passcode.Length != 32
            || passcode.Any(character => character > 127)
            || ekpfsKey is { Length: not 32 }
            || dataKey is { Length: not 16 }
            || tweakKey is { Length: not 16 }
            || (dataKey is null) != (tweakKey is null)
            || (
                ekpfsKey is not null
                && dataKey is not null
            )
        )
        {
            throw new ArgumentException(
                "Supply a 32-character ASCII passcode, a 32-byte EKPFS key, or both 16-byte XTS keys."
            );
        }

        byte[]? ekpfs = ekpfsKey;

        if (ekpfs is null && dataKey is null)
        {
            ekpfs = pkg.CheckPasscode(passcode)
                ? Utilities.ComputeKeys(pkg.Header.ContentID, passcode, 1)
                : pkg.GetEKPFS();
        }

        using MemoryMappedViewAccessor pfsAccessor = pkgFile.CreateViewAccessor(
            (long)pkg.Header.PFS_image_offset,
            (long)pkg.Header.PFS_image_size,
            MemoryMappedFileAccess.Read
        );

        PFSReader outerReader = new(pfsAccessor, pkg.Header.PFS_flags, ekpfs, tweakKey, dataKey);

        PFSReaderFile innerFile = outerReader.GetFile(Constants.FILE_PFS_IMAGE_DAT)
            ?? throw new InvalidDataException($"The outer PFS image does not contain {Constants.FILE_PFS_IMAGE_DAT}.");

        PFSReader inner = new(new PFSCReader(innerFile.GetView()));
        PFSReaderDirectory rootDirectory = inner.GetURoot();

        total += rootDirectory.GetAllFiles().Count();

        progress?.Report((count, total, $"Ready to process {total} file(s)"));

        // Initialize project parameters
        GP4Project project = GP4Project.Create(ContentTypeToVolumeType(pkg.Header.ContentType));

        project.Volume.Package.Passcode = passcode;

        project.Volume.Package.ContentID = pkg.Header.ContentID;

        project.Volume.Package.ApplicationType = project.Volume.Type == VOLUME_TYPE.PKGPS4App
            ? "full"
            : null;

        project.Volume.Package.StorageType = project.Volume.Type == VOLUME_TYPE.PKGPS4App
            ? "digital50"
            : null;

        if (pkg.Header.ContentType == CONTENT_TYPE.AC || pkg.Header.ContentType == CONTENT_TYPE.AL)
        {
            LicenseDAT license = pkg.LicenseDAT
                ?? throw new InvalidDataException("The package license could not be read.");

            license.DecryptSecretWithDebugKey();

            byte[] entitlementKey = new byte[16];

            Buffer.BlockCopy(license.Secret, 0x70, entitlementKey, 0, 16);
            license.EncryptSecretWithDebugKey();

            project.Volume.Package.EntitlementKey = Convert.ToHexString(entitlementKey);
        }

        // Extract entry filesystem
        string sysDir = Path.Combine(outputDir, Constants.DIRECTORY_SCE_SYS);
        DirectoryModel sysProjectDir = project.AddDirectory(null, Constants.DIRECTORY_SCE_SYS);

        _ = Directory.CreateDirectory(sysDir);

        foreach (MetaEntryModel meta in pkg.Metas.Metadata)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Skip entries that are auto-generated or that we don't know the filenames for
            if (GeneratedEntries.Contains(meta.ID))
            {
                continue;
            }

            if (!EntryNames.IDToName.ContainsKey(meta.ID))
            {
                continue;
            }

            string entryName = EntryNames.IDToName[meta.ID];
            string filename = Path.Combine(sysDir, entryName);

            // Create directories for entries within directories
            if (entryName.Contains('/'))
            {
                string entryDir = entryName[..entryName.LastIndexOf('/')];

                _ = Directory.CreateDirectory(Path.Combine(sysDir, entryDir));

                DirectoryModel currentDirectory = sysProjectDir;

                foreach (string breadcrumb in entryDir.Split('/'))
                {
                    currentDirectory = project.AddDirectory(currentDirectory, breadcrumb);
                }
            }

            // Add the entry to the project
            project.Files.Files.Add(
                new GP4FileModel() {
                    OriginalPath = $"{Constants.DIRECTORY_SCE_SYS}/{entryName}",
                    TargetPath = $"{Constants.DIRECTORY_SCE_SYS}/{entryName}"
                }
            );

            // Save to the filesystem
            progress?.Report((count, total, $"Processing file {count + 1} of {total}: {entryName}"));

            using MemoryMappedViewStream s = pkgFile.CreateViewStream(
                meta.DataOffset,
                meta.DataSize,
                MemoryMappedFileAccess.Read
            );

            using FileStream entryFile = File.Create(filename);

            CopyTo(s, entryFile, cancellationToken);

            count++;

            progress?.Report((count, total, $"Processed file {count} of {total}: {entryName}"));
        }

        // Fixup the param.sfo
        using (
            FileStream f = File.Open(
                Path.Combine(
                    outputDir,
                    $"{Constants.DIRECTORY_SCE_SYS}/{Constants.FILE_PARAM_SFO}"
                ),
                FileMode.Open
            )
        )
        {
            ParamSFO sfo = ParamSFO.FromStream(f);

            UTF8ValueModel pubtoolValue = sfo[Constants.SFO_KEY_PUBTOOLINFO] as UTF8ValueModel
                ?? throw new InvalidDataException("param.sfo is missing a UTF-8 PUBTOOLINFO entry.");

            string pubtoolInfo = pubtoolValue.Value;
            string cDate = string.Empty;
            string cTime = string.Empty;

            foreach (string infoSplit1 in pubtoolInfo.Split(','))
            {
                string[] infoSplit2 = infoSplit1.Split('=');

                switch (infoSplit2[0])
                {
                    case "c_date":
                        cDate = infoSplit2[1][..4]
                            + "-"
                            + infoSplit2[1].Substring(4, 2)
                            + "-"
                            + infoSplit2[1].Substring(6, 2);

                        break;
                    case "c_time":
                        cTime = " "
                            + infoSplit2[1][..2]
                            + ":"
                            + infoSplit2[1].Substring(2, 2)
                            + ":"
                            + infoSplit2[1].Substring(4, 2);

                        break;
                }
            }

            project.Volume.Package.CreationDate = cDate + cTime;
            sfo[Constants.SFO_KEY_PUBTOOLVER] = null;
            sfo[Constants.SFO_KEY_PUBTOOLINFO] = null;

            sfo.Write(f);
        }

        #region Extract PFS Files

        // Convert PFS image timestamp from UNIX time and save it in the project
        project.Volume.Timestamp = new DateTime(1970, 1, 1).AddSeconds(inner.Header.InodeBlockSignature.Time1Seconds);

        progress?.Report((count, total, "Extracting PFS files..."));

        DirectoryModel? currentDir = null;
        Queue<DirectoryModel?> projectDirs = new();
        Queue<PFSReaderDirectory> pfsDirs = new();

        pfsDirs.Enqueue(rootDirectory);
        projectDirs.Enqueue(currentDir);

        while (pfsDirs.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            currentDir = projectDirs.Dequeue();

            if (currentDir is not null)
            {
                _ = Directory.CreateDirectory(Path.Combine(outputDir, currentDir.Path));
            }

            foreach (PFSReaderNode node in pfsDirs.Dequeue().Children)
            {
                if (node is PFSReaderDirectory directory)
                {
                    pfsDirs.Enqueue(directory);
                    projectDirs.Enqueue(project.AddDirectory(currentDir, directory.Name));
                }
                else if (node is PFSReaderFile file)
                {
                    // Remove "/uroot/"
                    string path = file.FullPath[7..];

                    project.Files.Files.Add(
                        new GP4FileModel() {
                            OriginalPath = path,
                            TargetPath = path
                        }
                    );

                    progress?.Report((count, total, $"Processing file {count + 1} of {total}: {path}"));
                    file.Save(Path.Combine(outputDir, path), cancellationToken: cancellationToken);

                    count++;

                    progress?.Report((count, total, $"Processed file {count} of {total}: {path}"));
                }
            }
        }

        #endregion Extract PFS Files

        // Last step: save the project file
        cancellationToken.ThrowIfCancellationRequested();

        using (FileStream f = File.Create(projectPath ?? Path.Combine(outputDir, "Project.gp4")))
        {
            GP4Project.WriteTo(project, f);
        }
    }

    /// <summary>
    /// Creates a GP4 Project in the Given Output Directory From the Given PKG
    /// </summary>
    /// <param name="outputDir">Directory in which to save the project and files</param>
    /// <param name="pkgFilename">Path to the PKG file</param>
    /// <param name="passcode">The PKG's passcode</param>
    public static void CreateProjectFromPKG(
        string outputDir,
        string pkgFilename,
        string? passcode = null
    )
    {
        CreateProjectFromPKG(outputDir, pkgFilename, passcode, null);
    }

    /// <summary>
    /// Creates a GP4 Project in the Given Output Directory From the Given PKG
    /// </summary>
    /// <param name="outputDir">Output Dir</param>
    /// <param name="pkgFilename">PKG Filename</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="progress">Progress</param>
    public static void CreateProjectFromPKG(
        string outputDir,
        string pkgFilename,
        string? passcode,
        IProgress<(int Completed, int Total, string Message)>? progress
    )
    {
        using MemoryMappedFile pkgFile = MemoryMappedFile.CreateFromFile(pkgFilename, FileMode.Open);

        CreateProjectFromPKG(outputDir, pkgFile, passcode, progress);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Converts a CONTENT_TYPE to a VOLUME_TYPE
    /// </summary>
    /// <param name="type">Content Type</param>
    /// <returns>Volume Type Result</returns>
    private static VOLUME_TYPE ContentTypeToVolumeType(CONTENT_TYPE type)
    {
        return type switch {
            CONTENT_TYPE.GD => VOLUME_TYPE.PKGPS4App,
            CONTENT_TYPE.DP => VOLUME_TYPE.PKGPS4Patch,
            CONTENT_TYPE.AC => VOLUME_TYPE.PKGPS4ACData,
            CONTENT_TYPE.AL => VOLUME_TYPE.PKGPS4ACNoData,
            _ => 0,
        };
    }

    /// <summary>
    /// Copies a Stream in Chunks While Honoring Cancellation
    /// </summary>
    /// <param name="source">Source Stream</param>
    /// <param name="destination">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CopyTo(Stream source, Stream destination, CancellationToken cancellationToken)
    {
        byte[] buffer = new byte[Constants.HEX_10000];
        int bytesRead;

        while (
            (bytesRead = source.Read(buffer, 0, buffer.Length)) > 0
        )
        {
            cancellationToken.ThrowIfCancellationRequested();
            destination.Write(buffer, 0, bytesRead);
        }
    }

    #endregion Private Methods

}
