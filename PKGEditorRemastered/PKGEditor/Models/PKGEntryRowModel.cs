using PKGEditorRemastered.PKG.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Read-Only Package Entry Cells with Numeric Values for Sorting
/// </summary>
/// <param name="entry">Package Entry</param>
public sealed class PKGEntryRowModel(
    MetaEntryModel entry
)
{

    #region Properties

    /// <summary>
    /// Original Package Entry for Preview and Extraction
    /// </summary>
    public MetaEntryModel Entry { get; } = entry;

    /// <summary>
    /// Entry Identifier Text
    /// </summary>
    public string ID { get; } = entry.ID.ToString();

    /// <summary>
    /// Numeric Identifier
    /// </summary>
    public uint IDValue { get; } = (uint)entry.ID;

    /// <summary>
    /// Entry Size in Bytes
    /// </summary>
    public uint Size { get; } = entry.DataSize;

    /// <summary>
    /// Package Byte Offset
    /// </summary>
    public uint Offset { get; } = entry.DataOffset;

    /// <summary>
    /// Whether the Entry Is Encrypted
    /// </summary>
    public bool Encrypted { get; } = entry.Encrypted;

    /// <summary>
    /// Encryption Key Index
    /// </summary>
    public uint Key { get; } = entry.KeyIndex;

    #endregion Properties

}
