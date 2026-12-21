using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using PKGEditorRemastered.PFS.Structures;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Signed 32-Bit Inode
/// </summary>
public class Signed32BitInodeModel : PFSInodeModel
{

    #region Constants

    /// <summary>
    /// Size of a Signed 32-Bit Inode in Bytes
    /// </summary>
    public const long SIGNED_32BIT_INODE_SIZE = 0x2C8;

    #endregion Constants

    #region Properties

    /// <summary>
    /// Direct Block Signatures
    /// </summary>
    public BlockSignature32Struct[] DirectBlocks;

    /// <summary>
    /// Indirect Block Signatures
    /// </summary>
    public BlockSignature32Struct[] IndirectBlocks;

    /// <summary>
    /// The First Direct Block Number
    /// </summary>
    public override int StartBlock => DirectBlocks[0].Block;

    /// <summary>
    /// The Block Numbers of the Direct Blocks
    /// </summary>
    public override IList<int> DirectBlockNumbers => [.. DirectBlocks.Select(d => d.Block)];

    /// <summary>
    /// The Block Numbers of the Indirect Blocks
    /// </summary>
    public override IList<int> IndirectBlockNumbers => [.. IndirectBlocks.Select(d => d.Block)];

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes a New Instance of the Signed32BitInodeModel Class
    /// </summary>
    /// <remarks>Initializes the direct and indirect block signature arrays.</remarks>
    public Signed32BitInodeModel()
    {
        DirectBlocks = new BlockSignature32Struct[12];

        IndirectBlocks = new BlockSignature32Struct[5];

        for (int i = 0; i < 12; i++)
        {
            DirectBlocks[i].Signature = new byte[32];

            if (i < 5)
            {
                IndirectBlocks[i].Signature = new byte[32];
            }
        }
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Sets the Direct Block Number at the Specified Index
    /// </summary>
    /// <param name="index">Idx</param>
    /// <param name="block">Block</param>
    public override void SetDirectBlock(int index, int block)
    {
        DirectBlocks[index].Block = block;
    }

    /// <summary>
    /// Writes the Signed32BitInodeModel to the Specified Stream
    /// </summary>
    /// <param name="stream">S</param>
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

        foreach (BlockSignature32Struct directBlock in DirectBlocks)
        {
            stream.Write(directBlock.Signature, 0, 32);
            stream.WriteSignedInt(directBlock.Block, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }

        foreach (BlockSignature32Struct indirectBlock in IndirectBlocks)
        {
            stream.Write(indirectBlock.Signature, 0, 32);
            stream.WriteSignedInt(indirectBlock.Block, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        }
    }

    /// <summary>
    /// Reads a Signed32BitInodeModel from the Specified Stream
    /// </summary>
    /// <param name="stream">S</param>
    /// <returns>A Signed 32-Bit Inode</returns>
    public static Signed32BitInodeModel ReadFromStream(Stream stream)
    {
        Signed32BitInodeModel retVal = new()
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
            Blocks = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            DirectBlocks = new BlockSignature32Struct[12],
            IndirectBlocks = new BlockSignature32Struct[5],
        };

        for (int i = 0; i < 12; i++)
        {
            retVal.DirectBlocks[i] = new BlockSignature32Struct
            {
                Signature = stream.ReadBytes(32),
                Block = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE)
            };
        }

        for (int i = 0; i < 5; i++)
        {
            retVal.IndirectBlocks[i] = new BlockSignature32Struct
            {
                Signature = stream.ReadBytes(32),
                Block = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE)
            };
        }

        return retVal;
    }

    #endregion Public Methods

}
