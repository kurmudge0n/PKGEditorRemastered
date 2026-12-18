using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// 32-bit unsigned inodes
/// </summary>
public class DinodeD32Model : InodeModel
{

    #region Constants

    /// <summary>
    /// Size Of
    /// </summary>
    public const long SIZE_OF = 0xA8;

    #endregion Constants

    #region Properties

    /// <summary>
    /// Db
    /// </summary>
    public int[] db = new int[12];

    /// <summary>
    /// Ib
    /// </summary>
    public int[] ib = new int[5];

    /// <summary>
    /// Gets the first direct block number.
    /// </summary>
    /// <value>The first block number.</value>
    public override int StartBlock => db[0];

    /// <summary>
    /// Gets the direct block numbers.
    /// </summary>
    /// <value>The direct block numbers.</value>
    public override IList<int> DirectBlocks => db;

    /// <summary>
    /// Gets the indirect block numbers.
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public override IList<int> IndirectBlocks => ib;

    #endregion Properties

    /// <summary>
    /// Set Direct Block
    /// </summary>
    /// <param name="idx">Idx</param>
    /// <param name="block">Block</param>
    public override void SetDirectBlock(
        int idx,
        int block
    )
    {
        db[idx] = block;
    }

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public override void WriteToStream(
        Stream s
    )
    {
        s.WriteLE((ushort)Mode);
        s.WriteLE(Nlink);
        s.WriteLE((uint)Flags);
        s.WriteLE(Size);
        s.WriteLE(SizeCompressed);
        s.WriteLE(Time1_sec);
        s.WriteLE(Time2_sec);
        s.WriteLE(Time3_sec);
        s.WriteLE(Time4_sec);
        s.WriteLE(Time1_nsec);
        s.WriteLE(Time2_nsec);
        s.WriteLE(Time3_nsec);
        s.WriteLE(Time4_nsec);
        s.WriteLE(Uid);
        s.WriteLE(Gid);
        s.WriteLE(Unk1);
        s.WriteLE(Unk2);
        s.WriteLE(Blocks);

        foreach (int x in db)
        {
            s.WriteLE(x);
        }

        foreach (int x in ib)
        {
            s.WriteLE(x);
        }
    }

    /// <summary>
    /// Read From Stream
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>Dinode D32 Model Result</returns>
    public static DinodeD32Model ReadFromStream(
        Stream s
    )
    {
        DinodeD32Model di = new()
        {
            Mode = (INODE_MODE)s.ReadUInt16LE(),
            Nlink = s.ReadUInt16LE(),
            Flags = (INODE_FLAGS)s.ReadUInt32LE(),
            Size = s.ReadInt64LE(),
            SizeCompressed = s.ReadInt64LE(),
            Time1_sec = s.ReadInt64LE(),
            Time2_sec = s.ReadInt64LE(),
            Time3_sec = s.ReadInt64LE(),
            Time4_sec = s.ReadInt64LE(),
            Time1_nsec = s.ReadUInt32LE(),
            Time2_nsec = s.ReadUInt32LE(),
            Time3_nsec = s.ReadUInt32LE(),
            Time4_nsec = s.ReadUInt32LE(),
            Uid = s.ReadUInt32LE(),
            Gid = s.ReadUInt32LE(),
            Unk1 = s.ReadUInt64LE(),
            Unk2 = s.ReadUInt64LE(),
            Blocks = s.ReadUInt32LE()
        };

        for (int i = 0; i < 12; i++)
        {
            di.db[i] = s.ReadInt32LE();
        }

        for (int i = 0; i < 5; i++)
        {
            di.ib[i] = s.ReadInt32LE();
        }

        return di;
    }
}
