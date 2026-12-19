using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Collision Resolver
/// </summary>
public class CollisionResolver
{

    #region Fields

    /// <summary>
    /// Stores directory entries grouped into lists.
    /// </summary>
    private readonly List<List<PFSDirectoryEntryModel>> _directoryEntries;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The size of the collision resolver in bytes, calculated based on the sizes of the directory entries
    /// and additional padding.
    /// </summary>
    public int Size { get; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="directoryEntries">A list of lists containing PFSDirectoryEntryModel objects.</param>
    public CollisionResolver(List<List<PFSDirectoryEntryModel>> directoryEntries)
    {
        _directoryEntries = directoryEntries;

        int size = 0;

        // Calculate the total size of all directory entries and add padding for each group of entries.
        foreach (List<PFSDirectoryEntryModel> dirEntries in directoryEntries)
        {
            foreach (PFSDirectoryEntryModel dirEntry in dirEntries)
            {
                size += dirEntry.EntSize;
            }

            size += Constants.HEX_18;
        }

        Size = size;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes all directory entries and their associated padding to the specified stream.
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WriteToStream(Stream stream)
    {
        // Write each directory entry to the stream, followed by padding for each group of entries.
        foreach (List<PFSDirectoryEntryModel> dirEntries in _directoryEntries)
        {
            foreach (PFSDirectoryEntryModel dirEntry in dirEntries)
            {
                dirEntry.WriteToStream(stream);
            }

            stream.Position += Constants.HEX_18;
        }
    }

    #endregion Public Methods

}
