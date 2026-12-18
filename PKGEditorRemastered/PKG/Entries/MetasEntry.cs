using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The table of meta entries that points to the rest of the entries.
/// </summary>
public class MetasEntry : Entry
{

    #region Fields

    /// <summary>
    /// Metadata entries in the table.
    /// </summary>
    public List<MetaEntryModel> Metas = [];

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the entry identifier.
    /// </summary>
    /// <value>The metadata table entry identifier.</value>
    public override ENTRY_ID ID => ENTRY_ID.Metas;

    /// <summary>
    /// Gets the serialized table length.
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
    public override void Write(
        Stream s
    )
    {
        foreach (MetaEntryModel entry in Metas)
        {
            entry.Write(s);
        }
    }

    #endregion Public Methods

}
