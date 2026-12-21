using System.Collections.Generic;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Directory Model That Represents a Directory in a File System
/// </summary>
[XmlType(TypeName = "Dir")]
public class DirectoryModel
{

    #region Properties

    /// <summary>
    /// The Name of the Target Directory
    /// </summary>
    [XmlAttribute("targ_name")]
    public required string TargetName;

    /// <summary>
    /// The List of Child Directories Contained Within This Directory
    /// </summary>
    [XmlElement(ElementName = "dir")]
    public List<DirectoryModel> Children = [];

    /// <summary>
    /// The Parent Directory of This Directory
    /// </summary>
    /// <remarks>
    /// This property is ignored during XML serialization.
    /// </remarks>
    [XmlIgnore]
    public DirectoryModel? Parent;

    /// <summary>
    /// The Full Path of the Directory by Traversing Its Parent Directories
    /// </summary>
    public string Path
    {
        get
        {
            string retVal = string.Empty;
            DirectoryModel? dir = this;

            while (dir is not null)
            {
                retVal = dir.TargetName + "/" + retVal;
                dir = dir.Parent;
            }

            return retVal;
        }
    }

    #endregion Properties

}
