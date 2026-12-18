using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing chunk information with properties for chunk count, scenario count, chunks, scenarios,
/// and scenarios info, used for XML serialization (PlayGo).
/// </summary>
[XmlType(TypeName = "ChunkInfo")]
public class ChunkInfoModel
{

    #region Properties

    /// <summary>
    /// The number of chunks in the model.
    /// </summary>
    [XmlAttribute(AttributeName = "chunk_count")]
    public int ChunkCount;

    /// <summary>
    /// The number of scenarios in the model.
    /// </summary>
    [XmlAttribute(AttributeName = "scenario_count")]
    public int ScenarioCount;

    /// <summary>
    /// A list of <see cref="ChunkModel"/> objects representing the chunks.
    /// </summary>
    [XmlArrayItem(Type = typeof(ChunkModel), ElementName = "chunk")]
    [XmlArray(ElementName = "chunks")]
    public List<ChunkModel> Chunks = [];

    /// <summary>
    /// A <see cref="ScenariosModel"/> object representing the scenarios.
    /// </summary>
    [XmlElement(ElementName = "scenarios")]
    public ScenariosModel? Scenarios;

    /// <summary>
    /// A list of <see cref="ScenarioInfoModel"/> objects representing the scenarios info.
    /// </summary>
    [XmlArrayItem(Type = typeof(ScenarioInfoModel), ElementName = "scenario_info")]
    [XmlArray(ElementName = "scenarios_info")]
    public List<ScenarioInfoModel>? ScenariosInfo;

    #endregion Properties

}
