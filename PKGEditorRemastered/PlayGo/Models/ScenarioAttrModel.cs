using PKGEditorRemastered.Helpers.IO;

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
    public void WriteTo(
        Stream s
    )
    {
        s.WriteByte(Type);

        s.Position += 0x13;

        s.WriteUInt16LE(InitialChunkCount);
        s.WriteUInt16LE(ChunkCount);
        s.WriteUInt32LE(ChunksOffset);
        s.WriteUInt32LE(LabelOffset);
    }
}
