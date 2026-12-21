using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using System.Collections.Generic;
using System.IO;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// 32-Bit Unsigned Inodes
/// </summary>
public class Unsigned32BitInodeModel : PFSInodeModel
{

    #region Constants

    /// <summary>
    /// Size of an Unsigned 32-Bit Inode in Bytes
    /// </summary>
    public const long UNSIGNED_32BIT_INODE_SIZE = 0xA8;

    #endregion Constants

    #region Properties

    /// <summary>
    /// Direct Block
    /// </summary>
    public int[] DirectBlock = new int[12];

    /// <summary>
    /// Indirect Block
    /// </summary>
    public int[] IndirectBlock = new int[5];

    /// <summary>
    /// Gets the First Direct Block Number
    /// </summary>
    /// <value>The first block number.</value>
    public override int StartBlock => DirectBlock[0];

    /// <summary>
    /// Gets the Direct Block Numbers
    /// </summary>
    /// <value>The direct block numbers.</value>
    public override IList<int> DirectBlockNumbers => DirectBlock;

    /// <summary>
    /// Gets the Indirect Block Numbers
    /// </summary>
    /// <value>The indirect block numbers.</value>
    public override IList<int> IndirectBlockNumbers => IndirectBlock;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Sets the Direct Block at the Specified Index
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="block">Block</param>
    public override void SetDirectBlock(int index, int block)
    {
        DirectBlock[index] = block;
    }

    /// <summary>
    /// Writes an Unsigned 32-Bit Inode to a Stream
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

        foreach (int x in DirectBlock)
        {
            stream.WriteSignedInt(x, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }

        foreach (int x in IndirectBlock)
        {
            stream.WriteSignedInt(x, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }
    }

    /// <summary>
    /// Reads an Unsigned 32-Bit Inode from a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>An Unsigned 32-Bit Inode</returns>
    public static Unsigned32BitInodeModel ReadFromStream(Stream stream)
    {
        Unsigned32BitInodeModel retVal = new()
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
            Blocks = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE)
        };

        for (int i = 0; i < 12; i++)
        {
            retVal.DirectBlock[i] = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }

        for (int i = 0; i < 5; i++)
        {
            retVal.IndirectBlock[i] = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }

        return retVal;
    }

    #endregion Public Methods

}
