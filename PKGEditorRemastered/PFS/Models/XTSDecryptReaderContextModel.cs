using System.Security.Cryptography;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// XTS Decrypt Reader Context Model
/// </summary>
public class XTSDecryptReaderContextModel
{

    #region Properties

    /// <summary>
    /// The cipher used for decryption
    /// </summary>
    public required SymmetricAlgorithm Cipher;

    /// <summary>
    /// The tweak cipher used for decryption
    /// </summary>
    public required SymmetricAlgorithm TweakCipher;

    /// <summary>
    /// The tweak value used for decryption
    /// </summary>
    public required byte[] Tweak;

    /// <summary>
    /// The XOR value used for decryption
    /// </summary>
    public required byte[] XOR;

    /// <summary>
    /// The encrypted tweak value used for decryption
    /// </summary>
    public required byte[] EncryptedTweak;

    #endregion Properties

}
