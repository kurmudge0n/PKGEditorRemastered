using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.SFO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace PKGEditorRemastered.GP4.Helpers;

/// <summary>
/// Provides Validation Methods for GP4 Projects
/// </summary>
public partial class GP4Validators
{

    #region Private Fields

    /// <summary>
    /// Common Tests for All PKG Types
    /// </summary>
    private static readonly List<Func<GP4Project, string, ValidateResultModel?>> s_commonChecks =
    [
        CheckPasscode,
        CheckAllFilesExist,
        CheckDuplicateFilenames,
        CheckContentIDLength,
        CheckContentIDFormat,
        CheckPKGVolumeType,
    ];

    /// <summary>
    /// SFO Related Tests for All PKG Types
    /// </summary>
    private static readonly List<Func<GP4Project, string, ParamSFO, ValidateResultModel?>> s_sfoChecks =
    [
        CheckContentIDMatchesSFO,
        CheckContentIDMatchesTitleIDSFO,
        CheckCategoryMatchesPKGType
    ];

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Validates the GP4 Project and Returns a List of Validation Results
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="projDir">Directory Path</param>
    /// <returns>A list of <see cref="ValidateResultModel"/> indicating the validation results.</returns>
    public static List<ValidateResultModel> ValidateProject(GP4Project proj, string projDir)
    {
        List<ValidateResultModel> retVal = [];

        foreach (Func<GP4Project, string, ValidateResultModel?> check in s_commonChecks)
        {
            ValidateResultModel? result = check(proj, projDir);

            if (result is not null)
            {
                retVal.Add(result);
            }
        }

        // Checks with project and SFO file
        if (
            proj.Files.Files.FirstOrDefault(
                f => f.TargetPath == $"{Constants.DIRECTORY_SCE_SYS}/{Constants.FILE_PARAM_SFO}"
            )
                is GP4FileModel sfoFile
            && Path.Combine(projDir, sfoFile.SourcePath) is string sfoPath
            && File.Exists(sfoPath)
        )
        {
            ParamSFO? sfoObject = null;

            try
            {
                using FileStream f = File.OpenRead(sfoPath);

                sfoObject = ParamSFO.FromStream(f);
            }
            catch (Exception e)
            {
                retVal.Add(ValidateResultModel.Fatal("Could not load param.sfo file: " + e.Message));
            }

            if (sfoObject is not null)
            {
                foreach (Func<GP4Project, string, ParamSFO, ValidateResultModel?> check in s_sfoChecks)
                {
                    ValidateResultModel? result = check(proj, projDir, sfoObject);

                    if (result is not null)
                    {
                        retVal.Add(result);
                    }
                }
            }
        }
        else
        {
            retVal.Add(
                ValidateResultModel.Fatal($"Required file {Constants.DIRECTORY_SCE_SYS}/param.sfo is missing.")
            );
        }

        return retVal;
    }

    #endregion Public Methods

    #region Private Partial Methods

    /// <summary>
    /// Gets the Content ID Format Regular Expression
    /// </summary>
    /// <returns>Content ID Format Regular Expression</returns>
    [GeneratedRegex("^[A-Z]{2}[0-9]{4}-[A-Z]{4}[0-9]{5}_00-[A-Z0-9]{16}$")]
    private static partial Regex ContentIDRegex();

    #endregion Private Partial Methods

    #region Private Methods

    /// <summary>
    /// Checks the Passcode for Validity
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckPasscode(GP4Project proj, string dir)
    {
        return proj.Volume.Package.Passcode is not { Length: 32 }
            ? ValidateResultModel.Fatal("Passcode must be 32 characters long.")
            : null;
    }

    /// <summary>
    /// Checks That All Files Exist
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckAllFilesExist(GP4Project proj, string dir)
    {
        string? missingFiles = proj.Files.Files
            .Where(file => !File.Exists(Path.Combine(dir, file.SourcePath)))
            .Aggregate(
                (string?)null,
                (current, file) => current is null
                    ? file.SourcePath
                    : $"{current}, {file.SourcePath}"
            );

        if (missingFiles is not null)
        {
            return ValidateResultModel.Fatal("Could not find source file(s): " + missingFiles);
        }

        return null;
    }

    /// <summary>
    /// Checks for Duplicate Filenames
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckDuplicateFilenames(GP4Project proj, string dir)
    {
        string? dupeFiles = proj.Files.Files
            .GroupBy(file => file.TargetPath)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .Aggregate(
                (string?)null,
                (current, file) => current is null
                    ? file
                    : $"{current}, {file}"
            );

        if (dupeFiles is not null)
        {
            return ValidateResultModel.Fatal("PKG has duplicate filename(s): " + dupeFiles);
        }

        return null;
    }

