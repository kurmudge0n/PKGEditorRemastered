using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing a collection of scenarios in the GP4 model.
/// </summary>
[XmlType(TypeName = "Scenarios")]
public class ScenariosModel
{

    #region Properties

    /// <summary>
    /// The default scenario ID.
    /// </summary>
    [XmlAttribute(AttributeName = "default_id")]
    public int DefaultID;

    /// <summary>
    /// The list of scenarios in the collection.
    /// </summary>
    [XmlElement(Type = typeof(ScenarioModel), ElementName = "scenario")]
    public List<ScenarioModel> Scenarios = [];

    #endregion Properties

}
