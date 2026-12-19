using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// The representation of an entry in the PKG entry table.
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
        s.WriteUInt32BE((uint)ID);
        s.WriteUInt32BE(NameTableOffset);
        s.WriteUInt32BE(Flags1);
        s.WriteUInt32BE(Flags2);
        s.WriteUInt32BE(DataOffset);
        s.WriteUInt32BE(DataSize);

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
            ID = (ENTRY_ID)s.ReadUInt32BE(),
            NameTableOffset = s.ReadUInt32BE(),
            Flags1 = s.ReadUInt32BE(),
            Flags2 = s.ReadUInt32BE(),
            DataOffset = s.ReadUInt32BE(),
            DataSize = s.ReadUInt32BE()
        };

        s.Position += 8;

        return ret;
    }

    #region Properties

    /// <summary>
    /// Gets the entry encryption key index.
    /// </summary>
    /// <value>The key index encoded in the entry flags.</value>
    public uint KeyIndex => (Flags2 & 0xF000) >> 12;

    /// <summary>
    /// Gets whether the entry is encrypted.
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
