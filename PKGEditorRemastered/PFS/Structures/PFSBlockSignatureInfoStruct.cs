using PKGEditorRemastered.Helpers;

namespace PKGEditorRemastered.PFS.Structures;

/// <summary>
/// Describes a PlayStation File System Block Region to Sign and the Location Where Its Signature Is Written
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
    /// The Zero-Based Block Index Identifying the Start of the Data to Sign
    /// </summary>
    public long Block = block;

    /// <summary>
    /// The Absolute Byte Offset Where the Signature and Block Index Are Written in the PFS Image
    /// </summary>
    public long Offset = offset;

    /// <summary>
    /// The Number of Bytes to Sign, Starting at the Beginning of the Specified Block
    /// </summary>
    public int Size = size;

    #endregion Fields

}
