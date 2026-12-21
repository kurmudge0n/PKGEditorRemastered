using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using System.IO;

namespace PKGEditorRemastered.PlayGo.Models;

/// <summary>
/// Scenario Attr Model
/// </summary>
public class ScenarioAttrModel
{

    #region Properties

    /// <summary>
    /// Type
    /// </summary>
    public byte Type;

    /// <summary>
    /// Initial Chunk Count
    /// </summary>
    public ushort InitialChunkCount;

    /// <summary>
    /// Chunk Count
    /// </summary>
    public ushort ChunkCount;

    /// <summary>
    /// Chunks Offset
    /// </summary>
    public uint ChunksOffset;

    /// <summary>
    /// Label Offset
    /// </summary>
    public uint LabelOffset;

    #endregion Properties

    /// <summary>
    /// Write To
    /// </summary>
    /// <param name="s">S</param>
    public void WriteTo(Stream s)
    {
        s.WriteByte(Type);

        s.Position += 0x13;

        s.WriteUnsignedInt(InitialChunkCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        s.WriteUnsignedInt(ChunkCount, BIT_DEPTH.SIXTEEN_BIT, ENDIAN_TYPE.LITTLE);
        s.WriteUnsignedInt(ChunksOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        s.WriteUnsignedInt(LabelOffset, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
    }
}
