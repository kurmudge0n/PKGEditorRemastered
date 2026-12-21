using System.Collections.Generic;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Class Representing a Collection of Files in the GP4 Model
/// </summary>
[XmlType(TypeName = "Files")]
public class FilesModel
{

    #region Properties

    /// <summary>
    /// The Image Number Associated with the Files
    /// </summary>
    [XmlAttribute("img_no")]
    public int ImageNumber;

    /// <summary>
    /// The List of GP4 File Models Contained in This Collection
    /// </summary>
    [XmlElement(ElementName = "file")]
    public List<GP4FileModel> Files = [];

    #endregion Properties

}
