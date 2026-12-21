using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The Table of Meta Entries That Points to the Rest of the Entries
/// </summary>
public class MetasEntry : Entry
{

    #region Fields

    /// <summary>
    /// Metadata Entries in the Table
    /// </summary>
    public List<MetaEntryModel> Metas = [];

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the Entry Identifier
    /// </summary>
    /// <value>The metadata table entry identifier.</value>
    public override ENTRY_ID ID => ENTRY_ID.Metas;

    /// <summary>
    /// Gets the Serialized Table Length
    /// </summary>
    /// <value>The length in bytes.</value>
    public override uint Length => (uint)Metas.Count * 32;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Null because the entry has no name.</value>
    public override string? Name => null;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        foreach (MetaEntryModel entry in Metas)
        {
            entry.Write(s);
        }
    }

    #endregion Public Methods

}
