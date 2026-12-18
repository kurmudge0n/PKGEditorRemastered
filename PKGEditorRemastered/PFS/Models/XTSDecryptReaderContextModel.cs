using System.Security.Cryptography;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// XTS Decrypt Reader Context Model
/// </summary>
public class XTSDecryptReaderContextModel
{

    #region Properties

    /// <summary>
    /// Cipher
    /// </summary>
    public required SymmetricAlgorithm cipher;

    /// <summary>
    /// Tweak Cipher
    /// </summary>
    public required SymmetricAlgorithm tweakCipher;

    /// <summary>
    /// Tweak
    /// </summary>
    public required byte[] tweak;

    /// <summary>
    /// Xor
    /// </summary>
    public required byte[] xor;

    /// <summary>
    /// Encrypted Tweak
    /// </summary>
    public required byte[] encryptedTweak;

    #endregion Properties

}
