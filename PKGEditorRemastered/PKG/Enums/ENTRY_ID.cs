using System.ComponentModel;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Entry ID
/// </summary>
public enum ENTRY_ID : uint
{

    /// <summary>
    /// DIGESTS
    /// </summary>
    [Description(".digests")]
    Digests = 0x00000001,

    /// <summary>
    /// ENTRY KEYS
    /// </summary>
    [Description(".entry_keys")]
    EntryKeys = 0x00000010,

    /// <summary>
    /// IMAGE KEY
    /// </summary>
    [Description(".image_key")]
    ImageKey = 0x00000020,

    // Found in DP PKG

    /// <summary>
    /// UNKNOWN 21
    /// </summary>
    Unknown21 = 0x00000021,

    /// <summary>
    /// GENERAL DIGESTS
    /// </summary>
    [Description(".general_digests")]
    GeneralDigests = 0x00000080,

    // Found in DP PKG

    /// <summary>
    /// UNKNOWN C0
    /// </summary>
    UnknownC0 = 0x000000C0,

    /// <summary>
    /// METAS
    /// </summary>
    [Description(".metas")]
    Metas = 0x00000100,

    /// <summary>
    /// ENTRY NAMES
    /// </summary>
    [Description(".entry_names")]
    EntryNames = 0x00000200,

    /// <summary>
    /// LICENSE DAT
    /// </summary>
    [Description("license.dat")]
    LicenseDAT = 0x00000400,

    /// <summary>
    /// LICENSE INFO
    /// </summary>
    [Description("license.info")]
    LicenseInfo = 0x00000401,

    /// <summary>
    /// NPTITLE DAT
    /// </summary>
    [Description("nptitle.dat")]
    NPTitleDAT = 0x00000402,

    /// <summary>
    /// NPBIND DAT
    /// </summary>
    [Description("npbind.dat")]
    NPBindDAT = 0x00000403,

    /// <summary>
    /// SELFINFO DAT
    /// </summary>
    [Description("selfinfo.dat")]
    SelfInfoDAT = 0x00000404,

    /// <summary>
    /// IMAGEINFO DAT
    /// </summary>
    [Description("imageinfo.dat")]
    ImageInfoDAT = 0x00000406,

    /// <summary>
    /// TARGET DELTAINFO DAT
    /// </summary>
    [Description("target-deltainfo.dat")]
    TargetDeltaInfoDAT = 0x00000407,

    /// <summary>
    /// ORIGIN DELTAINFO DAT
    /// </summary>
    [Description("origin-deltainfo.dat")]
    OriginDeltaInfoDAT = 0x00000408,

    /// <summary>
    /// PSRESERVED DAT
    /// </summary>
    [Description("psreserved.dat")]
    PSReservedDAT = 0x00000409,

    /// <summary>
    /// PARAM SFO
    /// </summary>
    [Description("param.sfo")]
    ParamSFO = 0x00001000,

    /// <summary>
    /// PLAYGO CHUNK DAT
    /// </summary>
    [Description("playgo-chunk.dat")]
    PlayGoChunkDAT = 0x00001001,

    /// <summary>
    /// PLAYGO CHUNK SHA
    /// </summary>
    [Description("playgo-chunk.sha")]
    PlayGoChunkSHA = 0x00001002,

    /// <summary>
    /// PLAYGO MANIFEST XML
    /// </summary>
    [Description("playgo-manifest.xml")]
    PlayGoManifestXML = 0x00001003,

    /// <summary>
    /// PRONUNCIATION XML
    /// </summary>
    [Description("pronunciation.xml")]
    PronunciationXML = 0x00001004,

    /// <summary>
    /// PRONUNCIATION SIG
    /// </summary>
    [Description("pronunciation.sig")]
    PronunciationSignature = 0x00001005,

    /// <summary>
    /// PIC1 PNG
    /// </summary>
    [Description("pic1.png")]
    Pic1PNG = 0x00001006,

    /// <summary>
    /// PUBTOOLINFO DAT
    /// </summary>
    [Description("pubtoolinfo.dat")]
    PubToolInfoDAT = 0x00001007,

    /// <summary>
    /// APP PLAYGO CHUNK DAT
    /// </summary>
    [Description("app/playgo-chunk.dat")]
    AppPlayGoChunkDAT = 0x00001008,

    /// <summary>
    /// APP PLAYGO CHUNK SHA
    /// </summary>
    [Description("app/playgo-chunk.sha")]
    AppPlayGoChunkSHA = 0x00001009,

    /// <summary>
    /// APP PLAYGO MANIFEST XML
    /// </summary>
    [Description("app/playgo-manifest.xml")]
    AppPlayGoManifestXML = 0x0000100A,

    /// <summary>
    /// SHAREPARAM JSON
    /// </summary>
    [Description("shareparam.json")]
    ShareParamJSON = 0x0000100B,

    /// <summary>
    /// SHAREOVERLAYIMAGE PNG
    /// </summary>
    [Description("shareoverlayimage.png")]
    ShareOverlayImagePNG = 0x0000100C,

    /// <summary>
    /// SAVE DATA PNG
    /// </summary>
    [Description("save_data.png")]
    SaveDataPNG = 0x0000100D,

    /// <summary>
    /// SHAREPRIVACYGUARDIMAGE PNG
    /// </summary>
    [Description("shareprivacyguardimage.png")]
    SharePrivacyGuardImagePNG = 0x0000100E,

    /// <summary>
    /// ICON0 PNG
    /// </summary>
    [Description("icon0.png")]
    Icon0PNG = 0x00001200,

    /// <summary>
    /// ICON0 00 PNG
    /// </summary>
    Icon000PNG = 0x00001201,

    /// <summary>
    /// ICON0 01 PNG
    /// </summary>
    Icon001PNG = 0x00001202,

    /// <summary>
    /// ICON0 02 PNG
    /// </summary>
    Icon002PNG = 0x00001203,

    /// <summary>
    /// ICON0 03 PNG
    /// </summary>
    Icon003PNG = 0x00001204,

    /// <summary>
    /// ICON0 04 PNG
    /// </summary>
    Icon004PNG = 0x00001205,

    /// <summary>
    /// ICON0 05 PNG
    /// </summary>
    Icon005PNG = 0x00001206,

    /// <summary>
    /// ICON0 06 PNG
    /// </summary>
    Icon006PNG = 0x00001207,

    /// <summary>
    /// ICON0 07 PNG
    /// </summary>
    Icon007PNG = 0x00001208,

    /// <summary>
    /// ICON0 08 PNG
    /// </summary>
    Icon008PNG = 0x00001209,

    /// <summary>
    /// ICON0 09 PNG
    /// </summary>
    Icon009PNG = 0x0000120A,

    /// <summary>
    /// ICON0 10 PNG
    /// </summary>
    Icon010PNG = 0x0000120B,

    /// <summary>
    /// ICON0 11 PNG
    /// </summary>
    Icon011PNG = 0x0000120C,

    /// <summary>
    /// ICON0 12 PNG
    /// </summary>
    Icon012PNG = 0x0000120D,

    /// <summary>
    /// ICON0 13 PNG
    /// </summary>
    Icon013PNG = 0x0000120E,

    /// <summary>
    /// ICON0 14 PNG
    /// </summary>
    Icon014PNG = 0x0000120F,

    /// <summary>
    /// ICON0 15 PNG
    /// </summary>
    Icon015PNG = 0x00001210,

    /// <summary>
    /// ICON0 16 PNG
    /// </summary>
    Icon016PNG = 0x00001211,

    /// <summary>
    /// ICON0 17 PNG
    /// </summary>
    Icon017PNG = 0x00001212,

    /// <summary>
    /// ICON0 18 PNG
    /// </summary>
    Icon018PNG = 0x00001213,

    /// <summary>
    /// ICON0 19 PNG
    /// </summary>
    Icon019PNG = 0x00001214,

    /// <summary>
    /// ICON0 20 PNG
    /// </summary>
    Icon020PNG = 0x00001215,

    /// <summary>
    /// ICON0 21 PNG
    /// </summary>
    Icon021PNG = 0x00001216,

    /// <summary>
    /// ICON0 22 PNG
    /// </summary>
    Icon022PNG = 0x00001217,

    /// <summary>
    /// ICON0 23 PNG
    /// </summary>
    Icon023PNG = 0x00001218,

    /// <summary>
    /// ICON0 24 PNG
    /// </summary>
    Icon024PNG = 0x00001219,

    /// <summary>
    /// ICON0 25 PNG
    /// </summary>
    Icon025PNG = 0x0000121A,

    /// <summary>
    /// ICON0 26 PNG
    /// </summary>
    Icon026PNG = 0x0000121B,

    /// <summary>
    /// ICON0 27 PNG
    /// </summary>
    Icon027PNG = 0x0000121C,

    /// <summary>
    /// ICON0 28 PNG
    /// </summary>
    Icon028PNG = 0x0000121D,

    /// <summary>
    /// ICON0 29 PNG
    /// </summary>
    Icon029PNG = 0x0000121E,

    /// <summary>
    /// ICON0 30 PNG
    /// </summary>
    Icon030PNG = 0x0000121F,

    /// <summary>
    /// PIC0 PNG
    /// </summary>
    [Description("pic0.png")]
    Pic0PNG = 0x00001220,

    /// <summary>
    /// SND0 AT9
    /// </summary>
    [Description("snd0.at9")]
    Sound0ATRAC9 = 0x00001240,

    /// <summary>
    /// PIC1 00 PNG
    /// </summary>
    Pic100PNG = 0x00001241,

    /// <summary>
    /// PIC1 01 PNG
    /// </summary>
    Pic101PNG = 0x00001242,

    /// <summary>
    /// PIC1 02 PNG
    /// </summary>
    Pic102PNG = 0x00001243,

    /// <summary>
    /// PIC1 03 PNG
    /// </summary>
    Pic103PNG = 0x00001244,

    /// <summary>
    /// PIC1 04 PNG
    /// </summary>
    Pic104PNG = 0x00001245,

    /// <summary>
    /// PIC1 05 PNG
    /// </summary>
    Pic105PNG = 0x00001246,

    /// <summary>
    /// PIC1 06 PNG
    /// </summary>
    Pic106PNG = 0x00001247,

    /// <summary>
    /// PIC1 07 PNG
    /// </summary>
    Pic107PNG = 0x00001248,

    /// <summary>
    /// PIC1 08 PNG
    /// </summary>
    Pic108PNG = 0x00001249,

