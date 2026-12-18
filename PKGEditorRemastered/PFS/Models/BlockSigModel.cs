namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Data structure used in signed 32 bit PFS images
/// </summary>
public struct BlockSigModel
{

    #region Properties

    /// <summary>
    /// Sig
    /// </summary>
    public byte[] sig;

    /// <summary>
    /// Block
    /// </summary>
    public int block;

    #endregion Properties

}
