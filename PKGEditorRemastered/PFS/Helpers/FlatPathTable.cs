using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Builders;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Flat Path Table
/// </summary>
/// <remarks>
/// Maps file-name hashes to inode numbers for lookup by the Orbis OS.
/// </remarks>
/// <param name="hashMap">Path Hash To Inode Number Map</param>
public class FlatPathTable(SortedDictionary<uint, uint> hashMap)
{

    #region Public Methods

    /// <summary>
    /// Has Collision
    /// </summary>
    /// <param name="nodes">Nodes</param>
    /// <returns>Boolean Result</returns>
    public static bool HasCollision(List<PFSNode> nodes)
    {
        HashSet<uint> hashSet = [];

        foreach (PFSNode n in nodes)
        {
            uint hash = HashFunction(n.FullPath());

            if (hashSet.Contains(hash))
            {
                return true;
            }

            _ = hashSet.Add(hash);
        }

        return false;
    }

    /// <summary>
    /// Create
    /// </summary>
    /// <param name="nodes">Nodes</param>
    /// <returns>Flat Path Table And Optional Collision Resolver</returns>
    public static Tuple<FlatPathTable, CollisionResolver?> Create(List<PFSNode> nodes)
    {
        SortedDictionary<uint, uint> hashMap = [];
        Dictionary<uint, List<PFSNode>> nodeMap = [];
        bool collision = false;

        foreach (PFSNode n in nodes)
        {
            uint hash = HashFunction(n.FullPath());

            if (hashMap.ContainsKey(hash))
            {
                hashMap[hash] = 0x80000000;

                nodeMap[hash].Add(n);

                collision = true;
            }
            else
            {
                hashMap[hash] = n.Inode.Number | (
                    n is PFSDirectory
                        ? 0x20000000u
                        : 0u
                );

                nodeMap[hash] = [n];
            }
        }

        if (!collision)
        {
            return new Tuple<FlatPathTable, CollisionResolver?>(new FlatPathTable(hashMap), null);
        }

        uint offset = 0;
        List<List<PFSDirectoryEntryModel>> colEnts = [];

        foreach (KeyValuePair<uint, uint> kv in hashMap.Where(kv => kv.Value == 0x80000000).ToList())
        {
            hashMap[kv.Key] = 0x80000000 | offset;

            List<PFSDirectoryEntryModel> entList = [];

            colEnts.Add(entList);

            foreach (PFSNode node in nodeMap[kv.Key])
            {
                PFSDirectoryEntryModel d = new()
                {
                    InodeNumber = node.Inode.Number,

                    Type = node is PFSDirectory
                        ? DIRECTORY_ENTRY_TYPE.Directory
                        : DIRECTORY_ENTRY_TYPE.File,

                    Name = node.FullPath(),
                };

                entList.Add(d);

                offset += (uint)d.EntSize;
            }

            offset += 0x18;
        }

        return new Tuple<FlatPathTable, CollisionResolver?>(new FlatPathTable(hashMap), new CollisionResolver(colEnts));
    }

    #endregion Public Methods

    #region Fields

    /// <summary>
    /// Hash Map
    /// </summary>
    private readonly SortedDictionary<uint, uint> _hashMap = hashMap;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the serialized path table size.
    /// </summary>
    /// <value>The size in bytes.</value>
    public int Size => _hashMap.Count * 8;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write this file to the stream.
    /// </summary>
    /// <param name="s"></param>
    public void WriteToStream(Stream s)
    {
        foreach (uint hash in _hashMap.Keys)
        {
            s.WriteUInt32LE(hash);
            s.WriteUInt32LE(_hashMap[hash]);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Hashes the given name for the table.
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    private static uint HashFunction(string name)
    {
        uint hash = 0;

        foreach (char c in name)
        {
            hash = char.ToUpper(c) + (31 * hash);
        }

        return hash;
    }

    #endregion Private Methods

}
