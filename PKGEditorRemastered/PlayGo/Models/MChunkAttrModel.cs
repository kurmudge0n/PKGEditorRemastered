using PKGEditorRemastered.Helpers.IO;

namespace PKGEditorRemastered.PlayGo.Models;

/// <summary>
/// M Chunk Attr Model
/// </summary>
public class MChunkAttrModel
{

    #region Properties

    /// <summary>
    /// Offset
    /// </summary>
    public ulong Offset;

    /// <summary>
    /// Size
    /// </summary>
    public ulong Size;

    #endregion Properties

    /// <summary>
    /// Write To
    /// </summary>
    /// <param name="s">S</param>
    public void WriteTo(
        Stream s
    )
    {
        s.WriteUInt64LE(Offset);
        s.WriteUInt64LE(Size);
    }
}
