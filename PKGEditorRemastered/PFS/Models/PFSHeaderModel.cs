using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using System.IO;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Represents a PlayStation File System Image Superblock (Header)
/// </summary>
public class PFSHeaderModel
{

    #region Properties

    /// <summary>
    /// Format Version Number of the PlayStation File System Structure
    /// <para/>(0x00, Int64)
    /// </summary>
    /// <remarks>
    /// Standard PS4 PFS images use version 1.
    /// </remarks>
    public long Version = 1;

    /// <summary>
    /// Format Signature Used to Identify a Valid PFS Superblock
    /// <para/>(0x08, Int64)
    /// </summary>
    /// <remarks>
    /// Set to 20130315 (representing March 15, 2013, the date the format was finalized).
    /// </remarks>
    public long Magic = 20130315;

    /// <summary>
    /// Unique Identifier for the PFS Volume/Image
    /// <para/>(0x10, Int64)
    /// </summary>
    /// <remarks>
    /// Typically set to 0 in retail and fake .pkg containers, or populated with a volume ID in writable
    /// containers like save data.
    /// </remarks>
    public long ID = 0;

    /// <summary>
    /// General File-Level Mode Attributes for the File System Container
    /// <para/>(0x18, Byte / fmode)
    /// </summary>
    /// <remarks>
    /// Usually 0 in standard images.
    /// </remarks>
    public byte FileMode = 0;

    /// <summary>
    /// Filesystem state flag indicating if the volume was cleanly unmounted.
    /// <para/>(0x19, Byte / clean)
    /// </summary>
    /// <remarks>
    /// 0 for static read-only PKG images; updated during mount/unmount on writable volumes like save data.
    /// </remarks>
    public byte Clean = 0;

    /// <summary>
    /// Indicates if the Filesystem is Strictly Read-Only
    /// <para/>(0x1A, Byte / ronly)
    /// </summary>
    /// <remarks>
    /// 1 for read-only PKG images, 0 for writable volumes
    /// </remarks>
    public byte ReadOnly = 0;

    /// <summary>
    /// Unused 1-Byte Padding Field
    /// <para/>(0x1B, Byte / rsv)
    /// </summary>
    /// <remarks>
    /// Placed after ReadOnly to maintain 2-byte/4-byte memory alignment for the Mode field that follows.
    /// </remarks>
    public byte Reserved = 0;

    /// <summary>
    /// Bitmask Specifying Core Filesystem Capabilities and Security Flags
    /// <para/>(0x1C, UInt16 / mode)
    /// </summary>
    public PFS_MODE_FLAGS Mode = PFS_MODE_FLAGS.CaseInsensitiveFilenames;

    /// <summary>
    /// Unmapped 2-byte Field (or Padding)
    /// <para/>(0x1E, UInt16)
    /// </summary>
    /// <remarks>
    /// Immediately follows Mode to align the 32-bit BlockSize field on offset 0x20; value is usually 0.
    /// </remarks>
    public ushort Unknown1 = 0;

    /// <summary>
    /// Size of a Single Filesystem Allocation Block in Bytes
    /// <para/>(0x20, UInt32 / blocksz)
    /// </summary>
    /// <remarks>
    /// Standard PS4 PKG PFS images use 0x10000 (65,536 bytes / 64 KB), while save data images commonly
    /// use 0x4000 (16 KB) or 0x8000 (32 KB).
    /// </remarks>
    public uint BlockSize = Constants.HEX_10000;

    /// <summary>
    /// Number of Redundant Backup Copies of the PFS Superblock Stored in the Image
    /// <para/>(0x24, UInt32 / nbackup)
    /// </summary>
    /// <remarks>
    /// 0 in read-only game PKG files, typically 1 in writable save data.
    /// </remarks>
    public uint NumBackups = 0;

    /// <summary>
    /// Total Count of Primary Superblocks in the Image
    /// <para/>(0x28, Int64 / nblock)
    /// </summary>
    /// <remarks>
    /// Typically 1.
    /// </remarks>
    public long NumSuperblocks = 1;

    /// <summary>
    /// Total Number of Disk Inodes (Dinode) Allocated Across the Entire PFS Filesystem
    /// <para/>(0x30, Int64 / ndinode)
    /// </summary>
    /// <remarks>
    /// One per file and directory.
    /// </remarks>
    public long DiskInodeCount = 0;

    /// <summary>
    /// Total Number of Data Blocks in the PFS Image
    /// <para/>(0x38, Int64 / ndblock)
    /// </summary>
    /// <remarks>
    /// Multiplying TotalBlockCount * BlockSize gives the total byte size of the PFS partition.
    /// </remarks>
    public long TotalBlockCount = 0;

