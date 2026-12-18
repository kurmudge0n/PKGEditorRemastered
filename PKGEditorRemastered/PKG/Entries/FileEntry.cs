using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// FileEntry, which lets you use a thunk to write the entry's data when it's needed.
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
    /// FileEntry constructor for a file on the hard drive
    /// </summary>
    /// <param name="id">Entry ID</param>
    /// <param name="path">Path to the file</param>
    public FileEntry(
        ENTRY_ID id,
        string path
    ) : this(
        id,
        s =>
        {
            using FileStream f = File.OpenRead(path);

            f.CopyTo(s);
        },
        (uint)new FileInfo(path).Length
    )
    {
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Writes the entry data.
    /// </summary>
    private readonly Action<Stream> _writer = writer;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the entry identifier.
    /// </summary>
    /// <value>The entry identifier.</value>
    public override ENTRY_ID ID { get; } = id;

    /// <summary>
    /// Gets the entry name.
    /// </summary>
    /// <value>The name associated with the entry identifier.</value>
    public override string Name { get; } = EntryNames.IDToName[id];

    /// <summary>
    /// Gets the entry length.
    /// </summary>
    /// <value>The length in bytes.</value>
    public override uint Length { get; } = length;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(
        Stream s
    ) => _writer(s);

    #endregion Public Methods

}
