using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class that represents the language-specific details of a scenario.
/// </summary>
[XmlType(TypeName = "ScenarioLang")]
public class ScenarioLanguageModel
{

    #region Properties

    /// <summary>
    /// Type of the scenario language model.
    /// </summary>
    [XmlAttribute("type")]
    public string? Type;

    /// <summary>
    /// Name of the scenario language model.
    /// </summary>
    [XmlAttribute("name")]
    public string? Name;

    #endregion Properties

}