    /// <summary>
    /// PIC1 09 PNG
    /// </summary>
    Pic109PNG = 0x0000124A,

    /// <summary>
    /// PIC1 10 PNG
    /// </summary>
    Pic110PNG = 0x0000124B,

    /// <summary>
    /// PIC1 11 PNG
    /// </summary>
    Pic111PNG = 0x0000124C,

    /// <summary>
    /// PIC1 12 PNG
    /// </summary>
    Pic112PNG = 0x0000124D,

    /// <summary>
    /// PIC1 13 PNG
    /// </summary>
    Pic113PNG = 0x0000124E,

    /// <summary>
    /// PIC1 14 PNG
    /// </summary>
    Pic114PNG = 0x0000124F,

    /// <summary>
    /// PIC1 15 PNG
    /// </summary>
    Pic115PNG = 0x00001250,

    /// <summary>
    /// PIC1 16 PNG
    /// </summary>
    Pic116PNG = 0x00001251,

    /// <summary>
    /// PIC1 17 PNG
    /// </summary>
    Pic117PNG = 0x00001252,

    /// <summary>
    /// PIC1 18 PNG
    /// </summary>
    Pic118PNG = 0x00001253,

    /// <summary>
    /// PIC1 19 PNG
    /// </summary>
    Pic119PNG = 0x00001254,

    /// <summary>
    /// PIC1 20 PNG
    /// </summary>
    Pic120PNG = 0x00001255,

    /// <summary>
    /// PIC1 21 PNG
    /// </summary>
    Pic121PNG = 0x00001256,

    /// <summary>
    /// PIC1 22 PNG
    /// </summary>
    Pic122PNG = 0x00001257,

    /// <summary>
    /// PIC1 23 PNG
    /// </summary>
    Pic123PNG = 0x00001258,

    /// <summary>
    /// PIC1 24 PNG
    /// </summary>
    Pic124PNG = 0x00001259,

    /// <summary>
    /// PIC1 25 PNG
    /// </summary>
    Pic125PNG = 0x0000125A,

    /// <summary>
    /// PIC1 26 PNG
    /// </summary>
    Pic126PNG = 0x0000125B,

    /// <summary>
    /// PIC1 27 PNG
    /// </summary>
    Pic127PNG = 0x0000125C,

    /// <summary>
    /// PIC1 28 PNG
    /// </summary>
    Pic128PNG = 0x0000125D,

    /// <summary>
    /// PIC1 29 PNG
    /// </summary>
    Pic129PNG = 0x0000125E,

    /// <summary>
    /// PIC1 30 PNG
    /// </summary>
    Pic130PNG = 0x0000125F,

    /// <summary>
    /// CHANGEINFO CHANGEINFO XML
    /// </summary>
    [Description("changeinfo/changeinfo.xml")]
    ChangeInfoChangeInfoXML = 0x00001260,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 00 XML
    /// </summary>
    ChangeinfoChangeinfo00XML = 0x00001261,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 01 XML
    /// </summary>
    ChangeinfoChangeinfo01XML = 0x00001262,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 02 XML
    /// </summary>
    ChangeinfoChangeinfo02XML = 0x00001263,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 03 XML
    /// </summary>
    ChangeinfoChangeinfo03XML = 0x00001264,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 04 XML
    /// </summary>
    ChangeinfoChangeinfo04XML = 0x00001265,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 05 XML
    /// </summary>
    ChangeinfoChangeinfo05XML = 0x00001266,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 06 XML
    /// </summary>
    ChangeinfoChangeinfo06XML = 0x00001267,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 07 XML
    /// </summary>
    ChangeinfoChangeinfo07XML = 0x00001268,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 08 XML
    /// </summary>
    ChangeinfoChangeinfo08XML = 0x00001269,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 09 XML
    /// </summary>
    ChangeinfoChangeinfo09XML = 0x0000126A,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 10 XML
    /// </summary>
    ChangeinfoChangeinfo10XML = 0x0000126B,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 11 XML
    /// </summary>
    ChangeinfoChangeinfo11XML = 0x0000126C,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 12 XML
    /// </summary>
    ChangeinfoChangeinfo12XML = 0x0000126D,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 13 XML
    /// </summary>
    ChangeinfoChangeinfo13XML = 0x0000126E,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 14 XML
    /// </summary>
    ChangeinfoChangeinfo14XML = 0x0000126F,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 15 XML
    /// </summary>
    ChangeinfoChangeinfo15XML = 0x00001270,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 16 XML
    /// </summary>
    ChangeinfoChangeinfo16XML = 0x00001271,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 17 XML
    /// </summary>
    ChangeinfoChangeinfo17XML = 0x00001272,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 18 XML
    /// </summary>
    ChangeinfoChangeinfo18XML = 0x00001273,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 19 XML
    /// </summary>
    ChangeinfoChangeinfo19XML = 0x00001274,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 20 XML
    /// </summary>
    ChangeinfoChangeinfo20XML = 0x00001275,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 21 XML
    /// </summary>
    ChangeinfoChangeinfo21XML = 0x00001276,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 22 XML
    /// </summary>
    ChangeinfoChangeinfo22XML = 0x00001277,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 23 XML
    /// </summary>
    ChangeinfoChangeinfo23XML = 0x00001278,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 24 XML
    /// </summary>
    ChangeinfoChangeinfo24XML = 0x00001279,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 25 XML
    /// </summary>
    ChangeinfoChangeinfo25XML = 0x0000127A,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 26 XML
    /// </summary>
    ChangeinfoChangeinfo26XML = 0x0000127B,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 27 XML
    /// </summary>
    ChangeinfoChangeinfo27XML = 0x0000127C,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 28 XML
    /// </summary>
    ChangeinfoChangeinfo28XML = 0x0000127D,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 29 XML
    /// </summary>
    ChangeinfoChangeinfo29XML = 0x0000127E,

    /// <summary>
    /// CHANGEINFO CHANGEINFO 30 XML
    /// </summary>
    ChangeinfoChangeinfo30XML = 0x0000127F,

    /// <summary>
    /// ICON0 DDS
    /// </summary>
    [Description("icon0.dds")]
    Icon0DDS = 0x00001280,

    /// <summary>
    /// ICON0 00 DDS
    /// </summary>
    Icon000DDS = 0x00001281,

    /// <summary>
    /// ICON0 01 DDS
    /// </summary>
    Icon001DDS = 0x00001282,

    /// <summary>
    /// ICON0 02 DDS
    /// </summary>
    Icon002DDS = 0x00001283,

    /// <summary>
    /// ICON0 03 DDS
    /// </summary>
    Icon003DDS = 0x00001284,

    /// <summary>
    /// ICON0 04 DDS
    /// </summary>
    Icon004DDS = 0x00001285,

    /// <summary>
    /// ICON0 05 DDS
    /// </summary>
    Icon005DDS = 0x00001286,

    /// <summary>
    /// ICON0 06 DDS
    /// </summary>
    Icon006DDS = 0x00001287,

    /// <summary>
    /// ICON0 07 DDS
    /// </summary>
    Icon007DDS = 0x00001288,

    /// <summary>
    /// ICON0 08 DDS
    /// </summary>
    Icon008DDS = 0x00001289,

    /// <summary>
    /// ICON0 09 DDS
    /// </summary>
    Icon009DDS = 0x0000128A,

    /// <summary>
    /// ICON0 10 DDS
    /// </summary>
    Icon010DDS = 0x0000128B,

    /// <summary>
    /// ICON0 11 DDS
    /// </summary>
    Icon011DDS = 0x0000128C,

    /// <summary>
    /// ICON0 12 DDS
    /// </summary>
    Icon012DDS = 0x0000128D,

    /// <summary>
    /// ICON0 13 DDS
    /// </summary>
    Icon013DDS = 0x0000128E,

    /// <summary>
    /// ICON0 14 DDS
    /// </summary>
    Icon014DDS = 0x0000128F,

    /// <summary>
    /// ICON0 15 DDS
    /// </summary>
    Icon015DDS = 0x00001290,

    /// <summary>
    /// ICON0 16 DDS
    /// </summary>
    Icon016DDS = 0x00001291,

    /// <summary>
    /// ICON0 17 DDS
    /// </summary>
    Icon017DDS = 0x00001292,

    /// <summary>
    /// ICON0 18 DDS
    /// </summary>
    Icon018DDS = 0x00001293,

    /// <summary>
    /// ICON0 19 DDS
    /// </summary>
    Icon019DDS = 0x00001294,

    /// <summary>
    /// ICON0 20 DDS
    /// </summary>
    Icon020DDS = 0x00001295,

    /// <summary>
    /// ICON0 21 DDS
    /// </summary>
    Icon021DDS = 0x00001296,

    /// <summary>
    /// ICON0 22 DDS
    /// </summary>
    Icon022DDS = 0x00001297,

    /// <summary>
    /// ICON0 23 DDS
    /// </summary>
    Icon023DDS = 0x00001298,

    /// <summary>
    /// ICON0 24 DDS
    /// </summary>
    Icon024DDS = 0x00001299,

    /// <summary>
    /// ICON0 25 DDS
    /// </summary>
    Icon025DDS = 0x0000129A,

    /// <summary>
    /// ICON0 26 DDS
    /// </summary>
    Icon026DDS = 0x0000129B,

    /// <summary>
    /// ICON0 27 DDS
    /// </summary>
    Icon027DDS = 0x0000129C,

    /// <summary>
    /// ICON0 28 DDS
    /// </summary>
    Icon028DDS = 0x0000129D,

    /// <summary>
    /// ICON0 29 DDS
    /// </summary>
    Icon029DDS = 0x0000129E,

    /// <summary>
    /// ICON0 30 DDS
    /// </summary>
    Icon030DDS = 0x0000129F,

    /// <summary>
    /// PIC0 DDS
    /// </summary>
    [Description("pic0.dds")]
    Pic0DDS = 0x000012A0,

    /// <summary>
    /// PIC1 DDS
    /// </summary>
    [Description("pic1.dds")]
    Pic1DDS = 0x000012C0,

    /// <summary>
    /// PIC1 00 DDS
    /// </summary>
    Pic100DDS = 0x000012C1,

    /// <summary>
    /// PIC1 01 DDS
    /// </summary>
    Pic101DDS = 0x000012C2,

    /// <summary>
    /// PIC1 02 DDS
    /// </summary>
    Pic102DDS = 0x000012C3,

    /// <summary>
    /// PIC1 03 DDS
    /// </summary>
    Pic103DDS = 0x000012C4,

