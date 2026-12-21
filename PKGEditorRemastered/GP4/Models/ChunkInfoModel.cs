using System.Collections.Generic;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing Chunk Information with Properties for Chunk Count, Scenario Count, Chunks, Scenarios,
/// and Scenarios Info, Used for XML Serialization (PlayGo)
/// </summary>
[XmlType(TypeName = "ChunkInfo")]
public class ChunkInfoModel
{

    #region Properties

    /// <summary>
    /// The Number of Chunks in the Model
    /// </summary>
    [XmlAttribute(AttributeName = "chunk_count")]
    public int ChunkCount;

    /// <summary>
    /// The Number of Scenarios in the Model
    /// </summary>
    [XmlAttribute(AttributeName = "scenario_count")]
    public int ScenarioCount;

    /// <summary>
    /// A List of <see cref="ChunkModel"/> Objects Representing the Chunks
    /// </summary>
    [XmlArrayItem(Type = typeof(ChunkModel), ElementName = "chunk")]
    [XmlArray(ElementName = "chunks")]
    public List<ChunkModel> Chunks = [];

    /// <summary>
    /// A <see cref="ScenariosModel"/> Object Representing the Scenarios
    /// </summary>
    [XmlElement(ElementName = "scenarios")]
    public ScenariosModel? Scenarios;

    /// <summary>
    /// A List of <see cref="ScenarioInfoModel"/> Objects Representing the Scenarios Info
    /// </summary>
    [XmlArrayItem(Type = typeof(ScenarioInfoModel), ElementName = "scenario_info")]
    [XmlArray(ElementName = "scenarios_info")]
    public List<ScenarioInfoModel>? ScenariosInfo;

    #endregion Properties

}
