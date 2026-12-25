namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// A Single RSA-Encrypted Key and Its Digest
/// </summary>
public class PKGEntryKeyModel
{

    #region Properties

    /// <summary>
    /// SHA-256 Digest of the Derived Key
    /// </summary>
    public byte[] Digest = new byte[32];

    /// <summary>
    /// The RSA-2048 Encrypted Key
    /// </summary>
    public byte[] Key = new byte[256];

    #endregion Properties

}
