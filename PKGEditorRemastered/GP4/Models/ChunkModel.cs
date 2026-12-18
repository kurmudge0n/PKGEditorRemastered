using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing a chunk model with properties for ID, layer number, and label, used for XML serialization.
/// </summary>
[XmlType(TypeName = "Chunk")]
public class ChunkModel
{

    #region Properties

    /// <summary>
    /// The unique identifier for the chunk model.
    /// </summary>
    [XmlAttribute(AttributeName = "id")]
    public int ID;

    /// <summary>
    /// The layer number of the chunk model.
    /// </summary>
    [XmlAttribute(AttributeName = "layer_no")]
    public int LayerNumber;

    /// <summary>
    /// The label associated with the chunk model. This property is optional and can be null.
    /// </summary>
    [XmlAttribute(AttributeName = "label")]
    public string? Label;

    #endregion Properties

}
