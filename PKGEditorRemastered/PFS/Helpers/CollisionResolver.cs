using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Collision Resolver
/// </summary>
public class CollisionResolver
{

    #region Properties

    /// <summary>
    /// Gets the serialized resolver size.
    /// </summary>
    /// <value>The size in bytes.</value>
    public int Size { get; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Collision Resolver
    /// </summary>
    /// <param name="ents">Ents</param>
    public CollisionResolver(List<List<PFSDirectoryEntryModel>> ents)
    {
        _entries = ents;

        int size = 0;

        foreach (List<PFSDirectoryEntryModel> l in ents)
        {
            foreach (PFSDirectoryEntryModel e in l)
            {
                size += e.EntSize;
            }

            size += 0x18;
        }

        Size = size;
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Entries
    /// </summary>
    private readonly List<List<PFSDirectoryEntryModel>> _entries;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public void WriteToStream(Stream s)
    {
        foreach (List<PFSDirectoryEntryModel> d in _entries)
        {
            foreach (PFSDirectoryEntryModel e in d)
            {
                e.WriteToStream(s);
            }

            s.Position += 0x18;
        }
    }

    #endregion Public Methods

}
