using Microsoft.Win32.SafeHandles;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Validates and Combines Numbered Package Parts
/// </summary>
internal static partial class MergePKGPartsService
{
    /// <summary>
    /// Rejects Batch Destinations That Would Replace Any Selected Package's Parts
    /// </summary>
    /// <param name="jobs">Selected Sources And Destinations</param>
    internal static void ValidateCombineDestinations(List<(string Source, string Output)> jobs)
    {
        foreach ((string source, string _) in jobs)
        {
            string directory = Path.GetDirectoryName(source)
                ?? throw new InvalidDataException("Missing input directory.");

            string prefix = Path.GetFileName(source)[..^5];

            foreach (string part in Directory.EnumerateFiles(directory, "*.pkg"))
            {
                string name = Path.GetFileName(part);

                if (
                    !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                    || !int.TryParse(name[prefix.Length..^4], out _)
                )
                {
                    continue;
                }

                using SafeFileHandle handle = File.OpenHandle(part, FileMode.Open, FileAccess.Read, FileShare.Read);

                foreach ((string _, string output) in jobs)
                {
                    bool samePath = string.Equals(
                        Path.GetFullPath(part),
                        Path.GetFullPath(output),
                        StringComparison.OrdinalIgnoreCase
                    );

                    if (
                        samePath
                        || File.Exists(output)
                        && SameFile(handle, output)
                    )
                    {
                        throw new IOException("A batch output must not overwrite any selected package's source parts.");
                    }
                }
            }
        }
    }

    /// <summary>
    /// Validates and Combines Every Numbered Part Without Modifying the Inputs
    /// </summary>
    /// <param name="source">First Part</param>
    /// <param name="output">Output Path</param>
    /// <param name="progress">Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    internal static void CombineParts(
        string source,
        string output,
        IProgress<(string File, int Completed, int Total, double Fraction)> progress,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        string prefix = source[..^6];
        string directory = Path.GetDirectoryName(source) ?? throw new InvalidDataException("Missing input directory.");
        string baseName = Path.GetFileName(prefix);
        SortedDictionary<int, string> parts = [];

        foreach (string path in Directory.EnumerateFiles(directory))
        {
            cancellationToken.ThrowIfCancellationRequested();

            string name = Path.GetFileName(path);

            if (
                !name.StartsWith($"{baseName}_", StringComparison.OrdinalIgnoreCase)
                || !name.EndsWith(".pkg", StringComparison.OrdinalIgnoreCase)
            )
            {
                continue;
            }

            string number = name[(baseName.Length + 1)..^4];

            if (number.Length == 0 || !number.All(char.IsAsciiDigit))
            {
                continue;
            }

            if (
                !int.TryParse(number, out int index)
                || !string.Equals(number, index.ToString(), StringComparison.Ordinal)
                || !parts.TryAdd(index, path)
            )
            {
                throw new InvalidDataException($"Invalid or duplicate part number: {name}");
            }
        }

        if (
            parts.Count < 2
            || !parts.TryGetValue(0, out string? first)
            || !string.Equals(Path.GetFullPath(first), source, StringComparison.OrdinalIgnoreCase)
        )
        {
            throw new InvalidDataException("At least two contiguous parts beginning with part 0 are required.");
        }

        List<FileStream> streams = [];
        string destination = Path.GetFullPath(output);
        string? staged = null;

        try
        {
            long total = 0;
            int expected = 0;

            foreach ((int index, string path) in parts)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (index != expected++)
                {
                    throw new InvalidDataException($"Missing part {expected - 1}.");
                }

                FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);

                streams.Add(stream);

                if (stream.Length == 0)
                {
                    throw new InvalidDataException($"Part {index} is empty.");
                }

                total = checked(total + stream.Length);

                if (
                    string.Equals(Path.GetFullPath(path), destination, StringComparison.OrdinalIgnoreCase)
                    || (
                        File.Exists(destination)
                        && SameFile(stream.SafeFileHandle, destination)
                    )
                )
                {
                    throw new InvalidDataException("The output must not be a source part or an alias of one.");
                }
            }

            HeaderModel header = new PKGReader(streams[0]).ReadPackageHeader();

            if (header.PackageSize > long.MaxValue || (long)header.PackageSize != total)
            {
                string message = $"Parts total {total:N0} bytes; the PKG declares {header.PackageSize:N0} bytes.";

                throw new InvalidDataException(message);
            }

            string outputDirectory = Path.GetDirectoryName(destination)
                ?? throw new InvalidDataException("Missing output directory.");

            staged = Path.Combine(outputDirectory, $".{Guid.NewGuid():N}.pkgpart");

            using (FileStream target = new(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                byte[] buffer = new byte[1024 * 1024];
                long copied = 0;
                long lastReported = 0;

                int completedParts = 0;

                foreach (FileStream stream in streams)
                {
                    stream.Position = 0;
                    progress.Report((Path.GetFileName(stream.Name), completedParts + 1, streams.Count, (double)copied / total));

                    int count;

                    while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        target.Write(buffer, 0, count);

                        copied += count;

                        if (copied - lastReported >= 8 * 1024 * 1024 || copied == total)
                        {
                            progress.Report((
                                Path.GetFileName(stream.Name),
                                completedParts + 1,
                                streams.Count,
                                (double)copied / total
                            ));

                            lastReported = copied;
                        }
                    }

                    completedParts++;
                }

                if (copied != total)
                {
                    throw new IOException("A source part changed during the copy.");
                }

                target.Flush(true);
            }

            // Recheck identity immediately before publication; renaming never writes through a hard link.
            foreach (FileStream stream in streams)
            {
                if (File.Exists(destination) && SameFile(stream.SafeFileHandle, destination))
                {
                    throw new InvalidDataException("The output refers to a source part.");
                }
            }

            cancellationToken.ThrowIfCancellationRequested();

            File.Move(staged, destination, true);

            staged = null;
        }
        finally
        {
            foreach (FileStream stream in streams)
            {
                stream.Dispose();
            }

            if (staged is not null && File.Exists(staged))
            {
                File.Delete(staged);
            }
        }
    }

    /// <summary>
    /// Compares Windows File Identities, Including Hard Links and Directory Aliases
    /// </summary>
    /// <param name="source">Source Handle</param>
    /// <param name="path">Destination Path</param>
    /// <returns>Whether Both Paths Identify The Same File</returns>
    private static bool SameFile(SafeFileHandle source, string path)
    {
        using SafeFileHandle destination = File.OpenHandle(
            path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete
        );

        byte[] sourceId = new byte[24];
        byte[] destinationId = new byte[24];

        if (
            !GetFileInformationByHandleEx(source, 18, sourceId, sourceId.Length)
            || !GetFileInformationByHandleEx(destination, 18, destinationId, destinationId.Length)
        )
        {
            throw new IOException(
                "Unable to verify output file identity.",
                Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error())
            );
        }

        return sourceId.AsSpan().SequenceEqual(destinationId);
    }

    /// <summary>
    /// Reads the Windows FILE_ID_INFO Structure
    /// </summary>
    /// <param name="handle">File Handle</param>
    /// <param name="informationClass">Information Class</param>
    /// <param name="information">Output Buffer</param>
    /// <param name="size">Buffer Size</param>
    /// <returns>Whether The Call Succeeded</returns>
    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetFileInformationByHandleEx(
        SafeFileHandle handle,
        int informationClass,
        [Out] byte[] information,
        int size
    );
}
