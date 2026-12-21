using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PFS.Models;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Collision Resolver
/// </summary>
public class CollisionResolver
{

    #region Fields

    /// <summary>
    /// Stores Directory Entries Grouped Into Lists
    /// </summary>
    private readonly List<List<PFSDirectoryEntryModel>> _directoryEntries;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Size of the Collision Resolver in Bytes, Calculated Based on the Sizes of the Directory Entries
    /// and Additional Padding
    /// </summary>
    public int Size { get; }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Constructor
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
                size += dirEntry.Size;
            }

            size += Constants.HEX_18;
        }

        Size = size;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes All Directory Entries and Their Associated Padding to the Specified Stream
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