    /// <summary>
    /// PIC1 04 DDS
    /// </summary>
    Pic104DDS = 0x000012C5,

    /// <summary>
    /// PIC1 05 DDS
    /// </summary>
    Pic105DDS = 0x000012C6,

    /// <summary>
    /// PIC1 06 DDS
    /// </summary>
    Pic106DDS = 0x000012C7,

    /// <summary>
    /// PIC1 07 DDS
    /// </summary>
    Pic107DDS = 0x000012C8,

    /// <summary>
    /// PIC1 08 DDS
    /// </summary>
    Pic108DDS = 0x000012C9,

    /// <summary>
    /// PIC1 09 DDS
    /// </summary>
    Pic109DDS = 0x000012CA,

    /// <summary>
    /// PIC1 10 DDS
    /// </summary>
    Pic110DDS = 0x000012CB,

    /// <summary>
    /// PIC1 11 DDS
    /// </summary>
    Pic111DDS = 0x000012CC,

    /// <summary>
    /// PIC1 12 DDS
    /// </summary>
    Pic112DDS = 0x000012CD,

    /// <summary>
    /// PIC1 13 DDS
    /// </summary>
    Pic113DDS = 0x000012CE,

    /// <summary>
    /// PIC1 14 DDS
    /// </summary>
    Pic114DDS = 0x000012CF,

    /// <summary>
    /// PIC1 15 DDS
    /// </summary>
    Pic115DDS = 0x000012D0,

    /// <summary>
    /// PIC1 16 DDS
    /// </summary>
    Pic116DDS = 0x000012D1,

    /// <summary>
    /// PIC1 17 DDS
    /// </summary>
    Pic117DDS = 0x000012D2,

    /// <summary>
    /// PIC1 18 DDS
    /// </summary>
    Pic118DDS = 0x000012D3,

    /// <summary>
    /// PIC1 19 DDS
    /// </summary>
    Pic119DDS = 0x000012D4,

    /// <summary>
    /// PIC1 20 DDS
    /// </summary>
    Pic120DDS = 0x000012D5,

    /// <summary>
    /// PIC1 21 DDS
    /// </summary>
    Pic121DDS = 0x000012D6,

    /// <summary>
    /// PIC1 22 DDS
    /// </summary>
    Pic122DDS = 0x000012D7,

    /// <summary>
    /// PIC1 23 DDS
    /// </summary>
    Pic123DDS = 0x000012D8,

    /// <summary>
    /// PIC1 24 DDS
    /// </summary>
    Pic124DDS = 0x000012D9,

    /// <summary>
    /// PIC1 25 DDS
    /// </summary>
    Pic125DDS = 0x000012DA,

    /// <summary>
    /// PIC1 26 DDS
    /// </summary>
    Pic126DDS = 0x000012DB,

    /// <summary>
    /// PIC1 27 DDS
    /// </summary>
    Pic127DDS = 0x000012DC,

    /// <summary>
    /// PIC1 28 DDS
    /// </summary>
    Pic128DDS = 0x000012DD,

    /// <summary>
    /// PIC1 29 DDS
    /// </summary>
    Pic129DDS = 0x000012DE,

    /// <summary>
    /// PIC1 30 DDS
    /// </summary>
    Pic130DDS = 0x000012DF,

    /// <summary>
    /// TROPHY TROPHY00 TRP
    /// </summary>
    TrophyTrophy00TRP = 0x00001400,

    /// <summary>
    /// TROPHY TROPHY01 TRP
    /// </summary>
    TrophyTrophy01TRP = 0x00001401,

    /// <summary>
    /// TROPHY TROPHY02 TRP
    /// </summary>
    TrophyTrophy02TRP = 0x00001402,

    /// <summary>
    /// TROPHY TROPHY03 TRP
    /// </summary>
    TrophyTrophy03TRP = 0x00001403,

    /// <summary>
    /// TROPHY TROPHY04 TRP
    /// </summary>
    TrophyTrophy04TRP = 0x00001404,

    /// <summary>
    /// TROPHY TROPHY05 TRP
    /// </summary>
    TrophyTrophy05TRP = 0x00001405,

    /// <summary>
    /// TROPHY TROPHY06 TRP
    /// </summary>
    TrophyTrophy06TRP = 0x00001406,

    /// <summary>
    /// TROPHY TROPHY07 TRP
    /// </summary>
    TrophyTrophy07TRP = 0x00001407,

    /// <summary>
    /// TROPHY TROPHY08 TRP
    /// </summary>
    TrophyTrophy08TRP = 0x00001408,

    /// <summary>
    /// TROPHY TROPHY09 TRP
    /// </summary>
    TrophyTrophy09TRP = 0x00001409,

    /// <summary>
    /// TROPHY TROPHY10 TRP
    /// </summary>
    TrophyTrophy10TRP = 0x0000140A,

    /// <summary>
    /// TROPHY TROPHY11 TRP
    /// </summary>
    TrophyTrophy11TRP = 0x0000140B,

    /// <summary>
    /// TROPHY TROPHY12 TRP
    /// </summary>
    TrophyTrophy12TRP = 0x0000140C,

    /// <summary>
    /// TROPHY TROPHY13 TRP
    /// </summary>
    TrophyTrophy13TRP = 0x0000140D,

    /// <summary>
    /// TROPHY TROPHY14 TRP
    /// </summary>
    TrophyTrophy14TRP = 0x0000140E,

    /// <summary>
    /// TROPHY TROPHY15 TRP
    /// </summary>
    TrophyTrophy15TRP = 0x0000140F,

    /// <summary>
    /// TROPHY TROPHY16 TRP
    /// </summary>
    TrophyTrophy16TRP = 0x00001410,

    /// <summary>
    /// TROPHY TROPHY17 TRP
    /// </summary>
    TrophyTrophy17TRP = 0x00001411,

    /// <summary>
    /// TROPHY TROPHY18 TRP
    /// </summary>
    TrophyTrophy18TRP = 0x00001412,

    /// <summary>
    /// TROPHY TROPHY19 TRP
    /// </summary>
    TrophyTrophy19TRP = 0x00001413,

    /// <summary>
    /// TROPHY TROPHY20 TRP
    /// </summary>
    TrophyTrophy20TRP = 0x00001414,

    /// <summary>
    /// TROPHY TROPHY21 TRP
    /// </summary>
    TrophyTrophy21TRP = 0x00001415,

    /// <summary>
    /// TROPHY TROPHY22 TRP
    /// </summary>
    TrophyTrophy22TRP = 0x00001416,

    /// <summary>
    /// TROPHY TROPHY23 TRP
    /// </summary>
    TrophyTrophy23TRP = 0x00001417,

    /// <summary>
    /// TROPHY TROPHY24 TRP
    /// </summary>
    TrophyTrophy24TRP = 0x00001418,

    /// <summary>
    /// TROPHY TROPHY25 TRP
    /// </summary>
    TrophyTrophy25TRP = 0x00001419,

    /// <summary>
    /// TROPHY TROPHY26 TRP
    /// </summary>
    TrophyTrophy26TRP = 0x0000141A,

    /// <summary>
    /// TROPHY TROPHY27 TRP
    /// </summary>
    TrophyTrophy27TRP = 0x0000141B,

    /// <summary>
    /// TROPHY TROPHY28 TRP
    /// </summary>
    TrophyTrophy28TRP = 0x0000141C,

    /// <summary>
    /// TROPHY TROPHY29 TRP
    /// </summary>
    TrophyTrophy29TRP = 0x0000141D,

    /// <summary>
    /// TROPHY TROPHY30 TRP
    /// </summary>
    TrophyTrophy30TRP = 0x0000141E,

    /// <summary>
    /// TROPHY TROPHY31 TRP
    /// </summary>
    TrophyTrophy31TRP = 0x0000141F,

    /// <summary>
    /// TROPHY TROPHY32 TRP
    /// </summary>
    TrophyTrophy32TRP = 0x00001420,

    /// <summary>
    /// TROPHY TROPHY33 TRP
    /// </summary>
    TrophyTrophy33TRP = 0x00001421,

    /// <summary>
    /// TROPHY TROPHY34 TRP
    /// </summary>
    TrophyTrophy34TRP = 0x00001422,

    /// <summary>
    /// TROPHY TROPHY35 TRP
    /// </summary>
    TrophyTrophy35TRP = 0x00001423,

    /// <summary>
    /// TROPHY TROPHY36 TRP
    /// </summary>
    TrophyTrophy36TRP = 0x00001424,

    /// <summary>
    /// TROPHY TROPHY37 TRP
    /// </summary>
    TrophyTrophy37TRP = 0x00001425,

    /// <summary>
    /// TROPHY TROPHY38 TRP
    /// </summary>
    TrophyTrophy38TRP = 0x00001426,

    /// <summary>
    /// TROPHY TROPHY39 TRP
    /// </summary>
    TrophyTrophy39TRP = 0x00001427,

    /// <summary>
    /// TROPHY TROPHY40 TRP
    /// </summary>
    TrophyTrophy40TRP = 0x00001428,

    /// <summary>
    /// TROPHY TROPHY41 TRP
    /// </summary>
    TrophyTrophy41TRP = 0x00001429,

    /// <summary>
    /// TROPHY TROPHY42 TRP
    /// </summary>
    TrophyTrophy42TRP = 0x0000142A,

    /// <summary>
    /// TROPHY TROPHY43 TRP
    /// </summary>
    TrophyTrophy43TRP = 0x0000142B,

    /// <summary>
    /// TROPHY TROPHY44 TRP
    /// </summary>
    TrophyTrophy44TRP = 0x0000142C,

    /// <summary>
    /// TROPHY TROPHY45 TRP
    /// </summary>
    TrophyTrophy45TRP = 0x0000142D,

    /// <summary>
    /// TROPHY TROPHY46 TRP
    /// </summary>
    TrophyTrophy46TRP = 0x0000142E,

    /// <summary>
    /// TROPHY TROPHY47 TRP
    /// </summary>
    TrophyTrophy47TRP = 0x0000142F,

    /// <summary>
    /// TROPHY TROPHY48 TRP
    /// </summary>
    TrophyTrophy48TRP = 0x00001430,

    /// <summary>
    /// TROPHY TROPHY49 TRP
    /// </summary>
    TrophyTrophy49TRP = 0x00001431,

    /// <summary>
    /// TROPHY TROPHY50 TRP
    /// </summary>
    TrophyTrophy50TRP = 0x00001432,

