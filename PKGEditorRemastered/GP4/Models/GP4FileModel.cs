using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// Represents a file in the GP4 project.
/// </summary>
[XmlType(TypeName = "Gp4File")]
public class GP4FileModel
{

    #region Properties

    /// <summary>
    /// The target path of the file in the GP4 project.
    /// </summary>
    [XmlAttribute("targ_path")]
    public required string TargetPath;

    /// <summary>
    /// The original path of the file, if specified. This is optional and may be null.
    /// </summary>
    [XmlAttribute("orig_path")]
    public string? OriginalPath;

    /// <summary>
    /// Gets the source path of the file.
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
    /// Gets the file name from the TargetPath.
    /// </summary>
    public string FileName
    {
        get => TargetPath[(TargetPath.LastIndexOf('/') + 1)..];
    }

    /// <summary>
    /// Gets the directory name from the TargetPath.
    /// </summary>
    public string DirName
    {
        get => TargetPath[..(TargetPath.LastIndexOf('/') + 1)];
    }

    #endregion Properties

}
