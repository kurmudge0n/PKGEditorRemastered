using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A class representing a collection of files in the GP4 model.
/// </summary>
[XmlType(TypeName = "Files")]
public class FilesModel
{

    #region Properties

    /// <summary>
    /// The image number associated with the files.
    /// </summary>
    [XmlAttribute("img_no")]
    public int ImageNumber;

    /// <summary>
    /// The list of GP4 file models contained in this collection.
    /// </summary>
    [XmlElement(ElementName = "file")]
    public List<GP4FileModel> Files = [];

    #endregion Properties

}
