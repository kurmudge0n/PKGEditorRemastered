using PKGEditorRemastered.GP4.Enums;
using System;
using System.IO;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// Collection of Data to Use When Building a PKG
/// </summary>
public class PKGPropertiesModel
{

    #region Properties

    /// <summary>
    /// The Volume Type (Should Be One of the pkg_* Types)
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
    /// The Volume Timestamp
    /// </summary>
    public DateTime TimeStamp;

    /// <summary>
    /// 32 Hex Character Entitlement Key (for AC, AL Only)
    /// </summary>
    public string? EntitlementKey;

    /// <summary>
    /// The Creation date/time
    /// </summary>
    /// <remarks>
    /// Leave as default(DateTime) to disable
    /// </remarks>
    public DateTime CreationDate;

    /// <summary>
    /// Set to True to Use the Creation Time in Addition to the Date
    /// </summary>
    public bool UseCreationTime;

    /// <summary>
    /// The Root of the Directory Tree for the PFS Image
    /// </summary>
    public required PFS.Builders.PFSDirectory RootDirectory;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Builds the PKG Properties From a GP4 Project
    /// </summary>
    /// <param name="project">GP4 Project</param>
    /// <param name="projDir">GP4 Project Directory</param>
    /// <returns>The PKG properties model</returns>
    public static PKGPropertiesModel FromGP4(GP4.GP4Project project, string projDir)
    {
        DateTime creationDate;
        bool useCreationTime = false;

        if (string.IsNullOrWhiteSpace(project.Volume.Package.CreationDate))
        {
            creationDate = default;
        }
        else if (project.Volume.Package.CreationDate == "actual_datetime")
        {
            creationDate = default;

            useCreationTime = true;
        }
        else
        {
            string[] split = project.Volume.Package.CreationDate.Split(' ');

            useCreationTime = split.Length == 2; // Date and time specified

            creationDate = DateTime.Parse(project.Volume.Package.CreationDate).ToUniversalTime();
        }

        return new PKGPropertiesModel {
            ContentID = project.Volume.Package.ContentID
                ?? throw new InvalidDataException("The GP4 package content ID is missing."),
            VolumeType = project.Volume.Type,
            Passcode = project.Volume.Package.Passcode
                ?? throw new InvalidDataException("The GP4 package passcode is missing."),
            TimeStamp = project.Volume.Timestamp,
            EntitlementKey = project.Volume.Package.EntitlementKey,
            CreationDate = creationDate,
            UseCreationTime = useCreationTime,
            RootDirectory = PFS.Models.PFSPropertiesModel.BuildPFSTree(project, projDir)
        };
    }

    #endregion Public Methods

}
