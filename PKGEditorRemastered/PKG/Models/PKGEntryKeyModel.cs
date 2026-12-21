namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// A Single RSA-Encrypted Key and Its Digest
/// </summary>
public class PKGEntryKeyModel
{

    #region Properties

    /// <summary>
    /// Digest
    /// </summary>
    public byte[] Digest = new byte[32];

    /// <summary>
    /// Key
    /// </summary>
    public byte[] Key = new byte[256];

    #endregion Properties

}
