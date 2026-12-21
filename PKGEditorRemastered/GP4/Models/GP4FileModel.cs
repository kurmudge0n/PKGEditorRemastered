using System.IO;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// Represents a File in the GP4 Project
/// </summary>
[XmlType(TypeName = "Gp4File")]
public class GP4FileModel
{

    #region Properties

    /// <summary>
    /// The Target Path of the File in the GP4 Project
    /// </summary>
    [XmlAttribute("targ_path")]
    public required string TargetPath;

    /// <summary>
    /// The Original Path of the File, If Specified
    /// </summary>
    /// <remarks>
    /// This is optional and may be null.
    /// </remarks>
    [XmlAttribute("orig_path")]
    public string? OriginalPath;

    /// <summary>
    /// Gets the Source Path of the File
    /// </summary>
    /// <remarks>
    /// If OriginalPath is specified, it returns that; otherwise, it returns the TargetPath with platform-native
    /// directory separators.
    /// </remarks>
    [XmlIgnore]
    public string SourcePath
    {
        get => OriginalPath ?? TargetPath.Replace('/', Path.DirectorySeparatorChar);
    }

    /// <summary>
    /// Gets the File Name From the TargetPath
    /// </summary>
    public string FileName
    {
        get => TargetPath[(TargetPath.LastIndexOf('/') + 1)..];
    }

    /// <summary>
    /// Gets the Directory Name From the TargetPath
    /// </summary>
    public string DirName
    {
        get => TargetPath[..(TargetPath.LastIndexOf('/') + 1)];
    }

    #endregion Properties

}
