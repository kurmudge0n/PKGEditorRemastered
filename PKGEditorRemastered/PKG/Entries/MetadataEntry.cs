using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents the Metadata Entry - the Table of Meta Entries That Points to the Rest of the Entries
/// </summary>
public class MetadataEntry : Entry
{

    #region Fields

    /// <summary>
    /// Metadata Entries in the Table
    /// </summary>
    public List<MetaEntryModel> Metadata = [];

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Identifier of the Metadata Table Entry
    /// </summary>
    public override ENTRY_ID ID => ENTRY_ID.Metas;

    /// <summary>
    /// The Serialized Metadata Table Length in Bytes
    /// </summary>
    public override uint Length => (uint)Metadata.Count * 32;

    /// <summary>
    /// The Name of the Metadata Table Entry
    /// </summary>
    public override string? Name => null;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Writes the Metadata Entry Table To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        foreach (MetaEntryModel entry in Metadata)
        {
            entry.Write(stream);
        }
    }

    #endregion Public Methods

}
