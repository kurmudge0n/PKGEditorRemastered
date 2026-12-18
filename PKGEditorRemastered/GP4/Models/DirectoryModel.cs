using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A directory model that represents a directory in a file system.
/// </summary>
[XmlType(TypeName = "Dir")]
public class DirectoryModel
{

    #region Properties

    /// <summary>
    /// The name of the target directory.
    /// </summary>
    [XmlAttribute("targ_name")]
    public required string TargetName;

    /// <summary>
    /// The list of child directories contained within this directory.
    /// </summary>
    [XmlElement(ElementName = "dir")]
    public List<DirectoryModel> Children = [];

    /// <summary>
    /// The parent directory of this directory.
    /// </summary>
    /// <remarks>
    /// This property is ignored during XML serialization.
    /// </remarks>
    [XmlIgnore]
    public DirectoryModel? Parent;

    /// <summary>
    /// The full path of the directory by traversing its parent directories.
    /// </summary>
    public string Path
    {
        get
        {
            string prefix = string.Empty;
            DirectoryModel? dir = this;

            while (dir is not null)
            {
                prefix = dir.TargetName + "/" + prefix;
                dir = dir.Parent;
            }

            return prefix;
        }
    }

    #endregion Properties

}
