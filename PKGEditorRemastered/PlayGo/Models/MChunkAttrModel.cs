using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using System.IO;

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
    /// <param name="stream">S</param>
    public void WriteTo(Stream stream)
    {
        stream.WriteUnsignedInt(unchecked(Offset), BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteUnsignedInt(unchecked(Size), BIT_DEPTH.SIXTY_FOUR_BIT, ENDIAN_TYPE.LITTLE);
    }
}