    /// <summary>
    /// Number of Filesystem Blocks Reserved Specifically for Storing the Disk Inode Table
    /// <para/>(0x40, Int64 / ndinodeblock)
    /// </summary>
    public long DiskInodeBlockCount = 0;

    /// <summary>
    /// Embedded Superroot Disk Inode Structure (Dinode)
    /// <para/>(0x48, Signed64BitDiskInodeModel / superroot_ino)
    /// </summary>
    /// <remarks>
    /// Rather than just a signature, this inline inode points directly to the block(s) containing the
    /// root directory (/), acting as the entry point for traversing the entire filesystem hierarchy.
    /// </remarks>
    public Signed64BitDiskInodeModel InodeBlockSignature = new()
    {
        Mode = 0,
        NumberOfLinks = 1,
        Flag = INODE_FLAG.Readonly,
        Size = Constants.HEX_10000,
        SizeCompressed = Constants.HEX_10000,
        Blocks = 1,
    };

    /// <summary>
    /// An Unmapped 4-Byte Integer Field Located in the Extended Header Region After the Superroot Inode
    /// <para/>(0x36C / Trailing Metadata)
    /// </summary>
    /// <remarks>
    /// Commonly 0 in standard PKG images; may be used for additional metadata or flags in writable volumes.
    /// </remarks>
    public int UnknownIndex = 0;

    /// <summary>
    /// A 16-byte Cryptographic Random Seed/Salt
    /// <para/>(0x370, Byte[16] / seed)
    /// </summary>
    /// <remarks>
    /// Used alongside the volume passcode or EKPFS (PlayStation File System Encryption Key) to derive the
    /// XTS encryption and HMAC signing keys for the PFS image.
    /// </remarks>
    public byte[]? Seed;

    #endregion Properties

    /// <summary>
    /// Writes the PFS Header To a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WriteToStream(Stream stream)
    {
        long start = stream.Position;

        stream.WriteSignedInt(Version, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Magic, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(ID, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteByte(FileMode);
        stream.WriteByte(Clean);
        stream.WriteByte(ReadOnly);
        stream.WriteByte(Reserved);
        stream.WriteUnsignedInt((ushort)Mode, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Unknown1, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(BlockSize, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(NumBackups, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(NumSuperblocks, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(DiskInodeCount, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(TotalBlockCount, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(DiskInodeBlockCount, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(0L, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);

        InodeBlockSignature.WriteToStream(stream);

        if (Seed is not null)
        {
            stream.Position = start + 0x36C;

            stream.WriteSignedInt(UnknownIndex, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
            stream.Write(Seed, 0, Seed.Length);
        }
        else
        {
            stream.Position = start + 0x368;

            stream.WriteSignedInt(1, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }
    }

    /// <summary>
    /// Reads a PFS Header From a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>PFS Header Model Result</returns>
    public static PFSHeaderModel ReadFromStream(Stream stream)
    {
        long start = stream.Position;

        PFSHeaderModel retVal = new()
        {
            Version = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Magic = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            ID = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            FileMode = stream.ReadUnsignedInt<byte>(BIT_DEPTH.EIGHT_BIT, ENDIAN_TYPE.LITTLE),
            Clean = stream.ReadUnsignedInt<byte>(BIT_DEPTH.EIGHT_BIT, ENDIAN_TYPE.LITTLE),
            ReadOnly = stream.ReadUnsignedInt<byte>(BIT_DEPTH.EIGHT_BIT, ENDIAN_TYPE.LITTLE),
            Reserved = stream.ReadUnsignedInt<byte>(BIT_DEPTH.EIGHT_BIT, ENDIAN_TYPE.LITTLE),
            Mode = (PFS_MODE_FLAGS)stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE),
            Unknown1 = stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE),
            BlockSize = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            NumBackups = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            NumSuperblocks = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            DiskInodeCount = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            TotalBlockCount = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            DiskInodeBlockCount = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
        };

        stream.Position += 8; // Skip a 64-bit zero

        retVal.InodeBlockSignature = Signed64BitDiskInodeModel.ReadFromStream(stream);

        if (retVal.Version != 1 || retVal.Magic != 20130315)
        {
            throw new InvalidDataException($"Invalid PFS superblock version ({retVal.Version}) or magic ({retVal.Magic})");
        }

        stream.Position = start + 0x370;

        retVal.Seed = stream.ReadBytes(16);

        return retVal;
    }
}
