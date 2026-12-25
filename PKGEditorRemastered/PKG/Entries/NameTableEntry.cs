using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents the Name Table Entry - the Table of Names for Entries That Have Filenames
/// </summary>
public class NameTableEntry : Entry
{

    #region Fields

    /// <summary>
    /// The Length of the Name Table in Bytes
    /// </summary>
    private int _length = 1;

    /// <summary>
    /// The Dictionary of Names and Their Offsets in the Name Table
    /// </summary>
    private readonly Dictionary<string, int> _names = new()
    {
        {
            string.Empty,
            0
        }
    };

    /// <summary>
    /// The List of Names in the Name Table
    /// </summary>
    private readonly List<string> _nameList = [string.Empty];

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Identifier of the Name Table Entry Type
    /// </summary>
    /// <remarks>
    /// Default value is ENTRY_ID.EntryNames for this class.
    /// </remarks>
    public override ENTRY_ID ID => ENTRY_ID.EntryNames;

    /// <summary>
    /// The Name of the Name Table Entry
    /// </summary>
    public override string? Name => null;

    /// <summary>
    /// The Length of the Name Table Entry in Bytes
    /// </summary>
    public override uint Length => (uint)_length;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Default Constructor, Intended for a New PKG
    /// </summary>
    public NameTableEntry()
    {
    }

    /// <summary>
    /// Constructor Intended to Be Used When Reading From a PKG
    /// </summary>
    /// <param name="names">Entry Names</param>
    public NameTableEntry(List<string> names)
    {
        int len = 0;

        _names = [];

        _nameList = names;

        foreach (string name in names)
        {
            _names.Add(name, len);

            len += name.Length + 1;
        }

        _length = len;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Gets the Offset of a Name, Adding It to the Table If It's Not Here Already
    /// </summary>
    /// <param name="name">Entry Name</param>
    /// <returns>The offset of the entry name</returns>
    public uint GetNameOffset(string? name)
    {
        if (name is null || name.Length == 0)
        {
            return 0;
        }

        if (!_names.TryGetValue(name, out int value))
        {
            _nameList.Add(name);

            value = _length;

            _names[name] = value;

            _length += name.Length + 1;
        }

        return (uint)value;
    }

    /// <summary>
    /// Gets the Name at the Specified Offset
    /// </summary>
    /// <param name="offset">Name Offset</param>
    /// <returns>The name at the offset, or <see langword="null"/> if the offset is not found</returns>
    public string? GetNameAtOffset(uint offset)
    {
        int s = 0;

        foreach (string n in _nameList)
        {
            if (s == offset)
            {
                return n;
            }

            s += n.Length + 1;
        }

        return null;
    }

    /// <summary>
    /// Writes the Name Table To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        foreach (string name in _nameList)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(name);

            stream.Write(bytes, 0, bytes.Length);
            stream.WriteByte(0);
        }
    }

    /// <summary>
    /// Reads a Name Table Entry From a PKG
    /// </summary>
    /// <param name="entryMetadata">Entry Metadata</param>
    /// <param name="stream">PKG Stream</param>
    /// <returns>The read Name Table Entry</returns>
    public static NameTableEntry Read(MetaEntryModel entryMetadata, Stream stream)
    {
        int size = 0;
        List<string> names = [];

        stream.Position = entryMetadata.DataOffset;

        // Read the names until we reach the end of the data size.
        while (size < entryMetadata.DataSize)
        {
            string name = stream.ReadASCIINullTerminated((int)entryMetadata.DataSize);

            names.Add(name);

            size += name.Length + 1;
        }

        return new NameTableEntry(names) {
            EntryMetadata = entryMetadata
        };
    }

    #endregion Public Methods

}
