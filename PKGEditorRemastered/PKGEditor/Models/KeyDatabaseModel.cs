using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Legacy Key Database Dictionaries and Preserved JSON Extension Members
/// </summary>
internal sealed class KeyDatabaseModel
{

    #region Properties

    /// <summary>
    /// Passcodes Indexed by Content ID
    /// </summary>
    public Dictionary<string, string> Passcodes { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// EKPFS Keys Indexed by Content ID
    /// </summary>
    public Dictionary<string, string> EKPFS { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// XTS Key Pairs Indexed by Content ID or Digest-Specific ID
    /// </summary>
    public Dictionary<string, XTSKeyModel> XTS { get; } = new(StringComparer.Ordinal);

    /// <summary>
    /// Unrecognized JSON Members Preserved Across Saves
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> AdditionalMembers { get; } = new(StringComparer.Ordinal);

    #endregion Properties

}
