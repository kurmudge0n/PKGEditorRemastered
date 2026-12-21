using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;
using System.IO;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// The Representation of an Entry in the PKG Entry Table
/// </summary>
public class MetaEntryModel
{

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    public ENTRY_ID ID;

    /// <summary>
    /// Name Table Offset
    /// </summary>
    public uint NameTableOffset;

    /// <summary>
    /// Flags1
    /// </summary>
    public uint Flags1;

    /// <summary>
    /// Flags2
    /// </summary>
    public uint Flags2;

    /// <summary>
    /// Data Offset
    /// </summary>
    public uint DataOffset;

    /// <summary>
    /// Data Size
    /// </summary>
    public uint DataSize;

    // public ulong Pad; // zero-pad

    #endregion Properties

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public void Write(Stream s)
    {
        s.WriteUnsignedInt((uint)ID, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        s.WriteUnsignedInt(NameTableOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        s.WriteUnsignedInt(Flags1, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        s.WriteUnsignedInt(Flags2, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        s.WriteUnsignedInt(DataOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);
        s.WriteUnsignedInt(DataSize, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG);

        s.Position += 8; // pad
    }

    /// <summary>
    /// Read
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>Meta Entry Model Result</returns>
    public static MetaEntryModel Read(Stream s)
    {
        MetaEntryModel ret = new()
        {
            ID = (ENTRY_ID)s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG),
            NameTableOffset = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG),
            Flags1 = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG),
            Flags2 = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG),
            DataOffset = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG),
            DataSize = s.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.BIG)
        };

        s.Position += 8;

        return ret;
    }

    #region Properties

    /// <summary>
    /// Gets the Entry Encryption Key Index
    /// </summary>
    /// <value>The key index encoded in the entry flags.</value>
    public uint KeyIndex => (Flags2 & 0xF000) >> 12;

    /// <summary>
    /// Gets Whether the Entry Is Encrypted
    /// </summary>
    /// <value>Whether the encryption flag is set.</value>
    public bool Encrypted => (Flags1 & Constants.HEX_80000000) != 0;

    #endregion Properties

    /// <summary>
    /// Get Bytes
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public byte[] GetBytes()
    {
        byte[] buf = new byte[32];

        using (MemoryStream ms = new(buf))
        {
            Write(ms);
        }

        return buf;
    }
}
