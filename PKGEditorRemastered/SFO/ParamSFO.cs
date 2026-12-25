using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.SFO.Enums;
using PKGEditorRemastered.SFO.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.SFO;

/// <summary>
/// Param SFO
/// </summary>
public class ParamSFO
{

    #region Properties

    /// <summary>
    /// Array Index Access to the SFO File
    /// </summary>
    /// <remarks>
    /// Setting a value to null removes it from the SFO.
    /// When getting a value, if a value with the given key doesn't exist, null is returned.
    /// If the name of the value doesn't match the name given to the indexer, the value's name is updated.
    /// </remarks>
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
    /// Sets or Updates an Entry with the Given Key Name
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
    /// Get Value by Name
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

        if (s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG) == 0x53434543)
        {
            start += 0x800;
        }

        if (s.Length - start < Constants.HEX_14)
        {
            throw new InvalidDataException("The SFO header is incomplete.");
        }

        s.Position = start;

        if (s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG) != Constants.HEX_505346)
        {
            throw new InvalidDataException("File is missing SFO magic");
        }

        s.Position = start + 8;

        int keyTableStart = s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        int dataTableStart = s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        int numValues = s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        long length = s.Length - start;

        if (
            numValues < 0
            || keyTableStart < Constants.HEX_14L + (Constants.HEX_10L * numValues)
            || dataTableStart < keyTableStart
            || dataTableStart > length
        )
        {
            throw new InvalidDataException("The SFO index or string tables are incomplete or invalid.");
        }

        for (int value = 0; value < numValues; value++)
        {
            s.Position = (value * Constants.HEX_10L) + Constants.HEX_14 + start;

            ushort keyOffset = s.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
            SFO_ENTRY_TYPE format = (SFO_ENTRY_TYPE)s.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
            int len = s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            int maxLen = s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            uint dataOffset = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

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
                    ret.Values.Add(
                        new IntegerValueModel(name, s.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE))
                    );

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
    /// Gets the Key Table Offset
    /// </summary>
    /// <value>The offset in bytes.</value>
    private int KeyTableOffset => Constants.HEX_14 + (Values.Count * Constants.HEX_10);

    /// <summary>
    /// Gets the Serialized File Size
    /// </summary>
    /// <value>The size in bytes.</value>
    public int FileSize => CalcSize().Item2;

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Calculates the Sorted Key-Table and Data-Table Offsets and the Total File Size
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
    /// <param name="stream">Stream</param>
    public void Write(Stream stream)
    {
        Tuple<int, int> size = CalcSize();
        int dataTableOffset = size.Item1;
        int fileSize = size.Item2;

        stream.SetLength(0);
        stream.SetLength(fileSize);
        stream.WriteSignedInt(Constants.HEX_505346, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG); // " PSF" magic
        stream.WriteSignedInt(Constants.HEX_101, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE); // Version?
        stream.WriteSignedInt(KeyTableOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(dataTableOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Values.Count, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        int keyOffset = 0, dataOffset = 0, index = 0;

        foreach (ValueModel v in Values)
        {
            stream.Position = Constants.HEX_14 + Constants.HEX_10 * index++;

            stream.WriteUnsignedInt((ushort)keyOffset, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
            stream.WriteUnsignedInt((ushort)v.Type, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
            stream.WriteSignedInt(v.Length, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            stream.WriteSignedInt(v.MaxLength, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            stream.WriteSignedInt(dataOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

            stream.Position = KeyTableOffset + keyOffset;

            stream.Write(Encoding.ASCII.GetBytes(v.Name), 0, v.Name.Length);
            stream.WriteByte(0);

            stream.Position = dataTableOffset + dataOffset;

            byte[] val = v.ToByteArray();

            stream.Write(val, 0, val.Length);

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
    public static ParamSFO DefaultAC { get; set; } = new() {
        Values =
        [
            new IntegerValueModel(Constants.SFO_KEY_ATTRIBUTE, 0),
            new UTF8ValueModel(Constants.SFO_KEY_CATEGORY, "ac", 4),
            new UTF8ValueModel(Constants.SFO_KEY_CONTENT_ID, "AA0000-BBBB00000_00-ZZZZZZZZZZZZZZZZ", 48),
            new UTF8ValueModel(Constants.SFO_KEY_FORMAT, "obs", 4),
            new UTF8ValueModel(Constants.SFO_KEY_TITLE, "Title", 128),
            new UTF8ValueModel(Constants.SFO_KEY_TITLE_ID, "BBBB00000", 12),
            new UTF8ValueModel(Constants.SFO_KEY_VERSION, "01.00", 8),
        ]
    };

    /// <summary>
    /// Default GD
    /// </summary>
    /// <value>Default GD Param SFO</value>
    public static ParamSFO DefaultGD { get; set; } = new() {
        Values =
        [
            new IntegerValueModel(Constants.SFO_KEY_APP_TYPE, 4),
            new UTF8ValueModel(Constants.SFO_KEY_APP_VER, "01.00", 8),
            new IntegerValueModel(Constants.SFO_KEY_ATTRIBUTE, 0),
            new UTF8ValueModel(Constants.SFO_KEY_CATEGORY, "gd", 4),
            new UTF8ValueModel(Constants.SFO_KEY_CONTENT_ID, "AA0000-BBBB00000_00-ZZZZZZZZZZZZZZZZ", 48),
            new IntegerValueModel(Constants.SFO_KEY_DOWNLOAD_DATA_SIZE, 0),
            new UTF8ValueModel(Constants.SFO_KEY_FORMAT, "obs", 4),
            new IntegerValueModel(Constants.SFO_KEY_PARENTAL_LEVEL, 1),
            new UTF8ValueModel(Constants.SFO_KEY_TITLE, "Title", 128),
            new UTF8ValueModel(Constants.SFO_KEY_TITLE_ID, "BBBB00000", 12),
            new IntegerValueModel(Constants.SFO_KEY_SYSTEM_VER, 0),
            new UTF8ValueModel(Constants.SFO_KEY_VERSION, "01.00", 8),
        ]
    };

    #endregion Properties

}
