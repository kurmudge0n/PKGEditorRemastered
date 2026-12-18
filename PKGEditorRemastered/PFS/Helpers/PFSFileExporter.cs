using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PFS.Readers;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using System.IO.MemoryMappedFiles;
using PKGData = PKGEditorRemastered.PKG.PKG;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Reopens a PFS source and exports exactly one selected file without retaining browser mappings.
/// </summary>
/// <remarks>
/// Intended for trusted images, using the existing unauthenticated PFS readers. All errors propagate.
/// Length and timestamp checks detect ordinary source changes, not changes preserving both values.
/// Source and destination paths through symbolic links or junctions are deliberately rejected.
/// </remarks>
public static class PFSFileExporter
{

    #region Public Methods

    /// <summary>
    /// Captures source metadata before building a browser snapshot.
    /// </summary>
    /// <param name="path">Source Image Path</param>
    /// <returns>The source identity to retain alongside the snapshot.</returns>
    /// <remarks>Call <see cref="VerifySource"/> after the browser open before accepting the snapshot.</remarks>
    public static PFSSourceModel CaptureSource(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string fullPath = Path.GetFullPath(path);

        RejectLinks(fullPath);

        using FileStream file = new(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

        return new(fullPath, file.Length, File.GetLastWriteTimeUtc(fullPath));
    }

    /// <summary>
    /// Checks that a snapshot still refers to the same source length and timestamp.
    /// </summary>
    /// <param name="source">Captured Source Identity</param>
    /// <exception cref="IOException">The source changed; reopen the browser before exporting.</exception>
    public static void VerifySource(PFSSourceModel source)
    {
        ArgumentNullException.ThrowIfNull(source);

        PFSSourceModel current = CaptureSource(source.Path);

        if (current != source)
        {
            throw new IOException("The source image changed. Reopen the browser before exporting.");
        }
    }

    /// <summary>
    /// Exports one uroot-relative file on a worker, replacing the destination only after a complete write.
    /// </summary>
    /// <param name="path">Original PKG Or Standalone Image Path</param>
    /// <param name="pkg">Whether The Source Is A PKG</param>
    /// <param name="ekpfs">Optional 32-Byte EKPFS Key</param>
    /// <param name="dataKey">Optional 16-Byte XTS Data Key</param>
    /// <param name="tweakKey">Optional 16-Byte XTS Tweak Key</param>
    /// <param name="passcode">Optional 32-Character ASCII PKG Passcode</param>
    /// <param name="inner">Whether To Select The PKG Inner PFS</param>
    /// <param name="relativeFilePath">Slash-Separated Path Relative To The Selected PFS uroot</param>
    /// <param name="destination">Destination File Path In An Existing Directory</param>
    /// <param name="decompress">Whether To Decode A Compressed File Rather Than Export Its Stored Bytes</param>
    /// <param name="overwrite">Whether To Replace An Existing Destination After User Confirmation</param>
    /// <param name="source">Identity Captured Before The Browser Snapshot</param>
    /// <param name="cancellationToken">Optional Cancellation Token</param>
    /// <returns>A non-secret warning if the embedded key was used or the passcode was ignored; otherwise null.</returns>
    /// <remarks>
    /// Standalone PFSC containers are decoded to open the filesystem regardless of <paramref name="decompress"/>.
    /// Raw output means stored file bytes after filesystem decryption, not ciphertext. Inner selection requires a PKG.
    /// Cancellation is honored before commit; cancellation after commit cannot undo a successful export.
    /// With overwrite disabled, the final atomic move fails if a destination appeared after selection.
    /// Existing destinations are replaced only with permission, never opened for writing. No bulk export is provided.
    /// </remarks>
    /// <exception cref="ArgumentException">An input path, key combination, key length, or passcode is invalid.</exception>
    /// <exception cref="IOException">The source changed, the selected file is absent, or an I/O operation failed.</exception>
    public static Task<string?> ExportAsync(
        string path,
        bool pkg,
        byte[]? ekpfs,
        byte[]? dataKey,
        byte[]? tweakKey,
        string? passcode,
        bool inner,
        string relativeFilePath,
        string destination,
        bool decompress,
        bool overwrite,
        PFSSourceModel source,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(source);
        ValidateSelection(relativeFilePath);
        ValidateKeys(ekpfs, dataKey, tweakKey, passcode);

        if (
            (
                !pkg
                && inner
            )
            || (
                !pkg
                && passcode is not null
            )
        )
        {
            throw new ArgumentException("Inner selection and passcodes require a PKG source.");
        }

        string fullPath = Path.GetFullPath(path);
        string target = Path.GetFullPath(destination);

        if (!string.Equals(fullPath, source.Path, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The captured source does not match the requested image.", nameof(source));
        }

        if (string.Equals(fullPath, target, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The destination must not be the source image.", nameof(destination));
        }

        byte[]? ekpfsCopy = ekpfs?.ToArray();
        byte[]? dataCopy = dataKey?.ToArray();
        byte[]? tweakCopy = tweakKey?.ToArray();

        return Task.Run(
            () => Export(fullPath, pkg, ekpfsCopy, dataCopy, tweakCopy, passcode, inner,
                relativeFilePath, target, decompress, overwrite, source, cancellationToken),
            cancellationToken
        );
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Rejects ambiguous filesystem selection paths instead of normalizing them into another selection.
    /// </summary>
    /// <param name="path">PFS Relative File Path</param>
    private static void ValidateSelection(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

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
    /// Validates mutually exclusive key and passcode inputs without including secrets in diagnostics.
    /// </summary>
    /// <param name="ekpfs">Optional EKPFS Key</param>
    /// <param name="data">Optional XTS Data Key</param>
    /// <param name="tweak">Optional XTS Tweak Key</param>
    /// <param name="passcode">Optional PKG Passcode</param>
    private static void ValidateKeys(
        byte[]? ekpfs,
        byte[]? data,
        byte[]? tweak,
        string? passcode
    )
    {
        if (
            (data is null) != (tweak is null)
            || (
                ekpfs is not null
                && data is not null
            )
        )
        {
            throw new ArgumentException("Supply either EKPFS or both XTS data and tweak keys, not both.");
        }

        if (
            ekpfs is not null
            && ekpfs.Length != 32
            || data is not null
            && data.Length != 16
            || tweak is not null
            && tweak.Length != 16
        )
        {
            throw new ArgumentException("EKPFS must be 32 bytes; each XTS key must be 16 bytes.");
        }

        if (
            passcode is not null
            && (
                passcode.Length != 32
                || passcode.Any(character => character > 127)
            )
        )
        {
            throw new ArgumentException("The passcode must contain exactly 32 ASCII characters.", nameof(passcode));
        }

        if (
            passcode is not null
            && (
                ekpfs is not null
                || data is not null
            )
        )
        {
            throw new ArgumentException("Supply a passcode or explicit keys, not both.");
        }
    }

    /// <summary>
    /// Rejects reparse points in existing path components to prevent source aliases and redirected destinations.
    /// </summary>
    /// <param name="path">Canonical Local Path</param>
    private static void RejectLinks(string path)
    {
        string? component = path;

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
    /// Holds the original file and mapping open until the selected file has been copied and committed.
    /// </summary>
    /// <param name="path">Canonical Source Path</param>
    /// <param name="pkg">Whether The Source Is A PKG</param>
    /// <param name="ekpfs">Copied EKPFS Key</param>
    /// <param name="data">Copied XTS Data Key</param>
    /// <param name="tweak">Copied XTS Tweak Key</param>
    /// <param name="passcode">Optional Passcode</param>
    /// <param name="inner">Whether To Open The Inner PFS</param>
    /// <param name="selection">Relative Selected File Path</param>
    /// <param name="target">Canonical Destination Path</param>
    /// <param name="decompress">Whether To Decode Compressed Files</param>
    /// <param name="overwrite">Whether Destination Replacement Is Authorized</param>
    /// <param name="source">Expected Source Identity</param>
    /// <param name="token">Cancellation Token</param>
    /// <returns>The optional package key warning.</returns>
    private static string? Export(
        string path,
        bool pkg,
        byte[]? ekpfs,
        byte[]? data,
        byte[]? tweak,
        string? passcode,
        bool inner,
        string selection,
        string target,
        bool decompress,
        bool overwrite,
        PFSSourceModel source,
        CancellationToken token
    )
    {
        RejectLinks(path);
        RejectLinks(target);

        using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);

        VerifySource(source);
        token.ThrowIfCancellationRequested();

        long offset = 0;
        long size = file.Length;
        ulong flags = 0;

        if (pkg)
        {
            HeaderModel header = new PKGReader(file).ReadHeader();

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

        if (size < 0x30)
        {
            throw new InvalidDataException("The image is too small to contain a PFS or PFSC header.");
        }

        using MemoryMappedFile map = MemoryMappedFile.CreateFromFile(
            file, null, 0, MemoryMappedFileAccess.Read, HandleInheritability.None, leaveOpen: true
        );

        using MemoryMappedViewAccessor view = map.CreateViewAccessor(offset, size, MemoryMappedFileAccess.Read);
        bool pfsc = view.ReadInt32(0) == PFSCReader.MAGIC;

        if (!pfsc && size < 0x400)
        {
            throw new InvalidDataException("The image is too small to contain a PFS header.");
        }

        using IMemoryReader image = pfsc ? new PFSCReader(view) : new MemoryMappedViewAccessorExtended(view);
        string? warning = null;

        if (
            pkg
            && ekpfs is null
            && data is null
        )
        {
            byte[] headerBytes = new byte[0x400];

            image.Read(0, headerBytes, 0, headerBytes.Length);

            using MemoryStream headerStream = new(headerBytes, writable: false);
            PFSHeaderModel header = PFSHeaderModel.ReadFromStream(headerStream);

            if (header.Mode.HasFlag(PFS_MODE.Encrypted))
            {
                PKGData package = new PKGReader(file).ReadPKG();
                string candidate = passcode ?? "00000000000000000000000000000000";

                if (package.CheckPasscode(candidate))
                {
                    ekpfs = Crypto.ComputeKeys(package.Header.content_id, candidate, 1);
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

        PFSReader reader = new(image, flags, ekpfs, tweak, data);

        if (inner)
        {
            PFSReaderFile innerFile = reader.GetFile(Constants.FILE_PFS_IMAGE_DAT)
                ?? throw new FileNotFoundException($"The PKG has no inner {Constants.FILE_PFS_IMAGE_DAT}.");

            reader = new(new PFSCReader(innerFile.GetView()));
        }

        PFSReaderFile selected = reader.GetFile(selection)
            ?? throw new FileNotFoundException("The selected path no longer identifies a file in the chosen PFS.");

        string directory = Path.GetDirectoryName(target)
            ?? throw new ArgumentException("The destination must identify a file.", nameof(target));

        string sibling = Path.Combine(directory, $".pfs-export-{Guid.NewGuid():N}.tmp");
        bool ownsSibling = false;

        try
        {
            using (FileStream output = new(sibling, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                ownsSibling = true;

                CopyFile(selected, output, decompress, token);
                output.Flush(flushToDisk: true);
            }

            VerifySource(source);
            RejectLinks(target);
            token.ThrowIfCancellationRequested();

            if (overwrite && File.Exists(target))
            {
                File.Replace(sibling, target, null);
            }
            else
            {
                File.Move(sibling, target, overwrite: false);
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
    /// Copies stored bytes or exactly the PFSC header's declared decompressed length, without padded output tails.
    /// </summary>
    /// <param name="selected">Selected PFS File</param>
    /// <param name="output">New Destination Stream</param>
    /// <param name="decompress">Whether To Decode PFSC Content</param>
    /// <param name="token">Cancellation Token</param>
    private static void CopyFile(
        PFSReaderFile selected,
        Stream output,
        bool decompress,
        CancellationToken token
    )
    {
        long length = selected.Size;

        if (length < 0 || selected.CompressedSize < 0)
        {
            throw new InvalidDataException("The selected file has an invalid size.");
        }

        using IMemoryReader stored = selected.GetView();
        IMemoryReader content = stored;

        if (decompress && selected.Size != selected.CompressedSize)
        {
            if (length < 0x30)
            {
                throw new InvalidDataException("The compressed file is too small to contain a PFSC header.");
            }

            byte[] header = new byte[0x30];

            stored.Read(0, header, 0, header.Length);

            length = System.Buffers.Binary.BinaryPrimitives.ReadInt64LittleEndian(header.AsSpan(0x28));

            if (length < 0)
            {
                throw new InvalidDataException("The PFSC file has an invalid decompressed length.");
            }

            content = new PFSCReader(stored);
        }

        byte[] buffer = new byte[0x10000];
        long position = 0;

        while (position < length)
        {
            token.ThrowIfCancellationRequested();

            int count = (int)Math.Min(length - position, buffer.Length);

            content.Read(position, buffer, 0, count);
            output.Write(buffer, 0, count);

            position += count;
        }
    }

    #endregion Private Methods

}
