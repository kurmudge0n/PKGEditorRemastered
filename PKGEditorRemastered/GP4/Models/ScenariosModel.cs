using System.Collections.Generic;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing a Collection of Scenarios in the GP4 Model
/// </summary>
[XmlType(TypeName = "Scenarios")]
public class ScenariosModel
{

    #region Properties

    /// <summary>
    /// The Default Scenario ID
    /// </summary>
    [XmlAttribute(AttributeName = "default_id")]
    public int DefaultID;

    /// <summary>
    /// The List of Scenarios in the Collection
    /// </summary>
    [XmlElement(Type = typeof(ScenarioModel), ElementName = "scenario")]
    public List<ScenarioModel> Scenarios = [];

    #endregion Properties

}
