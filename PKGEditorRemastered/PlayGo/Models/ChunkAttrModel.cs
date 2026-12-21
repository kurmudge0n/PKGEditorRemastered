using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using System.IO;

namespace PKGEditorRemastered.PlayGo.Models;

/// <summary>
/// Chunk Attr Model
/// </summary>
public struct ChunkAttrModel
{

    #region Properties

    /// <summary>
    /// Flag
    /// </summary>
    public byte Flag;

    /// <summary>
    /// Image Disc Layer No
    /// </summary>
    public byte ImageDiscLayerNumber;

    /// <summary>
    /// Req Locus
    /// </summary>
    public byte RequiredLocus;

    /// <summary>
    /// Mchunk Count
    /// </summary>
    public ushort MChunkCount;

    /// <summary>
    /// Language Mask
    /// </summary>
    public ulong LanguageMask;

    /// <summary>
    /// Mchunks Offset
    /// </summary>
    public uint MChunksOffset;

    /// <summary>
    /// Label Offset
    /// </summary>
    public uint LabelOffset;

    #endregion Properties

    /// <summary>
    /// Write To
    /// </summary>
    /// <param name="stream">S</param>
    public readonly void WriteTo(Stream stream)
    {
        stream.WriteByte(Flag);
        stream.WriteByte(ImageDiscLayerNumber);
        stream.WriteByte(RequiredLocus);

        stream.Position += 0xB;

        stream.WriteUnsignedInt(MChunkCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(LanguageMask, BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(MChunksOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(LabelOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
    }
}