    /// <summary>
    /// TROPHY TROPHY51 TRP
    /// </summary>
    TrophyTrophy51TRP = 0x00001433,

    /// <summary>
    /// TROPHY TROPHY52 TRP
    /// </summary>
    TrophyTrophy52TRP = 0x00001434,

    /// <summary>
    /// TROPHY TROPHY53 TRP
    /// </summary>
    TrophyTrophy53TRP = 0x00001435,

    /// <summary>
    /// TROPHY TROPHY54 TRP
    /// </summary>
    TrophyTrophy54TRP = 0x00001436,

    /// <summary>
    /// TROPHY TROPHY55 TRP
    /// </summary>
    TrophyTrophy55TRP = 0x00001437,

    /// <summary>
    /// TROPHY TROPHY56 TRP
    /// </summary>
    TrophyTrophy56TRP = 0x00001438,

    /// <summary>
    /// TROPHY TROPHY57 TRP
    /// </summary>
    TrophyTrophy57TRP = 0x00001439,

    /// <summary>
    /// TROPHY TROPHY58 TRP
    /// </summary>
    TrophyTrophy58TRP = 0x0000143A,

    /// <summary>
    /// TROPHY TROPHY59 TRP
    /// </summary>
    TrophyTrophy59TRP = 0x0000143B,

    /// <summary>
    /// TROPHY TROPHY60 TRP
    /// </summary>
    TrophyTrophy60TRP = 0x0000143C,

    /// <summary>
    /// TROPHY TROPHY61 TRP
    /// </summary>
    TrophyTrophy61TRP = 0x0000143D,

    /// <summary>
    /// TROPHY TROPHY62 TRP
    /// </summary>
    TrophyTrophy62TRP = 0x0000143E,

    /// <summary>
    /// TROPHY TROPHY63 TRP
    /// </summary>
    TrophyTrophy63TRP = 0x0000143F,

    /// <summary>
    /// TROPHY TROPHY64 TRP
    /// </summary>
    TrophyTrophy64TRP = 0x00001440,

    /// <summary>
    /// TROPHY TROPHY65 TRP
    /// </summary>
    TrophyTrophy65TRP = 0x00001441,

    /// <summary>
    /// TROPHY TROPHY66 TRP
    /// </summary>
    TrophyTrophy66TRP = 0x00001442,

    /// <summary>
    /// TROPHY TROPHY67 TRP
    /// </summary>
    TrophyTrophy67TRP = 0x00001443,

    /// <summary>
    /// TROPHY TROPHY68 TRP
    /// </summary>
    TrophyTrophy68TRP = 0x00001444,

    /// <summary>
    /// TROPHY TROPHY69 TRP
    /// </summary>
    TrophyTrophy69TRP = 0x00001445,

    /// <summary>
    /// TROPHY TROPHY70 TRP
    /// </summary>
    TrophyTrophy70TRP = 0x00001446,

    /// <summary>
    /// TROPHY TROPHY71 TRP
    /// </summary>
    TrophyTrophy71TRP = 0x00001447,

    /// <summary>
    /// TROPHY TROPHY72 TRP
    /// </summary>
    TrophyTrophy72TRP = 0x00001448,

    /// <summary>
    /// TROPHY TROPHY73 TRP
    /// </summary>
    TrophyTrophy73TRP = 0x00001449,

    /// <summary>
    /// TROPHY TROPHY74 TRP
    /// </summary>
    TrophyTrophy74TRP = 0x0000144A,

    /// <summary>
    /// TROPHY TROPHY75 TRP
    /// </summary>
    TrophyTrophy75TRP = 0x0000144B,

    /// <summary>
    /// TROPHY TROPHY76 TRP
    /// </summary>
    TrophyTrophy76TRP = 0x0000144C,

    /// <summary>
    /// TROPHY TROPHY77 TRP
    /// </summary>
    TrophyTrophy77TRP = 0x0000144D,

    /// <summary>
    /// TROPHY TROPHY78 TRP
    /// </summary>
    TrophyTrophy78TRP = 0x0000144E,

    /// <summary>
    /// TROPHY TROPHY79 TRP
    /// </summary>
    TrophyTrophy79TRP = 0x0000144F,

    /// <summary>
    /// TROPHY TROPHY80 TRP
    /// </summary>
    TrophyTrophy80TRP = 0x00001450,

    /// <summary>
    /// TROPHY TROPHY81 TRP
    /// </summary>
    TrophyTrophy81TRP = 0x00001451,

    /// <summary>
    /// TROPHY TROPHY82 TRP
    /// </summary>
    TrophyTrophy82TRP = 0x00001452,

    /// <summary>
    /// TROPHY TROPHY83 TRP
    /// </summary>
    TrophyTrophy83TRP = 0x00001453,

    /// <summary>
    /// TROPHY TROPHY84 TRP
    /// </summary>
    TrophyTrophy84TRP = 0x00001454,

    /// <summary>
    /// TROPHY TROPHY85 TRP
    /// </summary>
    TrophyTrophy85TRP = 0x00001455,

    /// <summary>
    /// TROPHY TROPHY86 TRP
    /// </summary>
    TrophyTrophy86TRP = 0x00001456,

    /// <summary>
    /// TROPHY TROPHY87 TRP
    /// </summary>
    TrophyTrophy87TRP = 0x00001457,

    /// <summary>
    /// TROPHY TROPHY88 TRP
    /// </summary>
    TrophyTrophy88TRP = 0x00001458,

    /// <summary>
    /// TROPHY TROPHY89 TRP
    /// </summary>
    TrophyTrophy89TRP = 0x00001459,

    /// <summary>
    /// TROPHY TROPHY90 TRP
    /// </summary>
    TrophyTrophy90TRP = 0x0000145A,

    /// <summary>
    /// TROPHY TROPHY91 TRP
    /// </summary>
    TrophyTrophy91TRP = 0x0000145B,

    /// <summary>
    /// TROPHY TROPHY92 TRP
    /// </summary>
    TrophyTrophy92TRP = 0x0000145C,

    /// <summary>
    /// TROPHY TROPHY93 TRP
    /// </summary>
    TrophyTrophy93TRP = 0x0000145D,

    /// <summary>
    /// TROPHY TROPHY94 TRP
    /// </summary>
    TrophyTrophy94TRP = 0x0000145E,

    /// <summary>
    /// TROPHY TROPHY95 TRP
    /// </summary>
    TrophyTrophy95TRP = 0x0000145F,

    /// <summary>
    /// TROPHY TROPHY96 TRP
    /// </summary>
    TrophyTrophy96TRP = 0x00001460,

    /// <summary>
    /// TROPHY TROPHY97 TRP
    /// </summary>
    TrophyTrophy97TRP = 0x00001461,

    /// <summary>
    /// TROPHY TROPHY98 TRP
    /// </summary>
    TrophyTrophy98TRP = 0x00001462,

    /// <summary>
    /// TROPHY TROPHY99 TRP
    /// </summary>
    TrophyTrophy99TRP = 0x00001463,

    /// <summary>
    /// KEYMAP RP 001 PNG
    /// </summary>
    KeymapRp001PNG = 0x00001600,

    /// <summary>
    /// KEYMAP RP 002 PNG
    /// </summary>
    KeymapRp002PNG = 0x00001601,

    /// <summary>
    /// KEYMAP RP 003 PNG
    /// </summary>
    KeymapRp003PNG = 0x00001602,

    /// <summary>
    /// KEYMAP RP 004 PNG
    /// </summary>
    KeymapRp004PNG = 0x00001603,

    /// <summary>
    /// KEYMAP RP 005 PNG
    /// </summary>
    KeymapRp005PNG = 0x00001604,

    /// <summary>
    /// KEYMAP RP 006 PNG
    /// </summary>
    KeymapRp006PNG = 0x00001605,

    /// <summary>
    /// KEYMAP RP 007 PNG
    /// </summary>
    KeymapRp007PNG = 0x00001606,

    /// <summary>
    /// KEYMAP RP 008 PNG
    /// </summary>
    KeymapRp008PNG = 0x00001607,

    /// <summary>
    /// KEYMAP RP 009 PNG
    /// </summary>
    KeymapRp009PNG = 0x00001608,

    /// <summary>
    /// KEYMAP RP 010 PNG
    /// </summary>
    KeymapRp010PNG = 0x00001609,

    /// <summary>
    /// KEYMAP RP 00 001 PNG
    /// </summary>
    KeymapRp00001PNG = 0x00001610,

    /// <summary>
    /// KEYMAP RP 00 002 PNG
    /// </summary>
    KeymapRp00002PNG = 0x00001611,

    /// <summary>
    /// KEYMAP RP 00 003 PNG
    /// </summary>
    KeymapRp00003PNG = 0x00001612,

    /// <summary>
    /// KEYMAP RP 00 004 PNG
    /// </summary>
    KeymapRp00004PNG = 0x00001613,

    /// <summary>
    /// KEYMAP RP 00 005 PNG
    /// </summary>
    KeymapRp00005PNG = 0x00001614,

    /// <summary>
    /// KEYMAP RP 00 006 PNG
    /// </summary>
    KeymapRp00006PNG = 0x00001615,

    /// <summary>
    /// KEYMAP RP 00 007 PNG
    /// </summary>
    KeymapRp00007PNG = 0x00001616,

    /// <summary>
    /// KEYMAP RP 00 008 PNG
    /// </summary>
    KeymapRp00008PNG = 0x00001617,

    /// <summary>
    /// KEYMAP RP 00 009 PNG
    /// </summary>
    KeymapRp00009PNG = 0x00001618,

    /// <summary>
    /// KEYMAP RP 00 010 PNG
    /// </summary>
    KeymapRp00010PNG = 0x00001619,

    /// <summary>
    /// KEYMAP RP 01 001 PNG
    /// </summary>
    KeymapRp01001PNG = 0x00001620,

    /// <summary>
    /// KEYMAP RP 01 002 PNG
    /// </summary>
    KeymapRp01002PNG = 0x00001621,

    /// <summary>
    /// KEYMAP RP 01 003 PNG
    /// </summary>
    KeymapRp01003PNG = 0x00001622,

    /// <summary>
    /// KEYMAP RP 01 004 PNG
    /// </summary>
    KeymapRp01004PNG = 0x00001623,

    /// <summary>
    /// KEYMAP RP 01 005 PNG
    /// </summary>
    KeymapRp01005PNG = 0x00001624,

