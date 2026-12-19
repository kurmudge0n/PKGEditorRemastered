using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Represents a PFS image suberblock.
/// </summary>
public class PFSHeaderModel
{

    #region Properties

    /// <summary>
    /// Version
    /// </summary>
    public long Version = 1; // 1

    /// <summary>
    /// Magic
    /// </summary>
    public long Magic = 20130315; // 20130315 (march 15 2013???)

    /// <summary>
    /// ID
    /// </summary>
    public long ID = 0;

    /// <summary>
    /// Fmode
    /// </summary>
    public byte Fmode = 0;

    /// <summary>
    /// Clean
    /// </summary>
    public byte Clean = 0;

    /// <summary>
    /// Read Only
    /// </summary>
    public byte ReadOnly = 0;

    /// <summary>
    /// Rsv
    /// </summary>
    public byte Rsv = 0;

    /// <summary>
    /// Mode
    /// </summary>
    public PFS_MODE Mode = PFS_MODE.UnknownFlagAlwaysSet;

    /// <summary>
    /// Unk1
    /// </summary>
    public ushort Unknown1 = 0;

    /// <summary>
    /// Block Size
    /// </summary>
    public uint BlockSize = Constants.HEX_10000;

    /// <summary>
    /// N Backup
    /// </summary>
    public uint NBackup = 0;

    /// <summary>
    /// This is always 1 for some reason.
    /// </summary>
    public long NBlock = 1;

    /// <summary>
    /// Disk Inode Count
    /// </summary>
    public long DiskInodeCount = 0;

    /// <summary>
    /// The total number of blocks in the PFS image. This is used to calculate the size of the PFS image.
    /// </summary>
    public long TotalBlockCount = 0;

    /// <summary>
    /// Disk Inode Block Count
    /// </summary>
    public long DiskInodeBlockCount = 0;

    /// <summary>
    /// Inode Block Signature
    /// </summary>
    public Signed64BitDiskInodeModel InodeBlockSignature = new()
    {
        Mode = 0,
        Nlink = 1,
        Flags = INODE_FLAGS.Readonly,
        Size = Constants.HEX_10000,
        SizeCompressed = Constants.HEX_10000,
        Blocks = 1,
    };

    /// <summary>
    /// Unknown Index
    /// </summary>
    public int UnknownIndex = 0;

    /// <summary>
    /// Seed
    /// </summary>
    public byte[]? Seed;

    #endregion Properties

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public void WriteToStream(Stream s)
    {
        long start = s.Position;

        s.WriteInt64LE(Version);
        s.WriteInt64LE(Magic);
        s.WriteInt64LE(ID);
        s.WriteByte(Fmode);
        s.WriteByte(Clean);
        s.WriteByte(ReadOnly);
        s.WriteByte(Rsv);
        s.WriteUInt16LE((ushort)Mode);
        s.WriteUInt16LE(Unknown1);
        s.WriteUInt32LE(BlockSize);
        s.WriteUInt32LE(NBackup);
        s.WriteInt64LE(NBlock);
        s.WriteInt64LE(DiskInodeCount);
        s.WriteInt64LE(TotalBlockCount);
        s.WriteInt64LE(DiskInodeBlockCount);
        s.WriteInt64LE(0);
        InodeBlockSignature.WriteToStream(s);

        if (Seed is not null)
        {
            s.Position = start + 0x36C;

            s.WriteInt32LE(UnknownIndex);
            s.Write(Seed, 0, Seed.Length);
        }
        else
        {
            s.Position = start + 0x368;

            s.WriteInt32LE(1);
        }
    }

    /// <summary>
    /// Read From Stream
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>PFS Header Model Result</returns>
    public static PFSHeaderModel ReadFromStream(Stream s)
    {
        long start = s.Position;

        PFSHeaderModel hdr = new()
        {
            Version = s.ReadInt64LE(),
            Magic = s.ReadInt64LE(),
            ID = s.ReadInt64LE(),
            Fmode = s.ReadUInt8(),
            Clean = s.ReadUInt8(),
            ReadOnly = s.ReadUInt8(),
            Rsv = s.ReadUInt8(),
            Mode = (PFS_MODE)s.ReadUInt16LE(),
            Unknown1 = s.ReadUInt16LE(),
            BlockSize = s.ReadUInt32LE(),
            NBackup = s.ReadUInt32LE(),
            NBlock = s.ReadInt64LE(),
            DiskInodeCount = s.ReadInt64LE(),
            TotalBlockCount = s.ReadInt64LE(),
            DiskInodeBlockCount = s.ReadInt64LE(),
        };

        s.Position += 8; // skip a 64-bit zero

        hdr.InodeBlockSignature = Signed64BitDiskInodeModel.ReadFromStream(s);

        if (hdr.Version != 1 || hdr.Magic != 20130315)
        {
            throw new InvalidDataException($"Invalid PFS superblock version ({hdr.Version}) or magic ({hdr.Magic})");
        }

        s.Position = start + 0x370;

        hdr.Seed = s.ReadBytes(16);

        return hdr;
    }
}
