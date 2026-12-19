using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Describes a PlayStation file system block region to sign and the location where its signature is written.
/// </summary>
/// <param name="block">Block Index</param>
/// <param name="offset">Signature Byte Offset</param>
/// <param name="size">Byte Count To Sign</param>
internal struct PFSBlockSignatureInfoStruct(
    long block,
    long offset,
    int size = Constants.HEX_10000
)
{

    #region Fields

    /// <summary>
    /// The zero-based block index identifying the start of the data to sign.
    /// </summary>
    public long Block = block;

    /// <summary>
    /// The absolute byte offset where the signature and block index are written in the PFS image.
    /// </summary>
    public long Offset = offset;

    /// <summary>
    /// The number of bytes to sign, starting at the beginning of the specified block.
    /// </summary>
    public int Size = size;

    #endregion Fields

}
