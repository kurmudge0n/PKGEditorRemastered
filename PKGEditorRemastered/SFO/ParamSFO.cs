using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.SFO.Enums;
using PKGEditorRemastered.SFO.Models;
using System.Text;

namespace PKGEditorRemastered.SFO;

/// <summary>
/// Param SFO
/// </summary>
public class ParamSFO
{

    #region Properties

    /// <summary>
    /// Array index access to the SFO file.
    /// Setting a value to null removes it from the SFO.
    /// When getting a value, if a value with the given key doesn't exist, null is returned.
    /// If the name of the value doesn't match the name given to the indexer, the value's name is updated.
    /// </summary>
    /// <param name="name">The key of the entry to get/set</param>
    /// <value>The value, or null if it does not exist.</value>
    public ValueModel? this[string name]
    {
        get { return GetValueByName(name); }
        set
        {
            if (GetValueByName(name) is ValueModel v)
            {
                _ = Values.Remove(v);
            }

            if (value is not null)
            {
                if (value.Name != name)
                {
                    value.Name = name;
                }

                Values.Add(value);
                Values.Sort((v1, v2) => v1.Name.CompareTo(v2.Name));
            }
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Sets or updates an entry with the given key name.
    /// </summary>
    public ValueModel? SetValue(
        string key,
        SFO_ENTRY_TYPE type,
        string @value,
        int maxLength = 4
    )
    {
        ValueModel? v = ValueModel.Create(key, type, @value, maxLength);

        this[key] = v;

        return v;
    }

    #endregion Public Methods

    #region Properties

    /// <summary>
    /// Values
    /// </summary>
    public List<ValueModel> Values;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Param SFO
    /// </summary>
    public ParamSFO()
    {
        Values = [];
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Get Value By Name
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>Value Model Result, or null if absent</returns>
    public ValueModel? GetValueByName(string name)
    {
        foreach (ValueModel v in Values)
        {
            if (v.Name == name)
            {
                return v;
            }
        }

        return null;
    }

    /// <summary>
    /// From Stream
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>Param SFO Result</returns>
    public static ParamSFO FromStream(Stream s)
    {
        ParamSFO ret = new();
        long start = s.Position;

        if (s.Length - start < 4)
        {
            throw new InvalidDataException("The SFO signature is missing or truncated.");
        }

        if (s.ReadUInt32BE() == 0x53434543)
        {
            start += 0x800;
        }

        if (s.Length - start < 0x14)
        {
            throw new InvalidDataException("The SFO header is incomplete.");
        }

        s.Position = start;

        if (s.ReadUInt32BE() != 0x00505346)
        {
            throw new InvalidDataException("File is missing SFO magic");
        }

        s.Position = start + 8;

        int keyTableStart = s.ReadInt32LE();
        int dataTableStart = s.ReadInt32LE();
        int numValues = s.ReadInt32LE();

        long length = s.Length - start;

        if (
            numValues < 0
            || keyTableStart < 0x14L + (0x10L * numValues)
            || dataTableStart < keyTableStart
            || dataTableStart > length
        )
        {
            throw new InvalidDataException("The SFO index or string tables are incomplete or invalid.");
        }

        for (int value = 0; value < numValues; value++)
        {
            s.Position = (value * 0x10L) + 0x14 + start;

            ushort keyOffset = s.ReadUInt16LE();
            SFO_ENTRY_TYPE format = (SFO_ENTRY_TYPE)s.ReadUInt16LE();
            int len = s.ReadInt32LE();
            int maxLen = s.ReadInt32LE();
            uint dataOffset = s.ReadUInt32LE();

            long dataStart = (long)dataTableStart + dataOffset;

            int keyLength = dataTableStart - keyTableStart - keyOffset;

            if (
                keyLength <= 0
                || len < 0
                || maxLen < len
                || dataStart > length
                || maxLen > length - dataStart
                || (format == SFO_ENTRY_TYPE.Integer && len != sizeof(int))
            )
            {
                throw new InvalidDataException($"SFO entry {value} has incomplete or invalid key/value data.");
            }

            s.Position = start + keyTableStart + keyOffset;

            string name = s.ReadASCIINullTerminated(keyLength);

            if (name.Length == keyLength)
            {
                throw new InvalidDataException($"SFO entry {value} has an unterminated key.");
            }

            s.Position = start + dataStart;

            switch (format)
            {
                case SFO_ENTRY_TYPE.Integer:
                    ret.Values.Add(new IntegerValueModel(name, s.ReadInt32LE()));
                    break;
                case SFO_ENTRY_TYPE.UTF8:
                    ret.Values.Add(
                        new UTF8ValueModel(
                            name,
                            Encoding.UTF8.GetString(
                                s.ReadBytes(
                                    len > 0
                                        ? len - 1
                                        : len
                                )
                            ),
                            maxLen
                        )
                    );

                    break;
                case SFO_ENTRY_TYPE.UTF8Special:
                    ret.Values.Add(new UTF8SpecialValueModel(name, Encoding.UTF8.GetString(s.ReadBytes(len)), maxLen));
                    break;
                default:
                    throw new InvalidDataException($"Unknown SFO type: {(ushort)format:X4}");
            }
        }

        return ret;
    }

    #endregion Public Methods

    #region Properties

    /// <summary>
    /// Gets the key table offset.
    /// </summary>
    /// <value>The offset in bytes.</value>
    private int KeyTableOffset => 0x14 + (Values.Count * Constants.HEX_10);

    /// <summary>
    /// Gets the serialized file size.
    /// </summary>
    /// <value>The size in bytes.</value>
    public int FileSize => CalcSize().Item2;

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Calculates the sorted key-table and data-table offsets and the total file size.
    /// </summary>
    /// <returns>Key Table Offset And Total File Size</returns>
    private Tuple<int, int> CalcSize()
    {
        int keyTableSize = 0x0;
        int dataSize = 0x0;

        Values.Sort((v1, v2) => v1.Name.CompareTo(v2.Name));

        foreach (ValueModel v in Values)
        {
            keyTableSize += v.Name.Length + 1;

            dataSize += v.MaxLength;
        }

        int dataTableOffset = KeyTableOffset + keyTableSize;

        if (dataTableOffset % 4 != 0)
        {
            dataTableOffset += 4 - (dataTableOffset % 4);
        }

        return Tuple.Create(dataTableOffset, dataSize + dataTableOffset);
    }

    #endregion Private Methods

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public void Write(Stream s)
    {
        Tuple<int, int> size = CalcSize();
        int dataTableOffset = size.Item1;
        int fileSize = size.Item2;

        s.SetLength(0);
        s.SetLength(fileSize);
        s.WriteInt32BE(0x00505346); // " PSF" magic
        s.WriteInt32LE(0x101); // Version?
        s.WriteInt32LE(KeyTableOffset);
        s.WriteInt32LE(dataTableOffset);
        s.WriteInt32LE(Values.Count);

        int keyOffset = 0, dataOffset = 0, index = 0;

        foreach (ValueModel v in Values)
        {
            s.Position = 0x14 + Constants.HEX_10 * index++;

            s.WriteUInt16LE((ushort)keyOffset);
            s.WriteUInt16LE((ushort)v.Type);
            s.WriteInt32LE(v.Length);
            s.WriteInt32LE(v.MaxLength);
            s.WriteInt32LE(dataOffset);

            s.Position = KeyTableOffset + keyOffset;

            s.Write(Encoding.ASCII.GetBytes(v.Name), 0, v.Name.Length);
            s.WriteByte(0);

            s.Position = dataTableOffset + dataOffset;

            byte[] val = v.ToByteArray();

            s.Write(val, 0, val.Length);

            keyOffset += v.Name.Length + 1;

            dataOffset += v.MaxLength;
        }
    }

    /// <summary>
    /// Serialize
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public byte[] Serialize()
    {
        using MemoryStream s = new();

        Write(s);

        return s.ToArray();
    }

    /// <summary>
    /// Deserialize
    /// </summary>
    /// <param name="file">File</param>
    /// <returns>Param SFO Result</returns>
    public static ParamSFO Deserialize(byte[] file)
    {
        using MemoryStream ms = new(file);

        return FromStream(ms);
    }

    #endregion Public Methods

    #region Properties

    /// <summary>
    /// Default AC
    /// </summary>
    /// <value>Default AC Param SFO</value>
    public static ParamSFO DefaultAC { get; set; } = new()
    {
        Values =
        [
            new IntegerValueModel("ATTRIBUTE", 0),
            new UTF8ValueModel("CATEGORY", "ac", 4),
            new UTF8ValueModel("CONTENT_ID", "AA0000-BBBB00000_00-ZZZZZZZZZZZZZZZZ", 48),
            new UTF8ValueModel("FORMAT", "obs", 4),
            new UTF8ValueModel("TITLE", "Title", 128),
            new UTF8ValueModel("TITLE_ID", "BBBB00000", 12),
            new UTF8ValueModel("VERSION", "01.00", 8),
        ]
    };

    /// <summary>
    /// Default GD
    /// </summary>
    /// <value>Default GD Param SFO</value>
    public static ParamSFO DefaultGD { get; set; } = new()
    {
        Values =
        [
            new IntegerValueModel("APP_TYPE", 4),
            new UTF8ValueModel("APP_VER", "01.00", 8),
            new IntegerValueModel("ATTRIBUTE", 0),
            new UTF8ValueModel("CATEGORY", "gd", 4),
            new UTF8ValueModel("CONTENT_ID", "AA0000-BBBB00000_00-ZZZZZZZZZZZZZZZZ", 48),
            new IntegerValueModel("DOWNLOAD_DATA_SIZE", 0),
            new UTF8ValueModel("FORMAT", "obs", 4),
            new IntegerValueModel("PARENTAL_LEVEL", 1),
            new UTF8ValueModel("TITLE", "Title", 128),
            new UTF8ValueModel("TITLE_ID", "BBBB00000", 12),
            new IntegerValueModel("SYSTEM_VER", 0),
            new UTF8ValueModel("VERSION", "01.00", 8),
        ]
    };

    #endregion Properties

}