    /// <summary>
    /// KEYMAP RP 01 006 PNG
    /// </summary>
    KeymapRp01006PNG = 0x00001625,

    /// <summary>
    /// KEYMAP RP 01 007 PNG
    /// </summary>
    KeymapRp01007PNG = 0x00001626,

    /// <summary>
    /// KEYMAP RP 01 008 PNG
    /// </summary>
    KeymapRp01008PNG = 0x00001627,

    /// <summary>
    /// KEYMAP RP 01 009 PNG
    /// </summary>
    KeymapRp01009PNG = 0x00001628,

    /// <summary>
    /// KEYMAP RP 01 010 PNG
    /// </summary>
    KeymapRp01010PNG = 0x00001629,

    /// <summary>
    /// KEYMAP RP 02 001 PNG
    /// </summary>
    KeymapRp02001PNG = 0x00001630,

    /// <summary>
    /// KEYMAP RP 02 002 PNG
    /// </summary>
    KeymapRp02002PNG = 0x00001631,

    /// <summary>
    /// KEYMAP RP 02 003 PNG
    /// </summary>
    KeymapRp02003PNG = 0x00001632,

    /// <summary>
    /// KEYMAP RP 02 004 PNG
    /// </summary>
    KeymapRp02004PNG = 0x00001633,

    /// <summary>
    /// KEYMAP RP 02 005 PNG
    /// </summary>
    KeymapRp02005PNG = 0x00001634,

    /// <summary>
    /// KEYMAP RP 02 006 PNG
    /// </summary>
    KeymapRp02006PNG = 0x00001635,

    /// <summary>
    /// KEYMAP RP 02 007 PNG
    /// </summary>
    KeymapRp02007PNG = 0x00001636,

    /// <summary>
    /// KEYMAP RP 02 008 PNG
    /// </summary>
    KeymapRp02008PNG = 0x00001637,

    /// <summary>
    /// KEYMAP RP 02 009 PNG
    /// </summary>
    KeymapRp02009PNG = 0x00001638,

    /// <summary>
    /// KEYMAP RP 02 010 PNG
    /// </summary>
    KeymapRp02010PNG = 0x00001639,

    /// <summary>
    /// KEYMAP RP 03 001 PNG
    /// </summary>
    KeymapRp03001PNG = 0x00001640,

    /// <summary>
    /// KEYMAP RP 03 002 PNG
    /// </summary>
    KeymapRp03002PNG = 0x00001641,

    /// <summary>
    /// KEYMAP RP 03 003 PNG
    /// </summary>
    KeymapRp03003PNG = 0x00001642,

    /// <summary>
    /// KEYMAP RP 03 004 PNG
    /// </summary>
    KeymapRp03004PNG = 0x00001643,

    /// <summary>
    /// KEYMAP RP 03 005 PNG
    /// </summary>
    KeymapRp03005PNG = 0x00001644,

    /// <summary>
    /// KEYMAP RP 03 006 PNG
    /// </summary>
    KeymapRp03006PNG = 0x00001645,

    /// <summary>
    /// KEYMAP RP 03 007 PNG
    /// </summary>
    KeymapRp03007PNG = 0x00001646,

    /// <summary>
    /// KEYMAP RP 03 008 PNG
    /// </summary>
    KeymapRp03008PNG = 0x00001647,

    /// <summary>
    /// KEYMAP RP 03 009 PNG
    /// </summary>
    KeymapRp03009PNG = 0x00001648,

    /// <summary>
    /// KEYMAP RP 03 010 PNG
    /// </summary>
    KeymapRp03010PNG = 0x00001649,

    /// <summary>
    /// KEYMAP RP 04 001 PNG
    /// </summary>
    KeymapRp04001PNG = 0x00001650,

    /// <summary>
    /// KEYMAP RP 04 002 PNG
    /// </summary>
    KeymapRp04002PNG = 0x00001651,

    /// <summary>
    /// KEYMAP RP 04 003 PNG
    /// </summary>
    KeymapRp04003PNG = 0x00001652,

    /// <summary>
    /// KEYMAP RP 04 004 PNG
    /// </summary>
    KeymapRp04004PNG = 0x00001653,

    /// <summary>
    /// KEYMAP RP 04 005 PNG
    /// </summary>
    KeymapRp04005PNG = 0x00001654,

    /// <summary>
    /// KEYMAP RP 04 006 PNG
    /// </summary>
    KeymapRp04006PNG = 0x00001655,

    /// <summary>
    /// KEYMAP RP 04 007 PNG
    /// </summary>
    KeymapRp04007PNG = 0x00001656,

    /// <summary>
    /// KEYMAP RP 04 008 PNG
    /// </summary>
    KeymapRp04008PNG = 0x00001657,

    /// <summary>
    /// KEYMAP RP 04 009 PNG
    /// </summary>
    KeymapRp04009PNG = 0x00001658,

    /// <summary>
    /// KEYMAP RP 04 010 PNG
    /// </summary>
    KeymapRp04010PNG = 0x00001659,

    /// <summary>
    /// KEYMAP RP 05 001 PNG
    /// </summary>
    KeymapRp05001PNG = 0x00001660,

    /// <summary>
    /// KEYMAP RP 05 002 PNG
    /// </summary>
    KeymapRp05002PNG = 0x00001661,

    /// <summary>
    /// KEYMAP RP 05 003 PNG
    /// </summary>
    KeymapRp05003PNG = 0x00001662,

    /// <summary>
    /// KEYMAP RP 05 004 PNG
    /// </summary>
    KeymapRp05004PNG = 0x00001663,

    /// <summary>
    /// KEYMAP RP 05 005 PNG
    /// </summary>
    KeymapRp05005PNG = 0x00001664,

    /// <summary>
    /// KEYMAP RP 05 006 PNG
    /// </summary>
    KeymapRp05006PNG = 0x00001665,

    /// <summary>
    /// KEYMAP RP 05 007 PNG
    /// </summary>
    KeymapRp05007PNG = 0x00001666,

    /// <summary>
    /// KEYMAP RP 05 008 PNG
    /// </summary>
    KeymapRp05008PNG = 0x00001667,

    /// <summary>
    /// KEYMAP RP 05 009 PNG
    /// </summary>
    KeymapRp05009PNG = 0x00001668,

    /// <summary>
    /// KEYMAP RP 05 010 PNG
    /// </summary>
    KeymapRp05010PNG = 0x00001669,

    /// <summary>
    /// KEYMAP RP 06 001 PNG
    /// </summary>
    KeymapRp06001PNG = 0x00001670,

    /// <summary>
    /// KEYMAP RP 06 002 PNG
    /// </summary>
    KeymapRp06002PNG = 0x00001671,

    /// <summary>
    /// KEYMAP RP 06 003 PNG
    /// </summary>
    KeymapRp06003PNG = 0x00001672,

    /// <summary>
    /// KEYMAP RP 06 004 PNG
    /// </summary>
    KeymapRp06004PNG = 0x00001673,

    /// <summary>
    /// KEYMAP RP 06 005 PNG
    /// </summary>
    KeymapRp06005PNG = 0x00001674,

    /// <summary>
    /// KEYMAP RP 06 006 PNG
    /// </summary>
    KeymapRp06006PNG = 0x00001675,

    /// <summary>
    /// KEYMAP RP 06 007 PNG
    /// </summary>
    KeymapRp06007PNG = 0x00001676,

    /// <summary>
    /// KEYMAP RP 06 008 PNG
    /// </summary>
    KeymapRp06008PNG = 0x00001677,

    /// <summary>
    /// KEYMAP RP 06 009 PNG
    /// </summary>
    KeymapRp06009PNG = 0x00001678,

    /// <summary>
    /// KEYMAP RP 06 010 PNG
    /// </summary>
    KeymapRp06010PNG = 0x00001679,

    /// <summary>
    /// KEYMAP RP 07 001 PNG
    /// </summary>
    KeymapRp07001PNG = 0x00001680,

    /// <summary>
    /// KEYMAP RP 07 002 PNG
    /// </summary>
    KeymapRp07002PNG = 0x00001681,

    /// <summary>
    /// KEYMAP RP 07 003 PNG
    /// </summary>
    KeymapRp07003PNG = 0x00001682,

    /// <summary>
    /// KEYMAP RP 07 004 PNG
    /// </summary>
    KeymapRp07004PNG = 0x00001683,

    /// <summary>
    /// KEYMAP RP 07 005 PNG
    /// </summary>
    KeymapRp07005PNG = 0x00001684,

    /// <summary>
    /// KEYMAP RP 07 006 PNG
    /// </summary>
    KeymapRp07006PNG = 0x00001685,

    /// <summary>
    /// KEYMAP RP 07 007 PNG
    /// </summary>
    KeymapRp07007PNG = 0x00001686,

    /// <summary>
    /// KEYMAP RP 07 008 PNG
    /// </summary>
    KeymapRp07008PNG = 0x00001687,

    /// <summary>
    /// KEYMAP RP 07 009 PNG
    /// </summary>
    KeymapRp07009PNG = 0x00001688,

    /// <summary>
    /// KEYMAP RP 07 010 PNG
    /// </summary>
    KeymapRp07010PNG = 0x00001689,

    /// <summary>
    /// KEYMAP RP 08 001 PNG
    /// </summary>
    KeymapRp08001PNG = 0x00001690,

    /// <summary>
    /// KEYMAP RP 08 002 PNG
    /// </summary>
    KeymapRp08002PNG = 0x00001691,

    /// <summary>
    /// KEYMAP RP 08 003 PNG
    /// </summary>
    KeymapRp08003PNG = 0x00001692,

    /// <summary>
    /// KEYMAP RP 08 004 PNG
    /// </summary>
    KeymapRp08004PNG = 0x00001693,

    /// <summary>
    /// KEYMAP RP 08 005 PNG
    /// </summary>
    KeymapRp08005PNG = 0x00001694,

    /// <summary>
    /// KEYMAP RP 08 006 PNG
    /// </summary>
    KeymapRp08006PNG = 0x00001695,

    /// <summary>
    /// KEYMAP RP 08 007 PNG
    /// </summary>
    KeymapRp08007PNG = 0x00001696,

    /// <summary>
    /// KEYMAP RP 08 008 PNG
    /// </summary>
    KeymapRp08008PNG = 0x00001697,

    /// <summary>
    /// KEYMAP RP 08 009 PNG
    /// </summary>
    KeymapRp08009PNG = 0x00001698,

