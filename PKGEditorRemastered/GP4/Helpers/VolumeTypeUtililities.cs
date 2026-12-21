using PKGEditorRemastered.GP4.Enums;
using System;

namespace PKGEditorRemastered.GP4.Helpers;

/// <summary>
/// Provides Utility Methods for Working with Volume Types in the GP4 Context
/// </summary>
public static class VolumeTypeUtililities
{

    #region Public Methods

    /// <summary>
    /// Converts a String Representation of a Volume Type to Its Corresponding <see cref="VOLUME_TYPE"/> Enum Value
    /// </summary>
    /// <param name="s">A String</param>
    /// <returns>The corresponding <see cref="VOLUME_TYPE"/> enum value.</returns>
    public static VOLUME_TYPE OfString(string s)
    {
        return s switch
        {
            "bd25" => VOLUME_TYPE.BD25,
            "bd50" => VOLUME_TYPE.BD50,
            "bd50_50" => VOLUME_TYPE.BD5050,
            "bd50_25" => VOLUME_TYPE.BD5025,
            "bd25_50" => VOLUME_TYPE.BD2550,
            "exfat" => VOLUME_TYPE.exFAT,
            "pfs_plain" => VOLUME_TYPE.PFSPlain,
            "pfs_signed" => VOLUME_TYPE.PFSSigned,
            "pfs_nested" => VOLUME_TYPE.PFSNested,
            "pkg_ps4_app" => VOLUME_TYPE.PKGPS4App,
            "pkg_ps4_patch" => VOLUME_TYPE.PKGPS4Patch,
            "pkg_ps4_remaster" => VOLUME_TYPE.PKGPS4Remaster,
            "pkg_ps4_ac_data" => VOLUME_TYPE.PKGPS4ACData,
            "pkg_ps4_ac_nodata" => VOLUME_TYPE.PKGPS4ACNoData,
            "pkg_ps4_sf_theme" => VOLUME_TYPE.PKGPS4SfTheme,
            "pkg_ps4_theme" => VOLUME_TYPE.PKGPS4Theme,
            _ => throw new Exception("Unknown Volume Type: " + s),
        };
    }

    /// <summary>
    /// Converts a <see cref="VOLUME_TYPE"/> Enum Value to Its Corresponding String Representation
    /// </summary>
    /// <param name="type">Volume Type</param>
    /// <returns>The corresponding string representation of the <see cref="VOLUME_TYPE"/> enum value.</returns>
    public static string ToSerializedString(VOLUME_TYPE type)
    {
        return type switch
        {
            VOLUME_TYPE.BD25 => "bd25",
            VOLUME_TYPE.BD50 => "bd50",
            VOLUME_TYPE.BD5050 => "bd50_50",
            VOLUME_TYPE.BD5025 => "bd50_25",
            VOLUME_TYPE.BD2550 => "bd25_50",
            VOLUME_TYPE.exFAT => "exfat",
            VOLUME_TYPE.PFSPlain => "pfs_plain",
            VOLUME_TYPE.PFSSigned => "pfs_signed",
            VOLUME_TYPE.PFSNested => "pfs_nested",
            VOLUME_TYPE.PKGPS4App => "pkg_ps4_app",
            VOLUME_TYPE.PKGPS4Patch => "pkg_ps4_patch",
            VOLUME_TYPE.PKGPS4Remaster => "pkg_ps4_remaster",
            VOLUME_TYPE.PKGPS4ACData => "pkg_ps4_ac_data",
            VOLUME_TYPE.PKGPS4ACNoData => "pkg_ps4_ac_nodata",
            VOLUME_TYPE.PKGPS4SfTheme => "pkg_ps4_sf_theme",
            VOLUME_TYPE.PKGPS4Theme => "pkg_ps4_theme",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown volume type.")
        };
    }

    #endregion Public Methods

}
