using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System.Text;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// The table of names for entries that have filenames.
/// </summary>
public class NameTableEntry : Entry
{

    #region Constructors

    /// <summary>
    /// Default constructor, intended for a new PKG
    /// </summary>
    public NameTableEntry()
    {
    }

    /// <summary>
    /// Constructor intended to be used when reading from a PKG
    /// </summary>
    public NameTableEntry(
        List<string> names
    )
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

    #region Fields

    /// <summary>
    /// Length
    /// </summary>
    private int _length = 1;

    /// <summary>
    /// Names
    /// </summary>
    private readonly Dictionary<string, int> _names = new() { { string.Empty, 0 } };

    /// <summary>
    /// Name List
    /// </summary>
    private readonly List<string> _nameList = [string.Empty];

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Gets the offset of a name, adding it to the table if it's not here already.
    /// </summary>
    public uint GetOffset(
        string? name
    )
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
    /// Get Name
    /// </summary>
    /// <param name="offset">Offset</param>
    /// <returns>String Result</returns>
    public string? GetName(
        uint offset
    )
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

    #endregion Public Methods

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public override ENTRY_ID ID => ENTRY_ID.EntryNames;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Null because the entry has no name.</value>
    public override string? Name => null;

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Entry length in bytes</value>
    public override uint Length => (uint)_length;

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
        foreach (string k in _nameList)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(k);

            s.Write(bytes, 0, bytes.Length);
            s.WriteByte(0);
        }
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="e">E</param>
    /// <param name="pkg">PKG</param>
    /// <returns>Name Table Entry Result</returns>
    public static NameTableEntry Read(
        MetaEntryModel e,
        Stream pkg
    )
    {
        int sz = 0;
        List<string> names = [];

        pkg.Position = e.DataOffset;

        while (sz < e.DataSize)
        {
            string name = pkg.ReadASCIINullTerminated((int)e.DataSize);

            names.Add(name);

            sz += name.Length + 1;
        }

        return new NameTableEntry(names) { Metadata = e };
    }

    #endregion Public Methods

}
