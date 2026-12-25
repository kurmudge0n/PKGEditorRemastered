using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PFS.Readers;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PKGData = PKGEditorRemastered.PKG.Package;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Provides Operations for Capturing and Verifying PlayStation File System Source Identity and Extracting
/// Individual Files Safely
/// </summary>
/// <remarks>
///     Notes: <list type="bullet">
///         <item>This is intended for trusted images, using the existing unauthenticated PFS readers.</item>
///         <item>All errors propagate.</item>
///         <item>Length and timestamp checks detect ordinary source changes, not changes preserving both values.</item>
///         <item>Source and destination paths through symbolic links or junctions are deliberately rejected.</item>
///     </list>
/// </remarks>
public static class PFSFileExtractor
{

    #region Public Methods

    /// <summary>
    /// Captures the Identity Metadata of the File at the Specified Path
    /// </summary>
    /// <remarks>The path must identify a regular file.</remarks>
    /// <param name="filePath">File Path</param>
    /// <returns>
    /// A source model containing the fully qualified path, file length, and UTC last-write time.
    /// </returns>
    public static PFSSourceModel CaptureSourceIdentity(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string fullPath = Path.GetFullPath(filePath);

        RejectLinks(fullPath);

        using FileStream file = new(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

        return new(fullPath, file.Length, File.GetLastWriteTimeUtc(fullPath));
    }

    /// <summary>
    /// Ensures That a Snapshot Still Refers to the Same Source Length and Timestamp
    /// </summary>
    /// <param name="source">Captured Source Identity</param>
    /// <exception cref="IOException">
    /// The source changed; reopen the browser before extracting.
    /// </exception>
    public static void EnsureSourceUnchanged(PFSSourceModel source)
    {
        ArgumentNullException.ThrowIfNull(source);

        PFSSourceModel current = CaptureSourceIdentity(source.Path);

        if (current != source)
        {
            throw new IOException("The source image changed. Reopen the browser before extracting.");
        }
    }

    /// <summary>
    /// Asynchronously Extracts One File From a Selected PFS Image to the Specified Destination
    /// </summary>
    /// <param name="sourcePath">Source PKG or Standalone PFS/PFSC Image Path</param>
    /// <param name="isPKG">Whether The Source is a PKG</param>
    /// <param name="ekpfs"><i>(Optional)</i> 32-Byte EKPFS Decryption Key</param>
    /// <param name="dataKey"><i>(Optional)</i> 16-Byte XTS Data Encryption Key</param>
    /// <param name="tweakKey"><i>(Optional)</i> 16-Byte XTS Tweak Encryption Key</param>
    /// <param name="passcode"><i>(Optional)</i> 32-Character ASCII PKG Passcode</param>
    /// <param name="isInnerPFS">Inner PFS Image Flag</param>
    /// <param name="relativeFilePath">Slash-Separated Path Relative to the Selected PFS "uroot"</param>
    /// <param name="destination">Destination File Path in an Existing Directory</param>
    /// <param name="decompress">Decompress Flag</param>
    /// <param name="overwrite">Overwrite Flag</param>
    /// <param name="source">PFS Source</param>
    /// <param name="cancellationToken"><i>(Optional)</i> Cancellation Token</param>
    /// <remarks>
    /// Notes: <list type="bullet">
    ///     <item>
    ///         A standalone PFSC image is decoded to read its filesystem regardless of <paramref name="decompress"/>.
    ///     </item>
    ///     <item>
    ///         Extracted file data is decrypted by the filesystem reader; disabling decompression preserves the stored
    ///         compressed data, not ciphertext.
    ///     </item>
    ///     <item>Selecting the inner PFS image or supplying a passcode requires a PKG.</item>
    ///     <item>The source is checked again before committing the destination.</item>
    ///     <item>
    ///         Existing destination files are replaced only when <paramref name="overwrite"/> is true; otherwise,
    ///         the operation fails if the destination already exists.
    ///     </item>
    ///     <item>The destination is written only after the complete file has been copied.</item>
    ///     <item>Cancellation after commit cannot undo extraction.</item>
    /// </list>
    /// </remarks>
    /// <returns>
    /// A warning if an embedded key was used or the passcode was ignored; otherwise, <see langword="null"/>.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// The source path, destination, or extraction options are invalid.
    /// </exception>
    /// <exception cref="IOException">
    /// The source changed, the selected file is missing, or an I/O operation failed.
    /// </exception>
    public static Task<string?> ExtractAsync(
        string sourcePath,
        bool isPKG,
        byte[]? ekpfs,
        byte[]? dataKey,
        byte[]? tweakKey,
        string? passcode,
        bool isInnerPFS,
        string relativeFilePath,
        string destination,
        bool decompress,
        bool overwrite,
        PFSSourceModel source,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(source);

        ValidateSelection(relativeFilePath);
        ValidateKeys(ekpfs, dataKey, tweakKey, passcode);

        // If the source is not a PKG, then inner selection and passcodes are invalid.
        if (
            (!isPKG && isInnerPFS)
            || (!isPKG && passcode is not null)
        )
        {
            throw new ArgumentException("Inner selection and passcodes require a PKG source.");
        }

        string fullPath = Path.GetFullPath(sourcePath);
        string target = Path.GetFullPath(destination);

        // If the source path is not the same as the captured source, then the source has changed.
        if (!string.Equals(fullPath, source.Path, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The captured source does not match the requested image.", nameof(source));
        }

        // If the source path is the same as the destination, then the extraction would overwrite the source.
        if (string.Equals(fullPath, target, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The destination must not be the source image.", nameof(destination));
        }

        byte[]? ekpfsCopy = ekpfs?.ToArray();
        byte[]? dataCopy = dataKey?.ToArray();
        byte[]? tweakCopy = tweakKey?.ToArray();

        return Task.Run(
            () => Extract(
                fullPath,
                isPKG,
                ekpfsCopy,
                dataCopy,
                tweakCopy,
                passcode,
                isInnerPFS,
                relativeFilePath,
                target,
                decompress,
                overwrite,
                source,
                cancellationToken
            ),
            cancellationToken
        );
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Rejects Ambiguous Filesystem Selection Paths Instead of Normalizing Them Into Another Selection
    /// </summary>
    /// <param name="path">PFS Relative File Path</param>
    private static void ValidateSelection(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        // If the path contains a backslash, colon, or null character, or if any component is empty or
        // "." or "..", then the path is invalid.
        if (
            path.Contains('\\')
            || path.Contains(':')
            || path.Contains('\0')
            || path.Split('/').Any(part => part.Length == 0 || part is Constants.DOT or Constants.DOT_DOT)
        )
        {
            throw new ArgumentException(
                $"Select a file using a slash-separated {Constants.DIRECTORY_UROOT}-relative path.",
                nameof(path)
            );
        }
    }

    /// <summary>
    /// Validates Mutually Exclusive Key and Passcode Inputs Without Including Secrets in Diagnostics
    /// </summary>
    /// <param name="ekpfs"><i>(Optional)</i> EKPFS Key</param>
    /// <param name="data"><i>(Optional)</i> XTS Data Key</param>
    /// <param name="tweak"><i>(Optional)</i> XTS Tweak Key</param>
    /// <param name="passcode"><i>(Optional)</i> PKG Passcode</param>
    private static void ValidateKeys(
        byte[]? ekpfs,
        byte[]? data,
        byte[]? tweak,
        string? passcode
    )
    {
        // If either the data or tweak key is supplied, then both must be supplied; otherwise, neither may be supplied.
        if (
            (data is null) != (tweak is null)
            || (ekpfs is not null && data is not null)
        )
        {
            throw new ArgumentException("Supply either EKPFS or both XTS data and tweak keys, not both.");
        }

        // If any key is supplied, then it must be the correct length; otherwise, the passcode must be exactly
        // 32 ASCII characters.
        if (
            ekpfs is not null && ekpfs.Length != 32
            || data is not null && data.Length != 16
            || tweak is not null && tweak.Length != 16
        )
        {
            throw new ArgumentException("EKPFS must be 32 bytes; each XTS key must be 16 bytes.");
        }

        // If a passcode is supplied, then it must be exactly 32 ASCII characters.
        if (
            passcode is not null
            && (passcode.Length != 32 || passcode.Any(character => character > 127))
        )
        {
            throw new ArgumentException("The passcode must contain exactly 32 ASCII characters.", nameof(passcode));
        }

        // If a passcode is supplied, then no keys may be supplied; otherwise, either EKPFS or both XTS keys
        // must be supplied.
        if (
            passcode is not null
            && (ekpfs is not null || data is not null)
        )
        {
            throw new ArgumentException("Supply a passcode or explicit keys, not both.");
        }
    }

    /// <summary>
    /// Rejects Reparse Points in Existing Path Components to Prevent Source Aliases and Redirected Destinations
    /// </summary>
    /// <param name="path">Canonical Local Path</param>
    private static void RejectLinks(string path)
    {
        string? component = path;

        // While the component is not null or whitespace, check if it exists and is a reparse point
        // (symbolic link or junction).
        while (!string.IsNullOrWhiteSpace(component))
        {
            if (Path.Exists(component) && File.GetAttributes(component).HasFlag(FileAttributes.ReparsePoint))
            {
                throw new IOException("Source and destination paths must not traverse symbolic links or junctions.");
            }

            component = Path.GetDirectoryName(component);
        }
    }

    /// <summary>
    /// Extracts One File From a Selected PFS Image to the Specified Destination, Returning an Optional Warning
    /// </summary>
    /// <param name="sourcePath">Canonical Source Path</param>
    /// <param name="isPKG">Whether The Source is a PKG</param>
    /// <param name="ekpfs"><i>(Optional)</i> 32-Byte EKPFS Decryption Key</param>
    /// <param name="dataKey"><i>(Optional)</i> 16-Byte XTS Data Encryption Key</param>
    /// <param name="tweakKey"><i>(Optional)</i> 16-Byte XTS Tweak Encryption Key</param>
    /// <param name="passcode"><i>(Optional)</i> 32-Character ASCII PKG Passcode</param>
    /// <param name="isInnerPFS">Whether To Open The Inner PFS</param>
    /// <param name="selectedFilePath">Relative Selected File Path</param>
    /// <param name="targetPath">Canonical Destination Path</param>
    /// <param name="decompress">Decompress Flag</param>
    /// <param name="overwrite">Overwrite Flag</param>
    /// <param name="source">PFS Source</param>
    /// <param name="cancellationToken"><i>(Optional)</i> Cancellation Token</param>
    /// <returns>
    /// A warning if an embedded key was used or the passcode was ignored; otherwise, <see langword="null"/>.
    /// </returns>
    private static string? Extract(
        string sourcePath,
        bool isPKG,
        byte[]? ekpfs,
        byte[]? dataKey,
        byte[]? tweakKey,
        string? passcode,
        bool isInnerPFS,
        string selectedFilePath,
        string targetPath,
        bool decompress,
        bool overwrite,
        PFSSourceModel source,
        CancellationToken cancellationToken
    )
    {
        RejectLinks(sourcePath);
        RejectLinks(targetPath);

        using FileStream file = new(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read);

        EnsureSourceUnchanged(source);
        cancellationToken.ThrowIfCancellationRequested();

        long offset = 0;
        long size = file.Length;
        ulong flags = 0;

        if (isPKG)
        {
            HeaderModel header = new PKGReader(file).ReadPackageHeader();

            // If the outer PFS range is empty or outside the file, then the PKG is invalid.
            if (
                header.PFS_image_size == 0
                || header.PFS_image_offset > (ulong)size
                || header.PFS_image_size > (ulong)size - header.PFS_image_offset
            )
            {
                throw new InvalidDataException("The PKG outer PFS range is outside the file or empty.");
            }

            offset = checked((long)header.PFS_image_offset);
            size = checked((long)header.PFS_image_size);
            flags = header.PFS_flags;
        }

        // If the outer PFS range is too small to contain a PFS or PFSC header, then the PKG is invalid.
        if (size < Constants.HEX_30)
        {
            throw new InvalidDataException("The image is too small to contain a PFS or PFSC header.");
        }

        using MemoryMappedFile map = MemoryMappedFile.CreateFromFile(
            file,
            null,
            0,
            MemoryMappedFileAccess.Read,
            HandleInheritability.None,
            leaveOpen: true
        );

        using MemoryMappedViewAccessor view = map.CreateViewAccessor(offset, size, MemoryMappedFileAccess.Read);

        // If the outer PFS range does not begin with a PFSC header, then it is assumed to be a PFS image.
        bool isPFSC = view.ReadInt32(0) == Constants.MAGIC_PSFC_LE;

        // If the outer PFS range is not a PFSC image and is too small to contain a PFS header, then the PKG is invalid.
        if (!isPFSC && size < Constants.HEX_400)
        {
            throw new InvalidDataException("The image is too small to contain a PFS header.");
        }

        // If the outer PFS range is not a PFSC image and does not begin with a PFS header, then the PKG is invalid.
        using IMemoryReader image = isPFSC
            ? new PFSCReader(view)
            : new MemoryMappedViewAccessorExtended(view);

        string? warning = null;

        // If the outer PFS is encrypted and no keys or passcode were supplied, then attempt to recover an embedded key.
        if (
            isPKG
            && ekpfs is null
            && dataKey is null
        )
        {
            byte[] headerBytes = new byte[Constants.HEX_400];

            image.Read(0, headerBytes, 0, headerBytes.Length);

            using MemoryStream headerStream = new(headerBytes, writable: false);
            PFSHeaderModel header = PFSHeaderModel.ReadFromStream(headerStream);

            // If the outer PFS is encrypted, then attempt to recover an embedded key or derive one from the passcode.
            if (header.Mode.HasFlag(PFS_MODE_FLAGS.Encrypted))
            {
                PKGData package = new PKGReader(file).ReadPackage();
                string candidate = passcode ?? Constants.DEFAULT_CODE_KEY;

                // If the passcode matches, then derive the EKPFS key from it; otherwise, attempt to recover
                // an embedded key.
                if (package.CheckPasscode(candidate))
                {
                    ekpfs = Utilities.ComputeKeys(package.Header.ContentID, candidate, 1);
                }
                else
                {
                    ekpfs = package.GetEKPFS();

                    if (ekpfs is null || !package.CheckEKPFS(ekpfs))
                    {
                        throw new InvalidDataException(
                            "No valid embedded key was recovered. Supply a passcode or keys."
                        );
                    }

                    warning = "The passcode did not match; the embedded EKPFS key was used.";
                }
            }
            else if (passcode is not null)
            {
                warning = "The outer PFS is not encrypted; the supplied passcode was not used.";
            }
        }

        PFSReader reader = new(image, flags, ekpfs, tweakKey, dataKey);

        if (isInnerPFS)
        {
            PFSReaderFile innerFile = reader.GetFile(Constants.FILE_PFS_IMAGE_DAT)
                ?? throw new FileNotFoundException($"The PKG has no inner {Constants.FILE_PFS_IMAGE_DAT}.");

            reader = new(new PFSCReader(innerFile.GetView()));
        }

        PFSReaderFile selected = reader.GetFile(selectedFilePath)
            ?? throw new FileNotFoundException("The selected path no longer identifies a file in the chosen PFS.");

        string directory = Path.GetDirectoryName(targetPath)
            ?? throw new ArgumentException("The destination must identify a file.", nameof(targetPath));

        string sibling = Path.Combine(directory, $".pfs-extract-{Guid.NewGuid():N}.tmp");
        bool ownsSibling = false;

        // If the sibling file already exists, then the extraction operation will fail; otherwise, it will be deleted
        // in the finally block.
        try
        {
            // Create the sibling file with exclusive access to prevent other processes from interfering with
            // the extraction.
            using (FileStream output = new(sibling, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                ownsSibling = true;

                CopyFile(selected, output, decompress, cancellationToken);
                output.Flush(flushToDisk: true);
            }

            EnsureSourceUnchanged(source);
            RejectLinks(targetPath);
            cancellationToken.ThrowIfCancellationRequested();

            if (overwrite && File.Exists(targetPath))
            {
                File.Replace(sibling, targetPath, null);
            }
            else
            {
                File.Move(sibling, targetPath, overwrite: false);
            }

            ownsSibling = false;

            return warning;
        }
        finally
        {
            if (ownsSibling)
            {
                File.Delete(sibling);
            }
        }
    }

    /// <summary>
    /// Copies the Contents of the Selected PFS File (Without Padded Output Tails) to the Output Stream, Optionally
    /// Decompressing PFSC Content
    /// </summary>
    /// <param name="file">Selected PFS File</param>
    /// <param name="stream">New Destination Stream</param>
    /// <param name="decompress">Decompress Flag</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CopyFile(
        PFSReaderFile file,
        Stream stream,
        bool decompress,
        CancellationToken cancellationToken
    )
    {
        long length = file.Size;

        if (length < 0 || file.CompressedSize < 0)
        {
            throw new InvalidDataException("The selected file has an invalid size.");
        }

        using IMemoryReader stored = file.GetView();
        IMemoryReader content = stored;

        // If the file is compressed and decompression is requested, then read the PFSC header to determine the
        // decompressed length and use a PFSC reader to decompress the content.
        if (decompress && file.Size != file.CompressedSize)
        {
            if (length < Constants.HEX_30)
            {
                throw new InvalidDataException("The compressed file is too small to contain a PFSC header.");
            }

            byte[] header = new byte[Constants.HEX_30];

            stored.Read(0, header, 0, header.Length);

            length = System.Buffers.Binary.BinaryPrimitives.ReadInt64LittleEndian(header.AsSpan(0x28));

            if (length < 0)
            {
                throw new InvalidDataException("The PFSC file has an invalid decompressed length.");
            }

            content = new PFSCReader(stored);
        }

        byte[] buffer = new byte[Constants.HEX_10000];
        long position = 0;

        // Copy the content to the output stream in chunks, checking for cancellation.
        while (position < length)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int count = (int)Math.Min(length - position, buffer.Length);

            content.Read(position, buffer, 0, count);
            stream.Write(buffer, 0, count);

            position += count;
        }
    }

    #endregion Private Methods

}
