using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class That Represents the Language-Specific Details of a Scenario
/// </summary>
[XmlType(TypeName = "ScenarioLang")]
public class ScenarioLanguageModel
{

    #region Properties

    /// <summary>
    /// Type of the Scenario Language Model
    /// </summary>
    [XmlAttribute("type")]
    public string? Type;

    /// <summary>
    /// Name of the Scenario Language Model
    /// </summary>
    [XmlAttribute("name")]
    public string? Name;

    #endregion Properties

}
