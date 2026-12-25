using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using System;
using System.IO;
using System.Threading;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a PKG Entry Whose Data Is Written by a Thunk When Needed
/// </summary>
/// <remarks>
/// The entry can be backed by a file on disk, in which case the file is read and written in chunks.
/// </remarks>
/// <param name="id">Entry Identifier</param>
/// <param name="writer">Callback That Writes the Entry Data</param>
/// <param name="length">Entry Length in Bytes</param>
public class FileEntry(
    ENTRY_ID id,
    Action<Stream> writer,
    uint length
) : Entry
{

    #region Fields

    /// <summary>
    /// Writes the Entry Data
    /// </summary>
    private readonly Action<Stream> _writer = writer;

    /// <summary>
    /// Physical File Path When This Entry Is Backed by a File
    /// </summary>
    private readonly string? _filePath;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Identifier of the File Entry
    /// </summary>
    public override ENTRY_ID ID { get; } = id;

    /// <summary>
    /// The Name of the File Entry
    /// </summary>
    public override string Name { get; } = EntryNames.IDToName[id];

    /// <summary>
    /// The Length of the File Entry in Bytes
    /// </summary>
    public override uint Length { get; } = length;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// FileEntry Constructor for a File on the Hard Drive
    /// </summary>
    /// <param name="id">Entry ID</param>
    /// <param name="path">Path to the file</param>
    public FileEntry(ENTRY_ID id, string path) : this(
        id,
        s => {
            using FileStream f = File.OpenRead(path);
            f.CopyTo(s);
        },
        (uint)new FileInfo(path).Length
    )
    {
        _filePath = path;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes the Entry Data To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        _writer(stream);
    }

    /// <summary>
    /// Writes File-Backed Entries in Chunks While Honoring Cancellation
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public override void Write(Stream stream, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_filePath is null)
        {
            _writer(stream);
            cancellationToken.ThrowIfCancellationRequested();

            return;
        }

        // Read and write the file in chunks to avoid loading the entire file into memory.
        byte[] buffer = new byte[Constants.HEX_10000];

        using FileStream source = File.OpenRead(_filePath);

        int bytesRead;

        // Read from the source file and write to the destination stream in chunks.
        while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            stream.Write(buffer, 0, bytesRead);
        }
    }

    #endregion Public Methods

}
