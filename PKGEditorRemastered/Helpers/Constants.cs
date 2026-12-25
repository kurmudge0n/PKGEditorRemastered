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
    /// The Filename of the param.sfo System File Object
    /// </summary>
    public const string FILE_PARAM_SFO = "param.sfo";

    /// <summary>
    /// The Default 32-Character PKG Code Key Consisting Entirely of Zeroes
    /// </summary>
    public const string DEFAULT_CODE_KEY = "00000000000000000000000000000000";

    /// <summary>
    /// The param.sfo Key for the Application Type Entry
    /// </summary>
    public const string SFO_KEY_APP_TYPE = "APP_TYPE";

    /// <summary>
    /// The param.sfo Key for the Application Version Entry
    /// </summary>
    public const string SFO_KEY_APP_VER = "APP_VER";

    /// <summary>
    /// The param.sfo Key for the Attribute Flags Entry
    /// </summary>
    public const string SFO_KEY_ATTRIBUTE = "ATTRIBUTE";

    /// <summary>
    /// The param.sfo Key for the Attribute2 Flags Entry
    /// </summary>
    public const string SFO_KEY_ATTRIBUTE2 = "ATTRIBUTE2";

    /// <summary>
    /// The param.sfo Key for the Category Entry
    /// </summary>
    public const string SFO_KEY_CATEGORY = "CATEGORY";

    /// <summary>
    /// The param.sfo Key for the Content ID Entry
    /// </summary>
    public const string SFO_KEY_CONTENT_ID = "CONTENT_ID";

    /// <summary>
    /// The param.sfo Key for the Download Data Size Entry
    /// </summary>
    public const string SFO_KEY_DOWNLOAD_DATA_SIZE = "DOWNLOAD_DATA_SIZE";

    /// <summary>
    /// The param.sfo Key for the Format Entry
    /// </summary>
    public const string SFO_KEY_FORMAT = "FORMAT";

    /// <summary>
    /// The param.sfo Key for the Parental Level Entry
    /// </summary>
    public const string SFO_KEY_PARENTAL_LEVEL = "PARENTAL_LEVEL";

    /// <summary>
    /// The param.sfo Key for the Public Tool Information Entry
    /// </summary>
    public const string SFO_KEY_PUBTOOLINFO = "PUBTOOLINFO";

    /// <summary>
    /// The param.sfo Key for the Public Tool Version Entry
    /// </summary>
    public const string SFO_KEY_PUBTOOLVER = "PUBTOOLVER";

    /// <summary>
    /// The param.sfo Key for the System Version Entry
    /// </summary>
    public const string SFO_KEY_SYSTEM_VER = "SYSTEM_VER";

    /// <summary>
    /// The param.sfo Key for the Title Entry
    /// </summary>
    public const string SFO_KEY_TITLE = "TITLE";

    /// <summary>
    /// The param.sfo Key for the Title ID Entry
    /// </summary>
    public const string SFO_KEY_TITLE_ID = "TITLE_ID";

    /// <summary>
    /// The param.sfo Key for the Version Entry
    /// </summary>
    public const string SFO_KEY_VERSION = "VERSION";

    /// <summary>
    /// The Hexadecimal Value 0x0
    /// </summary>
    public const int HEX_0 = 0x0;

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
    /// The Hexadecimal Value 0xC
    /// </summary>
    public const int HEX_C = 0xC;

    /// <summary>
    /// The Hexadecimal Value 0xF
    /// </summary>
    public const int HEX_F = 0xF;

    /// <summary>
    /// The Hexadecimal Value 0x10
    /// </summary>
    public const int HEX_10 = 0x10;

    /// <summary>
    /// The Long Hexadecimal Value 0x10
    /// </summary>
    public const long HEX_10L = 0x10L;

    /// <summary>
    /// The Hexadecimal Value 0x14
    /// </summary>
    public const int HEX_14 = 0x14;

    /// <summary>
    /// The Long Hexadecimal Value 0x14
    /// </summary>
    public const long HEX_14L = 0x14L;

    /// <summary>
    /// The Hexadecimal Value 0x16
    /// </summary>
    public const int HEX_16 = 0x16;

    /// <summary>
    /// The Hexadecimal Value 0x18
    /// </summary>
    public const int HEX_18 = 0x18;

    /// <summary>
    /// The Hexadecimal Value 0x1C
    /// </summary>
    public const int HEX_1C = 0x1C;

    /// <summary>
    /// The Hexadecimal Value 0x20
    /// </summary>
    public const int HEX_20 = 0x20;

    /// <summary>
    /// The Hexadecimal Value 0x28
    /// </summary>
    public const int HEX_28 = 0x28;

    /// <summary>
    /// The Hexadecimal Value 0x30
    /// </summary>
    public const int HEX_30 = 0x30;

    /// <summary>
    /// The Hexadecimal Value 0x40
    /// </summary>
    public const int HEX_40 = 0x40;

    /// <summary>
    /// The Hexadecimal Value 0x70
    /// </summary>
    public const int HEX_70 = 0x70;

    /// <summary>
    /// The Hexadecimal Value 0x74
    /// </summary>
    public const int HEX_74 = 0x74;

    /// <summary>
    /// The Hexadecimal Value 0x78
    /// </summary>
    public const int HEX_78 = 0x78;

    /// <summary>
    /// The Hexadecimal Value 0x7C
    /// </summary>
    public const int HEX_7C = 0x7C;

    /// <summary>
    /// The Hexadecimal Value 0x7F
    /// </summary>
    public const int HEX_7F = 0x7F;

    /// <summary>
    /// The Hexadecimal Value 0x80
    /// </summary>
    public const int HEX_80 = 0x80;

    /// <summary>
    /// The Hexadecimal Value 0x84
    /// </summary>
    public const int HEX_84 = 0x84;

    /// <summary>
    /// The Hexadecimal Value 0x88
    /// </summary>
    public const int HEX_88 = 0x88;

    /// <summary>
    /// The Hexadecimal Value 0x8C
    /// </summary>
    public const int HEX_8C = 0x8C;

    /// <summary>
    /// The Hexadecimal Value 0x90
    /// </summary>
    public const int HEX_90 = 0x90;

    /// <summary>
    /// The Hexadecimal Value 0x94
    /// </summary>
    public const int HEX_94 = 0x94;

    /// <summary>
    /// The Hexadecimal Value 0x98
    /// </summary>
    public const int HEX_98 = 0x98;

    /// <summary>
    /// The Hexadecimal Value 0x9C
    /// </summary>
    public const int HEX_9C = 0x9C;

    /// <summary>
    /// The Hexadecimal Value 0xC0
    /// </summary>
    public const int HEX_C0 = 0xC0;

    /// <summary>
    /// The Hexadecimal Value 0xFF
    /// </summary>
    public const int HEX_FF = 0xFF;

    /// <summary>
    /// The Hexadecimal Value 0x100
    /// </summary>
    public const int HEX_100 = 0x100;

    /// <summary>
    /// The Hexadecimal Value 0x101
    /// </summary>
    public const int HEX_101 = 0x101;

    /// <summary>
    /// The Hexadecimal Value 0x120
    /// </summary>
    public const int HEX_120 = 0x120;

    /// <summary>
    /// The Hexadecimal Value 0x140
    /// </summary>
    public const int HEX_140 = 0x140;

    /// <summary>
    /// The Hexadecimal Value 0x160
    /// </summary>
    public const int HEX_160 = 0x160;

    /// <summary>
    /// The Hexadecimal Value 0x180
    /// </summary>
    public const int HEX_180 = 0x180;

    /// <summary>
    /// The Hexadecimal Value 0x200
    /// </summary>
    public const int HEX_200 = 0x200;

    /// <summary>
    /// The Hexadecimal Value 0x300
    /// </summary>
    public const int HEX_300 = 0x300;

    /// <summary>
    /// The Hexadecimal Value 0x380
    /// </summary>
    public const int HEX_380 = 0x380;

    /// <summary>
    /// The Hexadecimal Value 0x400
    /// </summary>
    public const int HEX_400 = 0x400;

    /// <summary>
    /// The Hexadecimal Value 0x404
    /// </summary>
    public const int HEX_404 = 0x404;

    /// <summary>
    /// The Hexadecimal Value 0x408
    /// </summary>
    public const int HEX_408 = 0x408;

    /// <summary>
    /// The Hexadecimal Value 0x410
    /// </summary>
    public const int HEX_410 = 0x410;

    /// <summary>
    /// The Hexadecimal Value 0x418
    /// </summary>
    public const int HEX_418 = 0x418;

    /// <summary>
    /// The Hexadecimal Value 0x420
    /// </summary>
    public const int HEX_420 = 0x420;

    /// <summary>
    /// The Hexadecimal Value 0x428
    /// </summary>
    public const int HEX_428 = 0x428;

    /// <summary>
    /// The Hexadecimal Value 0x430
    /// </summary>
    public const int HEX_430 = 0x430;

    /// <summary>
    /// The Hexadecimal Value 0x438
    /// </summary>
    public const int HEX_438 = 0x438;

    /// <summary>
    /// The Hexadecimal Value 0x43C
    /// </summary>
    public const int HEX_43C = 0x43C;

    /// <summary>
    /// The Hexadecimal Value 0x440
    /// </summary>
    public const int HEX_440 = 0x440;

    /// <summary>
    /// The Hexadecimal Value 0x460
    /// </summary>
    public const int HEX_460 = 0x460;

    /// <summary>
    /// The Hexadecimal Value 0x480
    /// </summary>
    public const int HEX_480 = 0x480;

    /// <summary>
    /// The Hexadecimal Value 0x488
    /// </summary>
    public const int HEX_488 = 0x488;

    /// <summary>
    /// The Hexadecimal Value 0x5A0
    /// </summary>
    public const int HEX_5A0 = 0x5A0;

    /// <summary>
    /// The Hexadecimal Value 0x800
    /// </summary>
    public const int HEX_800 = 0x800;

    /// <summary>
    /// The Hexadecimal Value 0xFE0
    /// </summary>
    public const int HEX_FE0 = 0xFE0;

    /// <summary>
    /// The Hexadecimal Value 0x1000
    /// </summary>
    public const int HEX_1000 = 0x1000;

    /// <summary>
    /// The Hexadecimal Value 0x2000
    /// </summary>
    public const int HEX_2000 = 0x2000;

    /// <summary>
    /// The Hexadecimal Value 0x8000
    /// </summary>
    public const int HEX_8000 = 0x8000;

    /// <summary>
    /// The Hexadecimal Value 0xFF00
    /// </summary>
    public const int HEX_FF00 = 0xFF00;

    /// <summary>
    /// The Hexadecimal Value 0x10000
    /// </summary>
    public const int HEX_10000 = 0x10000;

    /// <summary>
    /// The Hexadecimal Value 0x80000
    /// </summary>
    public const int HEX_80000 = 0x80000;

    /// <summary>
    /// The Hexadecimal Value 0x100000
    /// </summary>
    public const int HEX_100000 = 0x100000;

    /// <summary>
    /// The Hexadecimal Value 0x505346
    /// </summary>
    public const int HEX_505346 = 0x505346;

    /// <summary>
    /// The Hexadecimal Value 0xFF0000
    /// </summary>
    public const int HEX_FF0000 = 0xFF0000;

    /// <summary>
    /// The Hexadecimal Value 0x2000000
    /// </summary>
    public const int HEX_2000000 = 0x2000000;

    /// <summary>
    /// The Hexadecimal Value 0x52494600
    /// </summary>
    public const int HEX_52494600 = 0x52494600;

    /// <summary>
    /// The Unsigned Hexadecimal Value 0x40000000
    /// </summary>
    public const uint HEX_40000000 = 0x40000000u;

    /// <summary>
    /// The Unsigned Hexadecimal Value 0x60000000
    /// </summary>
    public const uint HEX_60000000 = 0x60000000u;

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
