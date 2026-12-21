using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing a Chunk Model with Properties for ID, Layer Number, and Label, Used for XML Serialization
/// </summary>
[XmlType(TypeName = "Chunk")]
public class ChunkModel
{

    #region Properties

    /// <summary>
    /// The Unique Identifier for the Chunk Model
    /// </summary>
    [XmlAttribute(AttributeName = "id")]
    public int ID;

    /// <summary>
    /// The Layer Number of the Chunk Model
    /// </summary>
    [XmlAttribute(AttributeName = "layer_no")]
    public int LayerNumber;

    /// <summary>
    /// The Label Associated with the Chunk Model
    /// </summary>
    /// <remarks>
    /// This property is optional and can be null.
    /// </remarks>
    [XmlAttribute(AttributeName = "label")]
    public string? Label;

    #endregion Properties

}
