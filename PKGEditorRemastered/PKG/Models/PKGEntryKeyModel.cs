namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// A single RSA-encrypted key and its digest.
/// </summary>
public class PKGEntryKeyModel
{

    #region Properties

    /// <summary>
    /// Digest
    /// </summary>
    public byte[] digest = new byte[32];

    /// <summary>
    /// Key
    /// </summary>
    public byte[] key = new byte[256];

    #endregion Properties

}
