using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing a scenario model with properties for ID, type, initial chunk count, label, and chunks.
/// </summary>
[XmlType(TypeName = "Scenario")]
public class ScenarioModel
{

    #region Properties

    /// <summary>
    /// The ID of the scenario.
    /// </summary>
    [XmlAttribute(AttributeName = "id")]
    public int ID;

    /// <summary>
    /// The type of the scenario.
    /// </summary>
    [XmlAttribute(AttributeName = "type")]
    public string? Type;

    /// <summary>
    /// The initial chunk count of the scenario.
    /// </summary>
    [XmlAttribute(AttributeName = "initial_chunk_count")]
    public int InitialChunkCount;

    /// <summary>
    /// The label of the scenario.
    /// </summary>
    [XmlAttribute(AttributeName = "label")]
    public string? Label;

    /// <summary>
    /// The chunks of the scenario, represented as a string.
    /// </summary>
    [XmlText]
    public string? Chunks;

    #endregion Properties

}
