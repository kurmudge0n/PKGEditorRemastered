namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Data structure used in signed 64 bit PFS images, and in any signed PFS header.
/// </summary>
public struct BlockSig64Model
{

    #region Properties

    /// <summary>
    /// Sig
    /// </summary>
    public byte[] sig;

    /// <summary>
    /// Block
    /// </summary>
    public long block;

    #endregion Properties

}
