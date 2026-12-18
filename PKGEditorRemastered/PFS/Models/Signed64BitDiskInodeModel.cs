using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Signed 64-bit Disk Inode Model
/// </summary>
public class Signed64BitDiskInodeModel : PFSInodeModel
{

    #region Constants

    /// <summary>
    /// Size Of
    /// </summary>
    public const long SIZE_OF = 0x310;

    #endregion Constants

    #region Constructors

    /// <summary>
    /// Constructor.
    /// </summary>
    public Signed64BitDiskInodeModel()
    {
        db = new BlockSig64Model[12];

        ib = new BlockSig64Model[5];

        for (int i = 0; i < 12; i++)
        {
            db[i].sig = new byte[32];

            if (i < 5)
            {
                ib[i].sig = new byte[32];
            }
        }
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Db
    /// </summary>
    public BlockSig64Model[] db;

    /// <summary>
    /// Ib
    /// </summary>
    public BlockSig64Model[] ib;

    /// <summary>
    /// Gets the first direct block number.
    /// </summary>
    /// <value>The first block number.</value>
    public override int StartBlock => (int)db[0].block;

    /// <summary>
    /// Gets the direct block numbers.
    /// </summary>
    /// <value>The direct block numbers.</value>
    public override IList<int> DirectBlocks => [.. db.Select(d => (int)d.block)];

    /// <summary>
    /// Gets the indirect block numbers.
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public override IList<int> IndirectBlocks => [.. ib.Select(d => (int)d.block)];

    #endregion Properties

    /// <summary>
    /// Set Direct Block
    /// </summary>
    /// <param name="idx">Idx</param>
    /// <param name="block">Block</param>
    public override void SetDirectBlock(int idx, int block)
    {
        db[idx].block = block;
    }

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public override void WriteToStream(Stream s)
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
        s.WriteLE(0); // 4 bytes padding to fake 64-bit block size

        foreach (BlockSig64Model x in db)
        {
            s.Write(x.sig, 0, 32);
            s.WriteLE(x.block);
        }

        foreach (BlockSig64Model x in ib)
        {
            s.Write(x.sig, 0, 32);
            s.WriteLE(x.block);
        }
    }

    /// <summary>
    /// Read From Stream
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>Dinode S64 Model Result</returns>
    public static Signed64BitDiskInodeModel ReadFromStream(Stream s)
    {
        Signed64BitDiskInodeModel di = new()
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
            Blocks = (uint)s.ReadInt64LE(),
            db = new BlockSig64Model[12],
            ib = new BlockSig64Model[5],
        };

        for (int i = 0; i < 12; i++)
        {
            di.db[i] = new BlockSig64Model
            {
                sig = s.ReadBytes(32),
                block = s.ReadInt64LE()
            };
        }

        for (int i = 0; i < 5; i++)
        {
            di.ib[i] = new BlockSig64Model
            {
                sig = s.ReadBytes(32),
                block = s.ReadInt64LE()
            };
        }

        return di;
    }
}
