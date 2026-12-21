using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Builders;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PKGEditorRemastered.PFS.Helpers;

/// <summary>
/// Represents a Flat Path Table That Maps Path Hashes to Node Identifiers
/// </summary>
/// <remarks>The table is serialized as pairs of 32-bit hash and identifier values.</remarks>
/// <param name="hashMap">The mapping of path hashes to node identifiers.</param>
public class FlatPathTable(SortedDictionary<uint, uint> hashMap)
{

    #region Fields

    /// <summary>
    /// Stores the Mapping of Hash Values to Identifiers
    /// </summary>
    private readonly SortedDictionary<uint, uint> _hashMap = hashMap;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Size of the Hash Map in Bytes
    /// </summary>
    public int Size => _hashMap.Count * 8;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Determines Whether Multiple PFS Nodes Produce the Same Hash
    /// </summary>
    /// <param name="nodes">PFS Nodes</param>
    /// <returns>true if a hash is duplicated; otherwise, false.</returns>
    public static bool HasCollision(List<PFSNode> nodes)
    {
        HashSet<uint> hashSet = [];

        foreach (PFSNode node in nodes)
        {
            uint hash = HashFunction(node.FullPath());

            if (hashSet.Contains(hash))
            {
                return true;
            }

            _ = hashSet.Add(hash);
        }

        return false;
    }

    /// <summary>
    /// Creates a Flat Path Table From the Specified PFS Nodes
    /// </summary>
    /// <remarks>
    /// Returns a collision resolver when multiple nodes have the same hash.
    /// </remarks>
    /// <param name="nodes">PFS Nodes</param>
    /// <returns>A tuple containing the flat path table and an optional collision resolver.</returns>
    public static Tuple<FlatPathTable, CollisionResolver?> Create(List<PFSNode> nodes)
    {
        SortedDictionary<uint, uint> hashMap = [];
        Dictionary<uint, List<PFSNode>> nodeMap = [];
        bool collision = false;

        foreach (PFSNode node in nodes)
        {
            uint hash = HashFunction(node.FullPath());

            if (hashMap.ContainsKey(hash))
            {
                hashMap[hash] = Constants.HEX_80000000;

                nodeMap[hash].Add(node);

                collision = true;
            }
            else
            {
                hashMap[hash] = node.Inode.Index | (
                    node is PFSDirectory
                        ? 0x20000000u
                        : Constants.UINT32_ZERO
                );

                nodeMap[hash] = [node];
            }
        }

        if (!collision)
        {
            return new Tuple<FlatPathTable, CollisionResolver?>(new FlatPathTable(hashMap), null);
        }

        uint offset = 0;
        List<List<PFSDirectoryEntryModel>> directoryEntries = [];

        foreach (
            KeyValuePair<uint, uint> nodeHash in hashMap.Where(kv =>
                kv.Value == Constants.HEX_80000000
            ).ToList()
        )
        {
            hashMap[nodeHash.Key] = Constants.HEX_80000000 | offset;

            List<PFSDirectoryEntryModel> dirEntries = [];

            directoryEntries.Add(dirEntries);

            foreach (PFSNode node in nodeMap[nodeHash.Key])
            {
                PFSDirectoryEntryModel dirEntry = new() {
                    InodeNumber = node.Inode.Index,

                    Type = node is PFSDirectory
                        ? DIRECTORY_ENTRY_TYPE.Directory
                        : DIRECTORY_ENTRY_TYPE.File,

                    Name = node.FullPath(),
                };

                dirEntries.Add(dirEntry);

                offset += (uint)dirEntry.Size;
            }

            offset += Constants.HEX_18;
        }

        return new Tuple<FlatPathTable, CollisionResolver?>(
            new FlatPathTable(hashMap),
            new CollisionResolver(directoryEntries)
        );
    }

    /// <summary>
    /// Writes the Hash Map Entries to the Specified Stream as Little-Endian 32-Bit Key and Value Pairs
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WriteToStream(Stream stream)
    {
        foreach (uint hash in _hashMap.Keys)
        {
            stream.WriteUnsignedInt(hash, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            stream.WriteUnsignedInt(_hashMap[hash], BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Calculates a Case-Insensitive 32-Bit Hash for a Name
    /// </summary>
    /// <remarks>
    /// Characters are converted to uppercase before the hash is calculated.
    /// </remarks>
    /// <param name="name">Name to Hash</param>
    /// <returns>The calculated 32-bit hash.</returns>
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
