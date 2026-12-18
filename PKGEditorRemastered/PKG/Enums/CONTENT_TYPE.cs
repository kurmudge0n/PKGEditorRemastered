namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Content Type
/// </summary>
public enum CONTENT_TYPE : int
{
    /* pkg_ps4_app, pkg_ps4_patch, pkg_ps4_remaster */

    /// <summary>
    /// GD
    /// </summary>
    GD = 0x1A,
    /* pkg_ps4_ac_data, pkg_ps4_sf_theme, pkg_ps4_theme */

    /// <summary>
    /// AC
    /// </summary>
    AC = 0x1B,
    /* pkg_ps4_ac_nodata */

    /// <summary>
    /// AL
    /// </summary>
    AL = 0x1C,
    /* pkg_ps4_delta_patch */

    /// <summary>
    /// DP
    /// </summary>
    DP = 0x1E,
}
