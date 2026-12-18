using PKGEditorRemastered.GP4.Enums;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// Collection of data to use when building a PKG.
/// </summary>
public class PKGPropertiesModel
{

    #region Properties

    /// <summary>
    /// The volume type (should be one of the pkg_* types)
    /// </summary>
    public VOLUME_TYPE VolumeType;

    /// <summary>
    /// 36 Character ID for the PKG
    /// </summary>
    public required string ContentID;

    /// <summary>
    /// 32 Character Passcode
    /// </summary>
    public required string Passcode;

    /// <summary>
    /// The volume timestamp.
    /// </summary>
    public DateTime TimeStamp;

    /// <summary>
    /// 32 Hex Character Entitlement Key (For AC, AL only)
    /// </summary>
    public string? EntitlementKey;

    /// <summary>
    /// The creation date/time. Leave as default(DateTime) to disable
    /// </summary>
    public DateTime CreationDate;

    /// <summary>
    /// Set to true to use the creation time in addition to the date
    /// </summary>
    public bool UseCreationTime;

    /// <summary>
    /// The root of the directory tree for the PFS image.
    /// </summary>
    public required PFS.Builders.FSDir RootDir;

    #endregion Properties

    /// <summary>
    /// From GP4
    /// </summary>
    /// <param name="project">Project</param>
    /// <param name="projDir">Proj Dir</param>
    /// <returns>PKG Properties Model Result</returns>
    public static PKGPropertiesModel FromGP4(
        GP4.GP4Project project,
        string projDir
    )
    {
        DateTime CreationDate;
        bool UseCreationTime = false;

        if (string.IsNullOrWhiteSpace(project.Volume.Package.CreationDate))
        {
            CreationDate = default;
        }
        else if (project.Volume.Package.CreationDate == "actual_datetime")
        {
            CreationDate = default;

            UseCreationTime = true;
        }
        else
        {
            string[] split = project.Volume.Package.CreationDate.Split(' ');

            UseCreationTime = split.Length == 2; // Date and time specified

            CreationDate = DateTime.Parse(project.Volume.Package.CreationDate).ToUniversalTime();
        }

        return new PKGPropertiesModel
        {
            ContentID = project.Volume.Package.ContentID
                ?? throw new InvalidDataException("The GP4 package content ID is missing."),
            VolumeType = project.Volume.Type,
            Passcode = project.Volume.Package.Passcode
                ?? throw new InvalidDataException("The GP4 package passcode is missing."),
            TimeStamp = project.Volume.Timestamp,
            EntitlementKey = project.Volume.Package.EntitlementKey,
            CreationDate = CreationDate,
            UseCreationTime = UseCreationTime,
            RootDir = PFS.Models.PFSPropertiesModel.BuildFSTree(project, projDir)
        };
    }
}
