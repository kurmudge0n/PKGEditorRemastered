using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Structures;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Signed 64-Bit Disk Inode Model
/// </summary>
public class Signed64BitDiskInodeModel : PFSInodeModel
{

    #region Constructors

    /// <summary>
    /// Constructor
    /// </summary>
    public Signed64BitDiskInodeModel()
    {
        DirectBlock = new BlockSignature64Struct[12];

        IndirectBlock = new BlockSignature64Struct[5];

        for (int i = 0; i < 12; i++)
        {
            DirectBlock[i].Signature = new byte[32];

            if (i < 5)
            {
                IndirectBlock[i].Signature = new byte[32];
            }
        }
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Direct Block
    /// </summary>
    public BlockSignature64Struct[] DirectBlock;

    /// <summary>
    /// Indirect Block
    /// </summary>
    public BlockSignature64Struct[] IndirectBlock;

    /// <summary>
    /// The First Direct Block Number
    /// </summary>
    /// <value>The first block number.</value>
    public override int StartBlock => (int)DirectBlock[0].Block;

    /// <summary>
    /// The Direct Block Numbers
    /// </summary>
    /// <value>The direct block numbers.</value>
    public override IList<int> DirectBlockNumbers => [.. DirectBlock.Select(d => (int)d.Block)];

    /// <summary>
    /// The Indirect Block Numbers
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public override IList<int> IndirectBlockNumbers => [.. IndirectBlock.Select(d => (int)d.Block)];

    #endregion Properties

    /// <summary>
    /// Set Direct Block
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="block">Block</param>
    public override void SetDirectBlock(int index, int block)
    {
        DirectBlock[index].Block = block;
    }

    /// <summary>
    /// Write to Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    public override void WriteToStream(Stream stream)
    {
        stream.WriteUnsignedInt((ushort)Mode, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(NumberOfLinks, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt((uint)Flag, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Size, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(SizeCompressed, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Time1Seconds, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Time2Seconds, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Time3Seconds, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Time4Seconds, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Time1Nanoseconds, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Time2Nanoseconds, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Time3Nanoseconds, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Time4Nanoseconds, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(UserID, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(GroupID, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Unknown1, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Unknown2, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(Blocks, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        // 4 bytes padding to fake 64-bit block size
        stream.WriteSignedInt(0, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);

        foreach (BlockSignature64Struct x in DirectBlock)
        {
            stream.Write(x.Signature, 0, 32);
            stream.WriteSignedInt(x.Block, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        }

        foreach (BlockSignature64Struct x in IndirectBlock)
        {
            stream.Write(x.Signature, 0, 32);
            stream.WriteSignedInt(x.Block, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        }
    }

    /// <summary>
    /// Read From Stream
    /// </summary>
    /// <param name="stream">S</param>
    /// <returns>A Signed 64-Bit Disk Inode</returns>
    public static Signed64BitDiskInodeModel ReadFromStream(Stream stream)
    {
        Signed64BitDiskInodeModel retVal = new()
        {
            Mode = (INODE_MODE)stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE),
            NumberOfLinks = stream.ReadUnsignedInt<ushort>(BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE),
            Flag = (INODE_FLAG)stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Size = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            SizeCompressed = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Time1Seconds = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Time2Seconds = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Time3Seconds = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Time4Seconds = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Time1Nanoseconds = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Time2Nanoseconds = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Time3Nanoseconds = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Time4Nanoseconds = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            UserID = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            GroupID = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Unknown1 = stream.ReadUnsignedInt<ulong>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Unknown2 = stream.ReadUnsignedInt<ulong>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            Blocks = (uint)stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE),
            DirectBlock = new BlockSignature64Struct[12],
            IndirectBlock = new BlockSignature64Struct[5],
        };

        for (int i = 0; i < 12; i++)
        {
            retVal.DirectBlock[i] = new BlockSignature64Struct
            {
                Signature = stream.ReadBytes(32),
                Block = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE)
            };
        }

        for (int i = 0; i < 5; i++)
        {
            retVal.IndirectBlock[i] = new BlockSignature64Struct
            {
                Signature = stream.ReadBytes(32),
                Block = stream.ReadSignedInt<long>(BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE)
            };
        }

        return retVal;
    }
}