    /// <summary>
    /// KEYMAP RP 08 010 PNG
    /// </summary>
    KeymapRp08010PNG = 0x00001699,

    /// <summary>
    /// KEYMAP RP 09 001 PNG
    /// </summary>
    KeymapRp09001PNG = 0x000016A0,

    /// <summary>
    /// KEYMAP RP 09 002 PNG
    /// </summary>
    KeymapRp09002PNG = 0x000016A1,

    /// <summary>
    /// KEYMAP RP 09 003 PNG
    /// </summary>
    KeymapRp09003PNG = 0x000016A2,

    /// <summary>
    /// KEYMAP RP 09 004 PNG
    /// </summary>
    KeymapRp09004PNG = 0x000016A3,

    /// <summary>
    /// KEYMAP RP 09 005 PNG
    /// </summary>
    KeymapRp09005PNG = 0x000016A4,

    /// <summary>
    /// KEYMAP RP 09 006 PNG
    /// </summary>
    KeymapRp09006PNG = 0x000016A5,

    /// <summary>
    /// KEYMAP RP 09 007 PNG
    /// </summary>
    KeymapRp09007PNG = 0x000016A6,

    /// <summary>
    /// KEYMAP RP 09 008 PNG
    /// </summary>
    KeymapRp09008PNG = 0x000016A7,

    /// <summary>
    /// KEYMAP RP 09 009 PNG
    /// </summary>
    KeymapRp09009PNG = 0x000016A8,

    /// <summary>
    /// KEYMAP RP 09 010 PNG
    /// </summary>
    KeymapRp09010PNG = 0x000016A9,

    /// <summary>
    /// KEYMAP RP 10 001 PNG
    /// </summary>
    KeymapRp10001PNG = 0x000016B0,

    /// <summary>
    /// KEYMAP RP 10 002 PNG
    /// </summary>
    KeymapRp10002PNG = 0x000016B1,

    /// <summary>
    /// KEYMAP RP 10 003 PNG
    /// </summary>
    KeymapRp10003PNG = 0x000016B2,

    /// <summary>
    /// KEYMAP RP 10 004 PNG
    /// </summary>
    KeymapRp10004PNG = 0x000016B3,

    /// <summary>
    /// KEYMAP RP 10 005 PNG
    /// </summary>
    KeymapRp10005PNG = 0x000016B4,

    /// <summary>
    /// KEYMAP RP 10 006 PNG
    /// </summary>
    KeymapRp10006PNG = 0x000016B5,

    /// <summary>
    /// KEYMAP RP 10 007 PNG
    /// </summary>
    KeymapRp10007PNG = 0x000016B6,

    /// <summary>
    /// KEYMAP RP 10 008 PNG
    /// </summary>
    KeymapRp10008PNG = 0x000016B7,

    /// <summary>
    /// KEYMAP RP 10 009 PNG
    /// </summary>
    KeymapRp10009PNG = 0x000016B8,

    /// <summary>
    /// KEYMAP RP 10 010 PNG
    /// </summary>
    KeymapRp10010PNG = 0x000016B9,

    /// <summary>
    /// KEYMAP RP 11 001 PNG
    /// </summary>
    KeymapRp11001PNG = 0x000016C0,

    /// <summary>
    /// KEYMAP RP 11 002 PNG
    /// </summary>
    KeymapRp11002PNG = 0x000016C1,

    /// <summary>
    /// KEYMAP RP 11 003 PNG
    /// </summary>
    KeymapRp11003PNG = 0x000016C2,

    /// <summary>
    /// KEYMAP RP 11 004 PNG
    /// </summary>
    KeymapRp11004PNG = 0x000016C3,

    /// <summary>
    /// KEYMAP RP 11 005 PNG
    /// </summary>
    KeymapRp11005PNG = 0x000016C4,

    /// <summary>
    /// KEYMAP RP 11 006 PNG
    /// </summary>
    KeymapRp11006PNG = 0x000016C5,

    /// <summary>
    /// KEYMAP RP 11 007 PNG
    /// </summary>
    KeymapRp11007PNG = 0x000016C6,

    /// <summary>
    /// KEYMAP RP 11 008 PNG
    /// </summary>
    KeymapRp11008PNG = 0x000016C7,

    /// <summary>
    /// KEYMAP RP 11 009 PNG
    /// </summary>
    KeymapRp11009PNG = 0x000016C8,

    /// <summary>
    /// KEYMAP RP 11 010 PNG
    /// </summary>
    KeymapRp11010PNG = 0x000016C9,

    /// <summary>
    /// KEYMAP RP 12 001 PNG
    /// </summary>
    KeymapRp12001PNG = 0x000016D0,

    /// <summary>
    /// KEYMAP RP 12 002 PNG
    /// </summary>
    KeymapRp12002PNG = 0x000016D1,

    /// <summary>
    /// KEYMAP RP 12 003 PNG
    /// </summary>
    KeymapRp12003PNG = 0x000016D2,

    /// <summary>
    /// KEYMAP RP 12 004 PNG
    /// </summary>
    KeymapRp12004PNG = 0x000016D3,

    /// <summary>
    /// KEYMAP RP 12 005 PNG
    /// </summary>
    KeymapRp12005PNG = 0x000016D4,

    /// <summary>
    /// KEYMAP RP 12 006 PNG
    /// </summary>
    KeymapRp12006PNG = 0x000016D5,

    /// <summary>
    /// KEYMAP RP 12 007 PNG
    /// </summary>
    KeymapRp12007PNG = 0x000016D6,

    /// <summary>
    /// KEYMAP RP 12 008 PNG
    /// </summary>
    KeymapRp12008PNG = 0x000016D7,

    /// <summary>
    /// KEYMAP RP 12 009 PNG
    /// </summary>
    KeymapRp12009PNG = 0x000016D8,

    /// <summary>
    /// KEYMAP RP 12 010 PNG
    /// </summary>
    KeymapRp12010PNG = 0x000016D9,

    /// <summary>
    /// KEYMAP RP 13 001 PNG
    /// </summary>
    KeymapRp13001PNG = 0x000016E0,

    /// <summary>
    /// KEYMAP RP 13 002 PNG
    /// </summary>
    KeymapRp13002PNG = 0x000016E1,

    /// <summary>
    /// KEYMAP RP 13 003 PNG
    /// </summary>
    KeymapRp13003PNG = 0x000016E2,

    /// <summary>
    /// KEYMAP RP 13 004 PNG
    /// </summary>
    KeymapRp13004PNG = 0x000016E3,

    /// <summary>
    /// KEYMAP RP 13 005 PNG
    /// </summary>
    KeymapRp13005PNG = 0x000016E4,

    /// <summary>
    /// KEYMAP RP 13 006 PNG
    /// </summary>
    KeymapRp13006PNG = 0x000016E5,

    /// <summary>
    /// KEYMAP RP 13 007 PNG
    /// </summary>
    KeymapRp13007PNG = 0x000016E6,

    /// <summary>
    /// KEYMAP RP 13 008 PNG
    /// </summary>
    KeymapRp13008PNG = 0x000016E7,

    /// <summary>
    /// KEYMAP RP 13 009 PNG
    /// </summary>
    KeymapRp13009PNG = 0x000016E8,

    /// <summary>
    /// KEYMAP RP 13 010 PNG
    /// </summary>
    KeymapRp13010PNG = 0x000016E9,

    /// <summary>
    /// KEYMAP RP 14 001 PNG
    /// </summary>
    KeymapRp14001PNG = 0x000016F0,

    /// <summary>
    /// KEYMAP RP 14 002 PNG
    /// </summary>
    KeymapRp14002PNG = 0x000016F1,

    /// <summary>
    /// KEYMAP RP 14 003 PNG
    /// </summary>
    KeymapRp14003PNG = 0x000016F2,

    /// <summary>
    /// KEYMAP RP 14 004 PNG
    /// </summary>
    KeymapRp14004PNG = 0x000016F3,

    /// <summary>
    /// KEYMAP RP 14 005 PNG
    /// </summary>
    KeymapRp14005PNG = 0x000016F4,

    /// <summary>
    /// KEYMAP RP 14 006 PNG
    /// </summary>
    KeymapRp14006PNG = 0x000016F5,

    /// <summary>
    /// KEYMAP RP 14 007 PNG
    /// </summary>
    KeymapRp14007PNG = 0x000016F6,

    /// <summary>
    /// KEYMAP RP 14 008 PNG
    /// </summary>
    KeymapRp14008PNG = 0x000016F7,

    /// <summary>
    /// KEYMAP RP 14 009 PNG
    /// </summary>
    KeymapRp14009PNG = 0x000016F8,

    /// <summary>
    /// KEYMAP RP 14 010 PNG
    /// </summary>
    KeymapRp14010PNG = 0x000016F9,

    /// <summary>
    /// KEYMAP RP 15 001 PNG
    /// </summary>
    KeymapRp15001PNG = 0x00001700,

    /// <summary>
    /// KEYMAP RP 15 002 PNG
    /// </summary>
    KeymapRp15002PNG = 0x00001701,

    /// <summary>
    /// KEYMAP RP 15 003 PNG
    /// </summary>
    KeymapRp15003PNG = 0x00001702,

    /// <summary>
    /// KEYMAP RP 15 004 PNG
    /// </summary>
    KeymapRp15004PNG = 0x00001703,

    /// <summary>
    /// KEYMAP RP 15 005 PNG
    /// </summary>
    KeymapRp15005PNG = 0x00001704,

    /// <summary>
    /// KEYMAP RP 15 006 PNG
    /// </summary>
    KeymapRp15006PNG = 0x00001705,

    /// <summary>
    /// KEYMAP RP 15 007 PNG
    /// </summary>
    KeymapRp15007PNG = 0x00001706,

    /// <summary>
    /// KEYMAP RP 15 008 PNG
    /// </summary>
    KeymapRp15008PNG = 0x00001707,

    /// <summary>
    /// KEYMAP RP 15 009 PNG
    /// </summary>
    KeymapRp15009PNG = 0x00001708,

    /// <summary>
    /// KEYMAP RP 15 010 PNG
    /// </summary>
    KeymapRp15010PNG = 0x00001709,

    /// <summary>
    /// KEYMAP RP 16 001 PNG
    /// </summary>
    KeymapRp16001PNG = 0x00001710,

    /// <summary>
    /// KEYMAP RP 16 002 PNG
    /// </summary>
    KeymapRp16002PNG = 0x00001711,

    /// <summary>
    /// KEYMAP RP 16 003 PNG
    /// </summary>
    KeymapRp16003PNG = 0x00001712,

