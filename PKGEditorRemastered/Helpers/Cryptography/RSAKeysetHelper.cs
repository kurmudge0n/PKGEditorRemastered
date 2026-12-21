using System.Linq;
using System.Security.Cryptography;

namespace PKGEditorRemastered.Helpers.Cryptography;

/// <summary>
/// Provides Operations Shared by RSA Keysets
/// </summary>
internal static class RSAKeysetHelper
{

    #region Internal Methods

    /// <summary>
    /// Creates Copies of All Original RSA Key Parameter Arrays
    /// </summary>
    /// <param name="parameters">RSA Parameters</param>
    /// <returns>An independent copy of the parameters.</returns>
    internal static RSAParameters Clone(RSAParameters parameters)
    {
        return new()
        {
            // Note: The .ToArray() calls are used to prevent modification of the originals
            D = parameters.D?.ToArray(),
            DP = parameters.DP?.ToArray(),
            DQ = parameters.DQ?.ToArray(),
            Exponent = parameters.Exponent?.ToArray(),
            InverseQ = parameters.InverseQ?.ToArray(),
            Modulus = parameters.Modulus?.ToArray(),
            P = parameters.P?.ToArray(),
            Q = parameters.Q?.ToArray()
        };
    }

    #endregion Internal Methods

}
