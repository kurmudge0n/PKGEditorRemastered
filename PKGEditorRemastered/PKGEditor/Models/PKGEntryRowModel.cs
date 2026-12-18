using PKGEditorRemastered.PKG.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Read-only package entry cells with numeric values for sorting.
/// </summary>
/// <param name="entry">Package Entry</param>
public sealed class PKGEntryRowModel(
    MetaEntryModel entry
)
{

    #region Properties

    /// <summary>
    /// Original Package Entry For Preview And Extraction
    /// </summary>
    public MetaEntryModel Entry { get; } = entry;

    /// <summary>
    /// Entry identifier text.
    /// </summary>
    public string ID { get; } = entry.ID.ToString();

    /// <summary>
    /// Numeric identifier.
    /// </summary>
    public uint IDValue { get; } = (uint)entry.ID;

    /// <summary>
    /// Entry size in bytes.
    /// </summary>
    public uint Size { get; } = entry.DataSize;

    /// <summary>
    /// Package byte offset.
    /// </summary>
    public uint Offset { get; } = entry.DataOffset;

    /// <summary>
    /// Whether the entry is encrypted.
    /// </summary>
    public bool Encrypted { get; } = entry.Encrypted;

    /// <summary>
    /// Encryption key index.
    /// </summary>
    public uint Key { get; } = entry.KeyIndex;

    #endregion Properties

}
