using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using System;
using System.IO;
using System.Threading;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// FileEntry, Which Lets You Use a Thunk to Write the Entry's Data When It's Needed
/// </summary>
/// <remarks>
/// FileEntry constructor abstraction for any file
/// </remarks>
/// <param name="id">ID of the file entry</param>
/// <param name="writer">Thunk to write the file to a stream</param>
/// <param name="length">Length of the file</param>
public class FileEntry(ENTRY_ID id, Action<Stream> writer, uint length) : Entry
{

    #region Constructors

    /// <summary>
    /// FileEntry Constructor for a File on the Hard Drive
    /// </summary>
    /// <param name="id">Entry ID</param>
    /// <param name="path">Path to the file</param>
    public FileEntry(ENTRY_ID id, string path) : this(
        id,
        s =>
        {
            using FileStream f = File.OpenRead(path);

            f.CopyTo(s);
        },
        (uint)new FileInfo(path).Length
    )
    {
        _filePath = path;
    }

    #endregion Constructors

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
    /// Gets the Entry Identifier
    /// </summary>
    /// <value>The entry identifier.</value>
    public override ENTRY_ID ID { get; } = id;

    /// <summary>
    /// Gets the Entry Name
    /// </summary>
    /// <value>The name associated with the entry identifier.</value>
    public override string Name { get; } = EntryNames.IDToName[id];

    /// <summary>
    /// Gets the Entry Length
    /// </summary>
    /// <value>The length in bytes.</value>
    public override uint Length { get; } = length;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        _writer(s);
    }

    /// <summary>
    /// Writes File-Backed Entries in Chunks While Honoring Cancellation
    /// </summary>
    /// <param name="s">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public override void Write(Stream s, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_filePath is null)
        {
            _writer(s);
            cancellationToken.ThrowIfCancellationRequested();

            return;
        }

        byte[] buffer = new byte[Constants.HEX_10000];

        using FileStream source = File.OpenRead(_filePath);

        int bytesRead;

        while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            s.Write(buffer, 0, bytesRead);
        }
    }

    #endregion Public Methods

}
