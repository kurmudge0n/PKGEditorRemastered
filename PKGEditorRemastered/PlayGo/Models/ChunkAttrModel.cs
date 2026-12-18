using PKGEditorRemastered.Helpers.IO;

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
    /// <param name="s">S</param>
    public readonly void WriteTo(
        Stream s
    )
    {
        s.WriteByte(Flag);
        s.WriteByte(ImageDiscLayerNumber);
        s.WriteByte(RequiredLocus);

        s.Position += 0xB;

        s.WriteUInt16LE(MChunkCount);
        s.WriteUInt64LE(LanguageMask);
        s.WriteUInt32LE(MChunksOffset);
        s.WriteUInt32LE(LabelOffset);
    }
}