    /// <summary>
    /// Checks the Format of the Content ID
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckContentIDFormat(GP4Project proj, string dir)
    {
        string? pkgContentID = proj.Volume.Package.ContentID;
        Regex contentIDReg = ContentIDRegex();

        if (pkgContentID is not null && contentIDReg.IsMatch(pkgContentID))
        {
            return null;
        }

        return ValidateResultModel.Warning(
            "PKG Content ID is the wrong format."
                + " Format should be XXYYYY-XXXXYYYYY_00-ZZZZZZZZZZZZZZZZ, where X is a letter, Y is a number"
                + ", and Z is either."
        );
    }

    /// <summary>
    /// Checks the Length of the Content ID
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckContentIDLength(GP4Project proj, string dir)
    {
        if (proj.Volume.Package.ContentID is not { Length: 36 })
        {
            return ValidateResultModel.Fatal("PKG Content ID must be 36 characters long.");
        }

        return null;
    }

    /// <summary>
    /// Checks the PKG Volume Type for Validity
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckPKGVolumeType(GP4Project proj, string dir)
    {
        VOLUME_TYPE pkgType = proj.Volume.Type;

        switch (pkgType)
        {
            case VOLUME_TYPE.PKGPS4App:
                break;
            case VOLUME_TYPE.PKGPS4ACData:
                break;
            case VOLUME_TYPE.PKGPS4ACNoData:
                break;
            default:
                return ValidateResultModel.Fatal(
                    "Unsupported PKG volume type: " + pkgType
                );
        }

        return null;
    }

    /// <summary>
    /// Checks If the Content ID Matches the CONTENT_ID in the SFO
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <param name="sfo">A <see cref="ParamSFO"/> Instance</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckContentIDMatchesSFO(
        GP4Project proj,
        string dir,
        ParamSFO sfo
    )
    {
        string? pkgContentID = proj.Volume.Package.ContentID;
        string? sfoContentID = sfo[Constants.SFO_KEY_CONTENT_ID]?.ToString();

        if (pkgContentID is null || pkgContentID != sfoContentID)
        {
            return ValidateResultModel.Warning(
                $"PKG Content ID {pkgContentID} does not match CONTENT_ID {sfoContentID} in param.sfo."
            );
        }

        return null;
    }

    /// <summary>
    /// Checks If the Content ID Matches the TITLE_ID in the SFO
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <param name="sfo">A <see cref="ParamSFO"/> Instance</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckContentIDMatchesTitleIDSFO(
        GP4Project proj,
        string dir,
        ParamSFO sfo
    )
    {
        string? sfoContentID = sfo[Constants.SFO_KEY_CONTENT_ID]?.ToString();
        string? sfoTitleID = sfo[Constants.SFO_KEY_TITLE_ID]?.ToString();

        if (
            sfoContentID is not null
            && sfoContentID.Length >= 7
            && sfoTitleID is not null
            && sfoContentID[7..].StartsWith(sfoTitleID)
        )
        {
            return null;
        }

        return ValidateResultModel.Warning(
            $"SFO TITLE_ID {sfoTitleID} does not match the CONTENT_ID {sfoContentID}."
        );
    }

    /// <summary>
    /// Checks If the CATEGORY in the SFO Matches the PKG Volume Type
    /// </summary>
    /// <param name="proj">A <see cref="GP4Project"/> Instance</param>
    /// <param name="dir">Directory Path</param>
    /// <param name="sfo">A <see cref="ParamSFO"/> Instance</param>
    /// <returns>A <see cref="ValidateResultModel"/> indicating the result of the validation.</returns>
    private static ValidateResultModel? CheckCategoryMatchesPKGType(
        GP4Project proj,
        string dir,
        ParamSFO sfo
    )
    {
        string? sfoCategory = sfo[Constants.SFO_KEY_CATEGORY]?.ToString();
        VOLUME_TYPE pkgType = proj.Volume.Type;
        bool ok = true;

        switch (pkgType)
        {
            case VOLUME_TYPE.PKGPS4App:
                if (sfoCategory is null || !sfoCategory.StartsWith("g", StringComparison.CurrentCulture))
                {
                    ok = false;
                }

                break;

            case VOLUME_TYPE.PKGPS4ACData:
            case VOLUME_TYPE.PKGPS4ACNoData:
            case VOLUME_TYPE.PKGPS4Theme:
            case VOLUME_TYPE.PKGPS4SfTheme:
                if (sfoCategory != "ac")
                {
                    ok = false;
                }

                break;
        }

        if (!ok)
        {
            return ValidateResultModel.Warning(
                $"SFO CATEGORY {sfoCategory} is not valid for PKG volume type {pkgType}."
            );
        }

        return null;
    }

    #endregion Private Methods

}
