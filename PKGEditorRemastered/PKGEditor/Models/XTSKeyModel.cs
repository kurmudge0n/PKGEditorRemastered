using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Immutable XTS Key Pair Without Secret Values in Its Default String Representation
/// </summary>
public sealed class XTSKeyModel
{

    #region Constructors

    /// <summary>
    /// Initializes a Stored XTS Key Pair
    /// </summary>
    /// <param name="data">Hexadecimal Data Key</param>
    /// <param name="tweak">Hexadecimal Tweak Key</param>
    internal XTSKeyModel(string data, string tweak)
    {
        Data = data;

        Tweak = tweak;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Hexadecimal Data Key
    /// </summary>
    public string Data { get; }

    /// <summary>
    /// Hexadecimal Tweak Key
    /// </summary>
    public string Tweak { get; }

    /// <summary>
    /// Unrecognized JSON Members Preserved Across Saves
    /// </summary>
    [JsonInclude]
    [JsonExtensionData]
    internal Dictionary<string, JsonElement> AdditionalMembers { get; init; } = new(StringComparer.Ordinal);

    #endregion Properties

}
