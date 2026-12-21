namespace PKGEditorRemastered.Helpers;

/// <summary>
/// Defines Constants Shared Throughout the Application
/// </summary>
public static class Constants
{

    #region Constants

    /// <summary>
    /// The Path Segment Representing the Current Directory
    /// </summary>
    public const string DOT = ".";

    /// <summary>
    /// The Path Segment Representing the Parent Directory
    /// </summary>
    public const string DOT_DOT = "..";

    /// <summary>
    /// The Directory Containing Package System Files
    /// </summary>
    public const string DIRECTORY_SCE_SYS = "sce_sys";

    /// <summary>
    /// The Name of the PFS User Root Directory
    /// </summary>
    public const string DIRECTORY_UROOT = "uroot";

    /// <summary>
    /// The Filename of the Package Keystone
    /// </summary>
    public const string FILE_KEYSTONE = "keystone";

    /// <summary>
    /// The Filename of the PFS Flat Path Table
    /// </summary>
    public const string FILE_FLAT_PATH_TABLE = "flat_path_table";

    /// <summary>
    /// The Filename of the PFS Collision Resolver
    /// </summary>
    public const string FILE_COLLISION_RESOLVER = "collision_resolver";

    /// <summary>
    /// The Filename of the Inner PFS Image Within an Outer PFS
    /// </summary>
    public const string FILE_PFS_IMAGE_DAT = "pfs_image.dat";

    /// <summary>
    /// The Default 32-Character PKG Code Key Consisting Entirely of Zeroes
    /// </summary>
    public const string DEFAULT_CODE_KEY = "00000000000000000000000000000000";

    /// <summary>
    /// The Hexadecimal Value 0x1
    /// </summary>
    public const int HEX_1 = 0x1;

    /// <summary>
    /// The Hexadecimal Value 0x2
    /// </summary>
    public const int HEX_2 = 0x2;

    /// <summary>
    /// The Hexadecimal Value 0x4
    /// </summary>
    public const int HEX_4 = 0x4;

    /// <summary>
    /// The Hexadecimal Value 0x8
    /// </summary>
    public const int HEX_8 = 0x8;

    /// <summary>
    /// The Hexadecimal Value 0x10
    /// </summary>
    public const int HEX_10 = 0x10;

    /// <summary>
    /// The Hexadecimal Value 0x18
    /// </summary>
    public const int HEX_18 = 0x18;

    /// <summary>
    /// The Hexadecimal Value 0x30
    /// </summary>
    public const int HEX_30 = 0x30;

    /// <summary>
    /// The Hexadecimal Value 0x400
    /// </summary>
    public const int HEX_400 = 0x400;

    /// <summary>
    /// The Hexadecimal Value 0x1000
    /// </summary>
    public const int HEX_1000 = 0x1000;

    /// <summary>
    /// The Hexadecimal Value 0x10000
    /// </summary>
    public const int HEX_10000 = 0x10000;

    /// <summary>
    /// The Unsigned Hexadecimal Value 0x80000000
    /// </summary>
    public const uint HEX_80000000 = 0x80000000u;

    /// <summary>
    /// The PKG File Magic String
    /// </summary>
    public const string MAGIC_PKG = "\u007FCNT";

    /// <summary>
    /// The PFSC File Magic Number (Little-Endian)
    /// </summary>
    public const int MAGIC_PSFC_LE = 0x43534650;

    /// <summary>
    /// The PFSC File Magic Number (Big-Endian)
    /// </summary>
    public const int MAGIC_PSFC_BE = 0x50465343;

    /// <summary>
    /// The Unsigned Integer Value Zero
    /// </summary>
    public const uint UINT32_ZERO = 0u;

    #endregion Constants

}
