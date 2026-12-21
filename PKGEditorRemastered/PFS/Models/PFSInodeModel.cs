using PKGEditorRemastered.PFS.Enums;
using System;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Base Class for PlayStation File System Inodes
/// </summary>
/// <remarks>
/// Inodes can be signed or unsigned, and 32 or 64 bit.
/// </remarks>
public abstract class PFSInodeModel
{

    #region Constants

    /// <summary>
    /// Read and Execute Only Mode
    /// </summary>
    public const INODE_MODE RX_ONLY =
        INODE_MODE.ORead
        | INODE_MODE.OExecute
        | INODE_MODE.GRead
        | INODE_MODE.GExecute
        | INODE_MODE.URead
        | INODE_MODE.UExecute;

    #endregion Constants

    #region Constructors

    /// <summary>
    /// Constructor.
    /// </summary>
    public PFSInodeModel()
    {
        // Set Time to Current Time in Seconds Since Epoch
        _ = SetTime((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds);
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// The Index of This Inode in the Block of Inodes
    /// </summary>
    public uint Index;

    /// <summary>
    /// The Mode of This Inode
    /// </summary>
    public INODE_MODE Mode = (INODE_MODE)0x16D;

    /// <summary>
    /// Number of Links to This Inode
    /// </summary>
    public ushort NumberOfLinks;

    /// <summary>
    /// Inode Flag
    /// </summary>
    public INODE_FLAG Flag;

    /// <summary>
    /// Size of This Inode
    /// </summary>
    public long Size;

    /// <summary>
    /// Size Compressed of This Inode
    /// </summary>
    public long SizeCompressed;

    /// <summary>
    /// Time 1 Seconds
    /// </summary>
    public long Time1Seconds;

    /// <summary>
    /// Time 2 Seconds
    /// </summary>
    public long Time2Seconds;

    /// <summary>
    /// Time 3 Seconds
    /// </summary>
    public long Time3Seconds;

    /// <summary>
    /// Time 4 Seconds
    /// </summary>
    public long Time4Seconds;

    /// <summary>
    /// Time 1 Nanoseconds
    /// </summary>
    public uint Time1Nanoseconds;

    /// <summary>
    /// Time 2 Nanoseconds
    /// </summary>
    public uint Time2Nanoseconds;

    /// <summary>
    /// Time 3 Nanoseconds
    /// </summary>
    public uint Time3Nanoseconds;

    /// <summary>
    /// Time 4 Nanoseconds
    /// </summary>
    public uint Time4Nanoseconds;

    /// <summary>
    /// User ID of This Inode
    /// </summary>
    public uint UserID;

    /// <summary>
    /// Group ID of This Inode
    /// </summary>
    public uint GroupID;

    /// <summary>
    /// Unknown 1 Value of This Inode
    /// </summary>
    public ulong Unknown1;

    /// <summary>
    /// Unknown 2 Value of This Inode
    /// </summary>
    public ulong Unknown2;

    /// <summary>
    /// Block Count of This Inode
    /// </summary>
    public uint Blocks;

    /// <summary>
    /// The First Direct Block Number of This Inode
    /// </summary>
    /// <value>The first block number.</value>
    public abstract int StartBlock { get; }

    /// <summary>
    /// The Direct Block Numbers of This Inode
    /// </summary>
    /// <value>The direct block numbers.</value>
    public abstract IList<int> DirectBlockNumbers { get; }

    /// <summary>
    /// The Indirect Block Numbers of This Inode
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public abstract IList<int> IndirectBlockNumbers { get; }

    #endregion Properties

    /// <summary>
    /// Sets the Direct Block at the Specified Index for This Inode
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="block">Block</param>
    public abstract void SetDirectBlock(int index, int block);

    /// <summary>
    /// Writes this Inode to a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    public abstract void WriteToStream(Stream stream);

    /// <summary>
    /// Sets the Time for All Time Fields in the Inode
    /// </summary>
    /// <param name="time">Time</param>
    /// <returns>Inode Result</returns>
    public PFSInodeModel SetTime(long time)
    {
        Time1Seconds = time;
        Time2Seconds = time;
        Time3Seconds = time;
        Time4Seconds = time;

        return this;
    }
}
