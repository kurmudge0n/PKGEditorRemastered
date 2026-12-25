namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the Content Types That Identify the Kind of a PKG
/// </summary>
public enum CONTENT_TYPE : int
{
    /// <summary>
    /// A Game Data Package, such as an Application (pkg_ps4_app), Patch (pkg_ps4_patch), or Remaster (pkg_ps4_remaster)
    /// </summary>
    GD = 0x1A,

    /// <summary>
    /// An Add-On Content Package, such as a DLC (pkg_ps4_ac_data), SHAREfactory Theme (pkg_ps4_sf_theme),
    /// or System Theme (pkg_ps4_theme)
    /// </summary>
    AC = 0x1B,

    /// <summary>
    /// An Add-On Content Package That Acts Purely as an Entitlement Key or Unlocker Without Any Actual Content,
    /// such as a DLC (pkg_ps4_ac_nodata)
    /// </summary>
    AL = 0x1C,

    /// <summary>
    /// A Patch Package That Contains Only the Differences Between Two Versions of a Game, Such as a
    /// Patch (pkg_ps4_patch_delta)
    /// </summary>
    DP = 0x1E

}
