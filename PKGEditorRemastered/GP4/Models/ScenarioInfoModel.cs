using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing scenario information, including ID, type, and associated language details.
/// </summary>
[XmlType(TypeName = "ScenarioInfo")]
public class ScenarioInfoModel
{

    #region Properties

    /// <summary>
    /// The unique identifier for the scenario.
    /// </summary>
    [XmlAttribute("id")]
    public int ID;

    /// <summary>
    /// The type of the scenario.
    /// </summary>
    [XmlAttribute("type")]
    public string? Type;

    /// <summary>
    /// The list of language-specific details associated with the scenario.
    /// </summary>
    [XmlElement(ElementName = "lang")]
    public List<ScenarioLanguageModel>? Languages;

    #endregion Properties

}
