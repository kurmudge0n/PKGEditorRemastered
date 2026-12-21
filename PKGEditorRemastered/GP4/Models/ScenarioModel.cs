using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing a Scenario Model with Properties for ID, Type, Initial Chunk Count, Label, and Chunks
/// </summary>
[XmlType(TypeName = "Scenario")]
public class ScenarioModel
{

    #region Properties

    /// <summary>
    /// The ID of the Scenario
    /// </summary>
    [XmlAttribute(AttributeName = "id")]
    public int ID;

    /// <summary>
    /// The Type of the Scenario
    /// </summary>
    [XmlAttribute(AttributeName = "type")]
    public string? Type;

    /// <summary>
    /// The Initial Chunk Count of the Scenario
    /// </summary>
    [XmlAttribute(AttributeName = "initial_chunk_count")]
    public int InitialChunkCount;

    /// <summary>
    /// The Label of the Scenario
    /// </summary>
    [XmlAttribute(AttributeName = "label")]
    public string? Label;

    /// <summary>
    /// The Chunks of the Scenario, Represented as a String
    /// </summary>
    [XmlText]
    public string? Chunks;

    #endregion Properties

}
