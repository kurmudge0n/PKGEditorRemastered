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
    /// Entry Identifier
    /// <para/>(0x00, UInt32)
    /// </summary>
    public ENTRY_ID ID;

    /// <summary>
    /// Offset of the Entry Name in the Name Table
    /// <para/>(0x04, UInt32)
    /// </summary>
    public uint NameTableOffset;

    /// <summary>
    /// First Bitmask of Entry Flags (Includes the Encryption Flag)
    /// <para/>(0x08, UInt32)
    /// </summary>
    public uint Flags1;

    /// <summary>
    /// Second Bitmask of Entry Flags (Includes the Encryption Key Index)
    /// <para/>(0x0C, UInt32)
    /// </summary>
    public uint Flags2;

    /// <summary>
    /// Offset of the Entry Data in the PKG
    /// <para/>(0x10, UInt32)
    /// </summary>
    public uint DataOffset;

    /// <summary>
    /// Size of the Entry Data in Bytes
    /// <para/>(0x14, UInt32)
    /// </summary>
    public uint DataSize;

    // public ulong Pad; // zero-pad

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

    #region Public Methods

    /// <summary>
    /// Writes the Meta Entry To a Stream
    /// </summary>
    /// <param name="s">Destination Stream</param>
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
    /// Reads a Meta Entry From a Stream
    /// </summary>
    /// <param name="s">Source Stream</param>
    /// <returns>The read meta entry model</returns>
    public static MetaEntryModel Read(Stream s)
    {
        MetaEntryModel ret = new() {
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

    /// <summary>
    /// Gets the Serialized Bytes of the Meta Entry
    /// </summary>
    /// <returns>The 32-byte serialized entry</returns>
    public byte[] GetBytes()
    {
        byte[] buf = new byte[32];

        using (MemoryStream ms = new(buf))
        {
            Write(ms);
        }

        return buf;
    }

    #endregion Public Methods

}
