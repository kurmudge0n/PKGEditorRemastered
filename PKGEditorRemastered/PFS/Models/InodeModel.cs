using PKGEditorRemastered.PFS.Enums;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Base class for inodes. Inodes can be signed or unsigned, and 32 or 64 bit.
/// </summary>
public abstract class InodeModel
{

    #region Constants

    /// <summary>
    /// RX Only
    /// </summary>
    public const INODE_MODE RX_ONLY =
        INODE_MODE.ORead | INODE_MODE.OExecute
        | INODE_MODE.GRead | INODE_MODE.GExecute
        | INODE_MODE.URead | INODE_MODE.UExecute;

    #endregion Constants

    /// <summary>
    /// Inode Model
    /// </summary>
    public InodeModel()
    {
        SetTime((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds);
    }

    #region Properties

    /// <summary>
    /// The index of this InodeModel in the block of inodes.
    /// </summary>
    public uint Number;

    /// <summary>
    /// Default is 555 octal.
    /// </summary>
    public INODE_MODE Mode = (INODE_MODE)0x16D;

    /// <summary>
    /// Number of links to this file in the filesystem.
    /// 1 for regular files, 1 + 1 for every subdirectory for dirs.
    /// </summary>
    public ushort Nlink;

    /// <summary>
    /// Flags
    /// </summary>
    public INODE_FLAGS Flags;

    /// <summary>
    /// Size
    /// </summary>
    public long Size;

    /// <summary>
    /// Size Compressed
    /// </summary>
    public long SizeCompressed;

    /// <summary>
    /// Time1 Sec
    /// </summary>
    public long Time1_sec;

    /// <summary>
    /// Time2 Sec
    /// </summary>
    public long Time2_sec;

    /// <summary>
    /// Time3 Sec
    /// </summary>
    public long Time3_sec;

    /// <summary>
    /// Time4 Sec
    /// </summary>
    public long Time4_sec;

    /// <summary>
    /// Time1 Nsec
    /// </summary>
    public uint Time1_nsec;

    /// <summary>
    /// Time2 Nsec
    /// </summary>
    public uint Time2_nsec;

    /// <summary>
    /// Time3 Nsec
    /// </summary>
    public uint Time3_nsec;

    /// <summary>
    /// Time4 Nsec
    /// </summary>
    public uint Time4_nsec;

    /// <summary>
    /// Uid
    /// </summary>
    public uint Uid;

    /// <summary>
    /// Gid
    /// </summary>
    public uint Gid;

    /// <summary>
    /// Unk1
    /// </summary>
    public ulong Unk1;

    /// <summary>
    /// Unk2
    /// </summary>
    public ulong Unk2;

    /// <summary>
    /// Blocks
    /// </summary>
    public uint Blocks;

    /// <summary>
    /// Gets the first direct block number.
    /// </summary>
    /// <value>The first block number.</value>
    public abstract int StartBlock { get; }

    /// <summary>
    /// Gets the direct block numbers.
    /// </summary>
    /// <value>The direct block numbers.</value>
    public abstract IList<int> DirectBlocks { get; }

    /// <summary>
    /// Gets the indirect block numbers.
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public abstract IList<int> IndirectBlocks { get; }

    #endregion Properties

    /// <summary>
    /// Set Direct Block
    /// </summary>
    /// <param name="idx">Idx</param>
    /// <param name="block">Block</param>
    public abstract void SetDirectBlock(
        int idx,
        int block
    );

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public abstract void WriteToStream(
        Stream s
    );

    /// <summary>
    /// Set Time
    /// </summary>
    /// <param name="time">Time</param>
    /// <returns>Inode Model Result</returns>
    public InodeModel SetTime(
        long time
    )
    {
        Time1_sec = time;

        Time2_sec = time;

        Time3_sec = time;

        Time4_sec = time;

        return this;
    }
}
