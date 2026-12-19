namespace PKGEditorRemastered.Helpers;

/// <summary>
/// Defines constants shared throughout the application.
/// </summary>
public static class Constants
{

    #region Constants

    /// <summary>
    /// The path segment representing the current directory.
    /// </summary>
    public const string DOT = ".";

    /// <summary>
    /// The path segment representing the parent directory.
    /// </summary>
    public const string DOT_DOT = "..";

    /// <summary>
    /// The directory containing package system files.
    /// </summary>
    public const string DIRECTORY_SCE_SYS = "sce_sys";

    /// <summary>
    /// The name of the PFS user root directory.
    /// </summary>
    public const string DIRECTORY_UROOT = "uroot";

    /// <summary>
    /// The filename of the package keystone.
    /// </summary>
    public const string FILE_KEYSTONE = "keystone";

    /// <summary>
    /// The filename of the PFS flat path table.
    /// </summary>
    public const string FILE_FLAT_PATH_TABLE = "flat_path_table";

    /// <summary>
    /// The filename of the PFS collision resolver.
    /// </summary>
    public const string FILE_COLLISION_RESOLVER = "collision_resolver";

    /// <summary>
    /// The filename of the inner PFS image within an outer PFS.
    /// </summary>
    public const string FILE_PFS_IMAGE_DAT = "pfs_image.dat";

    /// <summary>
    /// The default 32-character PKG code key consisting entirely of zeroes.
    /// </summary>
    public const string DEFAULT_CODE_KEY = "00000000000000000000000000000000";

    /// <summary>
    /// The hexadecimal value 0x2.
    /// </summary>
    public const int HEX_2 = 0x2;

    /// <summary>
    /// The hexadecimal value 0x4.
    /// </summary>
    public const int HEX_4 = 0x4;

    /// <summary>
    /// The hexadecimal value 0x8.
    /// </summary>
    public const int HEX_8 = 0x8;

    /// <summary>
    /// The hexadecimal value 0x10.
    /// </summary>
    public const int HEX_10 = 0x10;

    /// <summary>
    /// The hexadecimal value 0x18.
    /// </summary>
    public const int HEX_18 = 0x18;

    /// <summary>
    /// The hexadecimal value 0x30.
    /// </summary>
    public const int HEX_30 = 0x30;

    /// <summary>
    /// The hexadecimal value 0x400.
    /// </summary>
    public const int HEX_400 = 0x400;

    /// <summary>
    /// The hexadecimal value 0x1000.
    /// </summary>
    public const int HEX_1000 = 0x1000;

    /// <summary>
    /// The hexadecimal value 0x10000.
    /// </summary>
    public const int HEX_10000 = 0x10000;

    /// <summary>
    /// The unsigned hexadecimal value 0x80000000.
    /// </summary>
    public const uint HEX_80000000 = 0x80000000u;

    /// <summary>
    /// The PKG file magic string.
    /// </summary>
    public const string MAGIC_PKG = "\u007FCNT";

    /// <summary>
    /// The PFSC file magic number (Little-Endian).
    /// </summary>
    public const int MAGIC_PSFC_LE = 0x43534650;

    /// <summary>
    /// The PFSC file magic number (Big-Endian).
    /// </summary>
    public const int MAGIC_PSFC_BE = 0x50465343;

    /// <summary>
    /// The unsigned integer value zero.
    /// </summary>
    public const uint UINT32_ZERO = 0u;

    #endregion Constants

}