    /// <summary>
    /// KEYMAP RP 16 004 PNG
    /// </summary>
    KeymapRp16004PNG = 0x00001713,

    /// <summary>
    /// KEYMAP RP 16 005 PNG
    /// </summary>
    KeymapRp16005PNG = 0x00001714,

    /// <summary>
    /// KEYMAP RP 16 006 PNG
    /// </summary>
    KeymapRp16006PNG = 0x00001715,

    /// <summary>
    /// KEYMAP RP 16 007 PNG
    /// </summary>
    KeymapRp16007PNG = 0x00001716,

    /// <summary>
    /// KEYMAP RP 16 008 PNG
    /// </summary>
    KeymapRp16008PNG = 0x00001717,

    /// <summary>
    /// KEYMAP RP 16 009 PNG
    /// </summary>
    KeymapRp16009PNG = 0x00001718,

    /// <summary>
    /// KEYMAP RP 16 010 PNG
    /// </summary>
    KeymapRp16010PNG = 0x00001719,

    /// <summary>
    /// KEYMAP RP 17 001 PNG
    /// </summary>
    KeymapRp17001PNG = 0x00001720,

    /// <summary>
    /// KEYMAP RP 17 002 PNG
    /// </summary>
    KeymapRp17002PNG = 0x00001721,

    /// <summary>
    /// KEYMAP RP 17 003 PNG
    /// </summary>
    KeymapRp17003PNG = 0x00001722,

    /// <summary>
    /// KEYMAP RP 17 004 PNG
    /// </summary>
    KeymapRp17004PNG = 0x00001723,

    /// <summary>
    /// KEYMAP RP 17 005 PNG
    /// </summary>
    KeymapRp17005PNG = 0x00001724,

    /// <summary>
    /// KEYMAP RP 17 006 PNG
    /// </summary>
    KeymapRp17006PNG = 0x00001725,

    /// <summary>
    /// KEYMAP RP 17 007 PNG
    /// </summary>
    KeymapRp17007PNG = 0x00001726,

    /// <summary>
    /// KEYMAP RP 17 008 PNG
    /// </summary>
    KeymapRp17008PNG = 0x00001727,

    /// <summary>
    /// KEYMAP RP 17 009 PNG
    /// </summary>
    KeymapRp17009PNG = 0x00001728,

    /// <summary>
    /// KEYMAP RP 17 010 PNG
    /// </summary>
    KeymapRp17010PNG = 0x00001729,

    /// <summary>
    /// KEYMAP RP 18 001 PNG
    /// </summary>
    KeymapRp18001PNG = 0x00001730,

    /// <summary>
    /// KEYMAP RP 18 002 PNG
    /// </summary>
    KeymapRp18002PNG = 0x00001731,

    /// <summary>
    /// KEYMAP RP 18 003 PNG
    /// </summary>
    KeymapRp18003PNG = 0x00001732,

    /// <summary>
    /// KEYMAP RP 18 004 PNG
    /// </summary>
    KeymapRp18004PNG = 0x00001733,

    /// <summary>
    /// KEYMAP RP 18 005 PNG
    /// </summary>
    KeymapRp18005PNG = 0x00001734,

    /// <summary>
    /// KEYMAP RP 18 006 PNG
    /// </summary>
    KeymapRp18006PNG = 0x00001735,

    /// <summary>
    /// KEYMAP RP 18 007 PNG
    /// </summary>
    KeymapRp18007PNG = 0x00001736,

    /// <summary>
    /// KEYMAP RP 18 008 PNG
    /// </summary>
    KeymapRp18008PNG = 0x00001737,

    /// <summary>
    /// KEYMAP RP 18 009 PNG
    /// </summary>
    KeymapRp18009PNG = 0x00001738,

    /// <summary>
    /// KEYMAP RP 18 010 PNG
    /// </summary>
    KeymapRp18010PNG = 0x00001739,

    /// <summary>
    /// KEYMAP RP 19 001 PNG
    /// </summary>
    KeymapRp19001PNG = 0x00001740,

    /// <summary>
    /// KEYMAP RP 19 002 PNG
    /// </summary>
    KeymapRp19002PNG = 0x00001741,

    /// <summary>
    /// KEYMAP RP 19 003 PNG
    /// </summary>
    KeymapRp19003PNG = 0x00001742,

    /// <summary>
    /// KEYMAP RP 19 004 PNG
    /// </summary>
    KeymapRp19004PNG = 0x00001743,

    /// <summary>
    /// KEYMAP RP 19 005 PNG
    /// </summary>
    KeymapRp19005PNG = 0x00001744,

    /// <summary>
    /// KEYMAP RP 19 006 PNG
    /// </summary>
    KeymapRp19006PNG = 0x00001745,

    /// <summary>
    /// KEYMAP RP 19 007 PNG
    /// </summary>
    KeymapRp19007PNG = 0x00001746,

    /// <summary>
    /// KEYMAP RP 19 008 PNG
    /// </summary>
    KeymapRp19008PNG = 0x00001747,

    /// <summary>
    /// KEYMAP RP 19 009 PNG
    /// </summary>
    KeymapRp19009PNG = 0x00001748,

    /// <summary>
    /// KEYMAP RP 19 010 PNG
    /// </summary>
    KeymapRp19010PNG = 0x00001749,

    /// <summary>
    /// KEYMAP RP 20 001 PNG
    /// </summary>
    KeymapRp20001PNG = 0x00001750,

    /// <summary>
    /// KEYMAP RP 20 002 PNG
    /// </summary>
    KeymapRp20002PNG = 0x00001751,

    /// <summary>
    /// KEYMAP RP 20 003 PNG
    /// </summary>
    KeymapRp20003PNG = 0x00001752,

    /// <summary>
    /// KEYMAP RP 20 004 PNG
    /// </summary>
    KeymapRp20004PNG = 0x00001753,

    /// <summary>
    /// KEYMAP RP 20 005 PNG
    /// </summary>
    KeymapRp20005PNG = 0x00001754,

    /// <summary>
    /// KEYMAP RP 20 006 PNG
    /// </summary>
    KeymapRp20006PNG = 0x00001755,

    /// <summary>
    /// KEYMAP RP 20 007 PNG
    /// </summary>
    KeymapRp20007PNG = 0x00001756,

    /// <summary>
    /// KEYMAP RP 20 008 PNG
    /// </summary>
    KeymapRp20008PNG = 0x00001757,

    /// <summary>
    /// KEYMAP RP 20 009 PNG
    /// </summary>
    KeymapRp20009PNG = 0x00001758,

    /// <summary>
    /// KEYMAP RP 20 010 PNG
    /// </summary>
    KeymapRp20010PNG = 0x00001759,

    /// <summary>
    /// KEYMAP RP 21 001 PNG
    /// </summary>
    KeymapRp21001PNG = 0x00001760,

    /// <summary>
    /// KEYMAP RP 21 002 PNG
    /// </summary>
    KeymapRp21002PNG = 0x00001761,

    /// <summary>
    /// KEYMAP RP 21 003 PNG
    /// </summary>
    KeymapRp21003PNG = 0x00001762,

    /// <summary>
    /// KEYMAP RP 21 004 PNG
    /// </summary>
    KeymapRp21004PNG = 0x00001763,

    /// <summary>
    /// KEYMAP RP 21 005 PNG
    /// </summary>
    KeymapRp21005PNG = 0x00001764,

    /// <summary>
    /// KEYMAP RP 21 006 PNG
    /// </summary>
    KeymapRp21006PNG = 0x00001765,

    /// <summary>
    /// KEYMAP RP 21 007 PNG
    /// </summary>
    KeymapRp21007PNG = 0x00001766,

    /// <summary>
    /// KEYMAP RP 21 008 PNG
    /// </summary>
    KeymapRp21008PNG = 0x00001767,

    /// <summary>
    /// KEYMAP RP 21 009 PNG
    /// </summary>
    KeymapRp21009PNG = 0x00001768,

    /// <summary>
    /// KEYMAP RP 21 010 PNG
    /// </summary>
    KeymapRp21010PNG = 0x00001769,

    /// <summary>
    /// KEYMAP RP 22 001 PNG
    /// </summary>
    KeymapRp22001PNG = 0x00001770,

    /// <summary>
    /// KEYMAP RP 22 002 PNG
    /// </summary>
    KeymapRp22002PNG = 0x00001771,

    /// <summary>
    /// KEYMAP RP 22 003 PNG
    /// </summary>
    KeymapRp22003PNG = 0x00001772,

    /// <summary>
    /// KEYMAP RP 22 004 PNG
    /// </summary>
    KeymapRp22004PNG = 0x00001773,

    /// <summary>
    /// KEYMAP RP 22 005 PNG
    /// </summary>
    KeymapRp22005PNG = 0x00001774,

    /// <summary>
    /// KEYMAP RP 22 006 PNG
    /// </summary>
    KeymapRp22006PNG = 0x00001775,

    /// <summary>
    /// KEYMAP RP 22 007 PNG
    /// </summary>
    KeymapRp22007PNG = 0x00001776,

    /// <summary>
    /// KEYMAP RP 22 008 PNG
    /// </summary>
    KeymapRp22008PNG = 0x00001777,

    /// <summary>
    /// KEYMAP RP 22 009 PNG
    /// </summary>
    KeymapRp22009PNG = 0x00001778,

    /// <summary>
    /// KEYMAP RP 22 010 PNG
    /// </summary>
    KeymapRp22010PNG = 0x00001779,

    /// <summary>
    /// KEYMAP RP 23 001 PNG
    /// </summary>
    KeymapRp23001PNG = 0x00001780,

    /// <summary>
    /// KEYMAP RP 23 002 PNG
    /// </summary>
    KeymapRp23002PNG = 0x00001781,

    /// <summary>
    /// KEYMAP RP 23 003 PNG
    /// </summary>
    KeymapRp23003PNG = 0x00001782,

    /// <summary>
    /// KEYMAP RP 23 004 PNG
    /// </summary>
    KeymapRp23004PNG = 0x00001783,

    /// <summary>
    /// KEYMAP RP 23 005 PNG
    /// </summary>
    KeymapRp23005PNG = 0x00001784,

    /// <summary>
    /// KEYMAP RP 23 006 PNG
    /// </summary>
    KeymapRp23006PNG = 0x00001785,

    /// <summary>
    /// KEYMAP RP 23 007 PNG
    /// </summary>
    KeymapRp23007PNG = 0x00001786,

