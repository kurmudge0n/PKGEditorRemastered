using System.Collections.Generic;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing Scenario Information, Including ID, Type, and Associated Language Details
/// </summary>
[XmlType(TypeName = "ScenarioInfo")]
public class ScenarioInfoModel
{

    #region Properties

    /// <summary>
    /// The Unique Identifier for the Scenario
    /// </summary>
    [XmlAttribute("id")]
    public int ID;

    /// <summary>
    /// The Type of the Scenario
    /// </summary>
    [XmlAttribute("type")]
    public string? Type;

    /// <summary>
    /// The List of Language-Specific Details Associated with the Scenario
    /// </summary>
    [XmlElement(ElementName = "lang")]
    public List<ScenarioLanguageModel>? Languages;

    #endregion Properties

}