    /// <summary>
    /// KEYMAP RP 23 008 PNG
    /// </summary>
    KeymapRp23008PNG = 0x00001787,

    /// <summary>
    /// KEYMAP RP 23 009 PNG
    /// </summary>
    KeymapRp23009PNG = 0x00001788,

    /// <summary>
    /// KEYMAP RP 23 010 PNG
    /// </summary>
    KeymapRp23010PNG = 0x00001789,

    /// <summary>
    /// KEYMAP RP 24 001 PNG
    /// </summary>
    KeymapRp24001PNG = 0x00001790,

    /// <summary>
    /// KEYMAP RP 24 002 PNG
    /// </summary>
    KeymapRp24002PNG = 0x00001791,

    /// <summary>
    /// KEYMAP RP 24 003 PNG
    /// </summary>
    KeymapRp24003PNG = 0x00001792,

    /// <summary>
    /// KEYMAP RP 24 004 PNG
    /// </summary>
    KeymapRp24004PNG = 0x00001793,

    /// <summary>
    /// KEYMAP RP 24 005 PNG
    /// </summary>
    KeymapRp24005PNG = 0x00001794,

    /// <summary>
    /// KEYMAP RP 24 006 PNG
    /// </summary>
    KeymapRp24006PNG = 0x00001795,

    /// <summary>
    /// KEYMAP RP 24 007 PNG
    /// </summary>
    KeymapRp24007PNG = 0x00001796,

    /// <summary>
    /// KEYMAP RP 24 008 PNG
    /// </summary>
    KeymapRp24008PNG = 0x00001797,

    /// <summary>
    /// KEYMAP RP 24 009 PNG
    /// </summary>
    KeymapRp24009PNG = 0x00001798,

    /// <summary>
    /// KEYMAP RP 24 010 PNG
    /// </summary>
    KeymapRp24010PNG = 0x00001799,

    /// <summary>
    /// KEYMAP RP 25 001 PNG
    /// </summary>
    KeymapRp25001PNG = 0x000017A0,

    /// <summary>
    /// KEYMAP RP 25 002 PNG
    /// </summary>
    KeymapRp25002PNG = 0x000017A1,

    /// <summary>
    /// KEYMAP RP 25 003 PNG
    /// </summary>
    KeymapRp25003PNG = 0x000017A2,

    /// <summary>
    /// KEYMAP RP 25 004 PNG
    /// </summary>
    KeymapRp25004PNG = 0x000017A3,

    /// <summary>
    /// KEYMAP RP 25 005 PNG
    /// </summary>
    KeymapRp25005PNG = 0x000017A4,

    /// <summary>
    /// KEYMAP RP 25 006 PNG
    /// </summary>
    KeymapRp25006PNG = 0x000017A5,

    /// <summary>
    /// KEYMAP RP 25 007 PNG
    /// </summary>
    KeymapRp25007PNG = 0x000017A6,

    /// <summary>
    /// KEYMAP RP 25 008 PNG
    /// </summary>
    KeymapRp25008PNG = 0x000017A7,

    /// <summary>
    /// KEYMAP RP 25 009 PNG
    /// </summary>
    KeymapRp25009PNG = 0x000017A8,

    /// <summary>
    /// KEYMAP RP 25 010 PNG
    /// </summary>
    KeymapRp25010PNG = 0x000017A9,

    /// <summary>
    /// KEYMAP RP 26 001 PNG
    /// </summary>
    KeymapRp26001PNG = 0x000017B0,

    /// <summary>
    /// KEYMAP RP 26 002 PNG
    /// </summary>
    KeymapRp26002PNG = 0x000017B1,

    /// <summary>
    /// KEYMAP RP 26 003 PNG
    /// </summary>
    KeymapRp26003PNG = 0x000017B2,

    /// <summary>
    /// KEYMAP RP 26 004 PNG
    /// </summary>
    KeymapRp26004PNG = 0x000017B3,

    /// <summary>
    /// KEYMAP RP 26 005 PNG
    /// </summary>
    KeymapRp26005PNG = 0x000017B4,

    /// <summary>
    /// KEYMAP RP 26 006 PNG
    /// </summary>
    KeymapRp26006PNG = 0x000017B5,

    /// <summary>
    /// KEYMAP RP 26 007 PNG
    /// </summary>
    KeymapRp26007PNG = 0x000017B6,

    /// <summary>
    /// KEYMAP RP 26 008 PNG
    /// </summary>
    KeymapRp26008PNG = 0x000017B7,

    /// <summary>
    /// KEYMAP RP 26 009 PNG
    /// </summary>
    KeymapRp26009PNG = 0x000017B8,

    /// <summary>
    /// KEYMAP RP 26 010 PNG
    /// </summary>
    KeymapRp26010PNG = 0x000017B9,

    /// <summary>
    /// KEYMAP RP 27 001 PNG
    /// </summary>
    KeymapRp27001PNG = 0x000017C0,

    /// <summary>
    /// KEYMAP RP 27 002 PNG
    /// </summary>
    KeymapRp27002PNG = 0x000017C1,

    /// <summary>
    /// KEYMAP RP 27 003 PNG
    /// </summary>
    KeymapRp27003PNG = 0x000017C2,

    /// <summary>
    /// KEYMAP RP 27 004 PNG
    /// </summary>
    KeymapRp27004PNG = 0x000017C3,

    /// <summary>
    /// KEYMAP RP 27 005 PNG
    /// </summary>
    KeymapRp27005PNG = 0x000017C4,

    /// <summary>
    /// KEYMAP RP 27 006 PNG
    /// </summary>
    KeymapRp27006PNG = 0x000017C5,

    /// <summary>
    /// KEYMAP RP 27 007 PNG
    /// </summary>
    KeymapRp27007PNG = 0x000017C6,

    /// <summary>
    /// KEYMAP RP 27 008 PNG
    /// </summary>
    KeymapRp27008PNG = 0x000017C7,

    /// <summary>
    /// KEYMAP RP 27 009 PNG
    /// </summary>
    KeymapRp27009PNG = 0x000017C8,

    /// <summary>
    /// KEYMAP RP 27 010 PNG
    /// </summary>
    KeymapRp27010PNG = 0x000017C9,

    /// <summary>
    /// KEYMAP RP 28 001 PNG
    /// </summary>
    KeymapRp28001PNG = 0x000017D0,

    /// <summary>
    /// KEYMAP RP 28 002 PNG
    /// </summary>
    KeymapRp28002PNG = 0x000017D1,

    /// <summary>
    /// KEYMAP RP 28 003 PNG
    /// </summary>
    KeymapRp28003PNG = 0x000017D2,

    /// <summary>
    /// KEYMAP RP 28 004 PNG
    /// </summary>
    KeymapRp28004PNG = 0x000017D3,

    /// <summary>
    /// KEYMAP RP 28 005 PNG
    /// </summary>
    KeymapRp28005PNG = 0x000017D4,

    /// <summary>
    /// KEYMAP RP 28 006 PNG
    /// </summary>
    KeymapRp28006PNG = 0x000017D5,

    /// <summary>
    /// KEYMAP RP 28 007 PNG
    /// </summary>
    KeymapRp28007PNG = 0x000017D6,

    /// <summary>
    /// KEYMAP RP 28 008 PNG
    /// </summary>
    KeymapRp28008PNG = 0x000017D7,

    /// <summary>
    /// KEYMAP RP 28 009 PNG
    /// </summary>
    KeymapRp28009PNG = 0x000017D8,

    /// <summary>
    /// KEYMAP RP 28 010 PNG
    /// </summary>
    KeymapRp28010PNG = 0x000017D9,

    /// <summary>
    /// KEYMAP RP 29 001 PNG
    /// </summary>
    KeymapRp29001PNG = 0x000017E0,

    /// <summary>
    /// KEYMAP RP 29 002 PNG
    /// </summary>
    KeymapRp29002PNG = 0x000017E1,

    /// <summary>
    /// KEYMAP RP 29 003 PNG
    /// </summary>
    KeymapRp29003PNG = 0x000017E2,

    /// <summary>
    /// KEYMAP RP 29 004 PNG
    /// </summary>
    KeymapRp29004PNG = 0x000017E3,

    /// <summary>
    /// KEYMAP RP 29 005 PNG
    /// </summary>
    KeymapRp29005PNG = 0x000017E4,

    /// <summary>
    /// KEYMAP RP 29 006 PNG
    /// </summary>
    KeymapRp29006PNG = 0x000017E5,

    /// <summary>
    /// KEYMAP RP 29 007 PNG
    /// </summary>
    KeymapRp29007PNG = 0x000017E6,

    /// <summary>
    /// KEYMAP RP 29 008 PNG
    /// </summary>
    KeymapRp29008PNG = 0x000017E7,

    /// <summary>
    /// KEYMAP RP 29 009 PNG
    /// </summary>
    KeymapRp29009PNG = 0x000017E8,

    /// <summary>
    /// KEYMAP RP 29 010 PNG
    /// </summary>
    KeymapRp29010PNG = 0x000017E9,

    /// <summary>
    /// KEYMAP RP 30 001 PNG
    /// </summary>
    KeymapRp30001PNG = 0x000017F0,

    /// <summary>
    /// KEYMAP RP 30 002 PNG
    /// </summary>
    KeymapRp30002PNG = 0x000017F1,

    /// <summary>
    /// KEYMAP RP 30 003 PNG
    /// </summary>
    KeymapRp30003PNG = 0x000017F2,

    /// <summary>
    /// KEYMAP RP 30 004 PNG
    /// </summary>
    KeymapRp30004PNG = 0x000017F3,

    /// <summary>
    /// KEYMAP RP 30 005 PNG
    /// </summary>
    KeymapRp30005PNG = 0x000017F4,

    /// <summary>
    /// KEYMAP RP 30 006 PNG
    /// </summary>
    KeymapRp30006PNG = 0x000017F5,

    /// <summary>
    /// KEYMAP RP 30 007 PNG
    /// </summary>
    KeymapRp30007PNG = 0x000017F6,

    /// <summary>
    /// KEYMAP RP 30 008 PNG
    /// </summary>
    KeymapRp30008PNG = 0x000017F7,

    /// <summary>
    /// KEYMAP RP 30 009 PNG
    /// </summary>
    KeymapRp30009PNG = 0x000017F8,

    /// <summary>
    /// KEYMAP RP 30 010 PNG
    /// </summary>
    KeymapRp30010PNG = 0x000017F9

}
