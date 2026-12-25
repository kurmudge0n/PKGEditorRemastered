using System.ComponentModel;

namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the Identifiers for the Entries That Can Appear in a PKG
/// </summary>
public enum ENTRY_ID : uint
{

    /// <summary>
    /// The .digests Entry
    /// </summary>
    [Description(".digests")]
    Digests = 0x00000001,

    /// <summary>
    /// The .entry_keys Entry
    /// </summary>
    [Description(".entry_keys")]
    EntryKeys = 0x00000010,

    /// <summary>
    /// The .image_key Entry
    /// </summary>
    [Description(".image_key")]
    ImageKey = 0x00000020,

    // Found in DP PKG

    /// <summary>
    /// Unknown Entry ID 0x21
    /// </summary>
    Unknown21 = 0x00000021,

    /// <summary>
    /// The .general_digests Entry
    /// </summary>
    [Description(".general_digests")]
    GeneralDigests = 0x00000080,

    // Found in DP PKG

    /// <summary>
    /// Unknown Entry ID 0xC0
    /// </summary>
    UnknownC0 = 0x000000C0,

    /// <summary>
    /// The .metas Entry
    /// </summary>
    [Description(".metas")]
    Metas = 0x00000100,

    /// <summary>
    /// The .entry_names Entry
    /// </summary>
    [Description(".entry_names")]
    EntryNames = 0x00000200,

    /// <summary>
    /// The license.dat Entry
    /// </summary>
    [Description("license.dat")]
    LicenseDAT = 0x00000400,

    /// <summary>
    /// The license.info Entry
    /// </summary>
    [Description("license.info")]
    LicenseInfo = 0x00000401,

    /// <summary>
    /// The nptitle.dat Entry
    /// </summary>
    [Description("nptitle.dat")]
    NPTitleDAT = 0x00000402,

    /// <summary>
    /// The npbind.dat Entry
    /// </summary>
    [Description("npbind.dat")]
    NPBindDAT = 0x00000403,

    /// <summary>
    /// The selfinfo.dat Entry
    /// </summary>
    [Description("selfinfo.dat")]
    SelfInfoDAT = 0x00000404,

    /// <summary>
    /// The imageinfo.dat Entry
    /// </summary>
    [Description("imageinfo.dat")]
    ImageInfoDAT = 0x00000406,

    /// <summary>
    /// The target-deltainfo.dat Entry
    /// </summary>
    [Description("target-deltainfo.dat")]
    TargetDeltaInfoDAT = 0x00000407,

    /// <summary>
    /// The origin-deltainfo.dat Entry
    /// </summary>
    [Description("origin-deltainfo.dat")]
    OriginDeltaInfoDAT = 0x00000408,

    /// <summary>
    /// The psreserved.dat Entry
    /// </summary>
    [Description("psreserved.dat")]
    PSReservedDAT = 0x00000409,

    /// <summary>
    /// The param.sfo Entry
    /// </summary>
    [Description("param.sfo")]
    ParamSFO = 0x00001000,

    /// <summary>
    /// The playgo-chunk.dat Entry
    /// </summary>
    [Description("playgo-chunk.dat")]
    PlayGoChunkDAT = 0x00001001,

    /// <summary>
    /// The playgo-chunk.sha Entry
    /// </summary>
    [Description("playgo-chunk.sha")]
    PlayGoChunkSHA = 0x00001002,

    /// <summary>
    /// The playgo-manifest.xml Entry
    /// </summary>
    [Description("playgo-manifest.xml")]
    PlayGoManifestXML = 0x00001003,

    /// <summary>
    /// The pronunciation.xml Entry
    /// </summary>
    [Description("pronunciation.xml")]
    PronunciationXML = 0x00001004,

    /// <summary>
    /// The pronunciation.sig Entry
    /// </summary>
    [Description("pronunciation.sig")]
    PronunciationSignature = 0x00001005,

    /// <summary>
    /// The pic1.png Entry
    /// </summary>
    [Description("pic1.png")]
    Pic1PNG = 0x00001006,

    /// <summary>
    /// The pubtoolinfo.dat Entry
    /// </summary>
    [Description("pubtoolinfo.dat")]
    PubToolInfoDAT = 0x00001007,

    /// <summary>
    /// The app/playgo-chunk.dat Entry
    /// </summary>
    [Description("app/playgo-chunk.dat")]
    AppPlayGoChunkDAT = 0x00001008,

    /// <summary>
    /// The app/playgo-chunk.sha Entry
    /// </summary>
    [Description("app/playgo-chunk.sha")]
    AppPlayGoChunkSHA = 0x00001009,

    /// <summary>
    /// The app/playgo-manifest.xml Entry
    /// </summary>
    [Description("app/playgo-manifest.xml")]
    AppPlayGoManifestXML = 0x0000100A,

    /// <summary>
    /// The shareparam.json Entry
    /// </summary>
    [Description("shareparam.json")]
    ShareParamJSON = 0x0000100B,

    /// <summary>
    /// The shareoverlayimage.png Entry
    /// </summary>
    [Description("shareoverlayimage.png")]
    ShareOverlayImagePNG = 0x0000100C,

    /// <summary>
    /// The save_data.png Entry
    /// </summary>
    [Description("save_data.png")]
    SaveDataPNG = 0x0000100D,

    /// <summary>
    /// The shareprivacyguardimage.png Entry
    /// </summary>
    [Description("shareprivacyguardimage.png")]
    SharePrivacyGuardImagePNG = 0x0000100E,

    /// <summary>
    /// The icon0.png Entry
    /// </summary>
    [Description("icon0.png")]
    Icon0PNG = 0x00001200,

    /// <summary>
    /// The icon0_00.png Entry
    /// </summary>
    Icon000PNG = 0x00001201,

    /// <summary>
    /// The icon0_01.png Entry
    /// </summary>
    Icon001PNG = 0x00001202,

    /// <summary>
    /// The icon0_02.png Entry
    /// </summary>
    Icon002PNG = 0x00001203,

    /// <summary>
    /// The icon0_03.png Entry
    /// </summary>
    Icon003PNG = 0x00001204,

    /// <summary>
    /// The icon0_04.png Entry
    /// </summary>
    Icon004PNG = 0x00001205,

    /// <summary>
    /// The icon0_05.png Entry
    /// </summary>
    Icon005PNG = 0x00001206,

    /// <summary>
    /// The icon0_06.png Entry
    /// </summary>
    Icon006PNG = 0x00001207,

    /// <summary>
    /// The icon0_07.png Entry
    /// </summary>
    Icon007PNG = 0x00001208,

    /// <summary>
    /// The icon0_08.png Entry
    /// </summary>
    Icon008PNG = 0x00001209,

    /// <summary>
    /// The icon0_09.png Entry
    /// </summary>
    Icon009PNG = 0x0000120A,

    /// <summary>
    /// The icon0_10.png Entry
    /// </summary>
    Icon010PNG = 0x0000120B,

    /// <summary>
    /// The icon0_11.png Entry
    /// </summary>
    Icon011PNG = 0x0000120C,

    /// <summary>
    /// The icon0_12.png Entry
    /// </summary>
    Icon012PNG = 0x0000120D,

    /// <summary>
    /// The icon0_13.png Entry
    /// </summary>
    Icon013PNG = 0x0000120E,

    /// <summary>
    /// The icon0_14.png Entry
    /// </summary>
    Icon014PNG = 0x0000120F,

    /// <summary>
    /// The icon0_15.png Entry
    /// </summary>
    Icon015PNG = 0x00001210,

    /// <summary>
    /// The icon0_16.png Entry
    /// </summary>
    Icon016PNG = 0x00001211,

    /// <summary>
    /// The icon0_17.png Entry
    /// </summary>
    Icon017PNG = 0x00001212,

    /// <summary>
    /// The icon0_18.png Entry
    /// </summary>
    Icon018PNG = 0x00001213,

    /// <summary>
    /// The icon0_19.png Entry
    /// </summary>
    Icon019PNG = 0x00001214,

    /// <summary>
    /// The icon0_20.png Entry
    /// </summary>
    Icon020PNG = 0x00001215,

    /// <summary>
    /// The icon0_21.png Entry
    /// </summary>
    Icon021PNG = 0x00001216,

    /// <summary>
    /// The icon0_22.png Entry
    /// </summary>
    Icon022PNG = 0x00001217,

    /// <summary>
    /// The icon0_23.png Entry
    /// </summary>
    Icon023PNG = 0x00001218,

    /// <summary>
    /// The icon0_24.png Entry
    /// </summary>
    Icon024PNG = 0x00001219,

    /// <summary>
    /// The icon0_25.png Entry
    /// </summary>
    Icon025PNG = 0x0000121A,

    /// <summary>
    /// The icon0_26.png Entry
    /// </summary>
    Icon026PNG = 0x0000121B,

    /// <summary>
    /// The icon0_27.png Entry
    /// </summary>
    Icon027PNG = 0x0000121C,

    /// <summary>
    /// The icon0_28.png Entry
    /// </summary>
    Icon028PNG = 0x0000121D,

    /// <summary>
    /// The icon0_29.png Entry
    /// </summary>
    Icon029PNG = 0x0000121E,

    /// <summary>
    /// The icon0_30.png Entry
    /// </summary>
    Icon030PNG = 0x0000121F,

    /// <summary>
    /// The pic0.png Entry
    /// </summary>
    [Description("pic0.png")]
    Pic0PNG = 0x00001220,

    /// <summary>
    /// The snd0.at9 Entry
    /// </summary>
    [Description("snd0.at9")]
    Sound0ATRAC9 = 0x00001240,

    /// <summary>
    /// The pic1_00.png Entry
    /// </summary>
    Pic100PNG = 0x00001241,

    /// <summary>
    /// The pic1_01.png Entry
    /// </summary>
    Pic101PNG = 0x00001242,

    /// <summary>
    /// The pic1_02.png Entry
    /// </summary>
    Pic102PNG = 0x00001243,

    /// <summary>
    /// The pic1_03.png Entry
    /// </summary>
    Pic103PNG = 0x00001244,

    /// <summary>
    /// The pic1_04.png Entry
    /// </summary>
    Pic104PNG = 0x00001245,

    /// <summary>
    /// The pic1_05.png Entry
    /// </summary>
    Pic105PNG = 0x00001246,

    /// <summary>
    /// The pic1_06.png Entry
    /// </summary>
    Pic106PNG = 0x00001247,

    /// <summary>
    /// The pic1_07.png Entry
    /// </summary>
    Pic107PNG = 0x00001248,

    /// <summary>
    /// The pic1_08.png Entry
    /// </summary>
    Pic108PNG = 0x00001249,

    /// <summary>
    /// The pic1_09.png Entry
    /// </summary>
    Pic109PNG = 0x0000124A,

    /// <summary>
    /// The pic1_10.png Entry
    /// </summary>
    Pic110PNG = 0x0000124B,

    /// <summary>
    /// The pic1_11.png Entry
    /// </summary>
    Pic111PNG = 0x0000124C,

    /// <summary>
    /// The pic1_12.png Entry
    /// </summary>
    Pic112PNG = 0x0000124D,

    /// <summary>
    /// The pic1_13.png Entry
    /// </summary>
    Pic113PNG = 0x0000124E,

    /// <summary>
    /// The pic1_14.png Entry
    /// </summary>
    Pic114PNG = 0x0000124F,

    /// <summary>
    /// The pic1_15.png Entry
    /// </summary>
    Pic115PNG = 0x00001250,

    /// <summary>
    /// The pic1_16.png Entry
    /// </summary>
    Pic116PNG = 0x00001251,

    /// <summary>
    /// The pic1_17.png Entry
    /// </summary>
    Pic117PNG = 0x00001252,

    /// <summary>
    /// The pic1_18.png Entry
    /// </summary>
    Pic118PNG = 0x00001253,

    /// <summary>
    /// The pic1_19.png Entry
    /// </summary>
    Pic119PNG = 0x00001254,

    /// <summary>
    /// The pic1_20.png Entry
    /// </summary>
    Pic120PNG = 0x00001255,

    /// <summary>
    /// The pic1_21.png Entry
    /// </summary>
    Pic121PNG = 0x00001256,

    /// <summary>
    /// The pic1_22.png Entry
    /// </summary>
    Pic122PNG = 0x00001257,

    /// <summary>
    /// The pic1_23.png Entry
    /// </summary>
    Pic123PNG = 0x00001258,

    /// <summary>
    /// The pic1_24.png Entry
    /// </summary>
    Pic124PNG = 0x00001259,

    /// <summary>
    /// The pic1_25.png Entry
    /// </summary>
    Pic125PNG = 0x0000125A,

    /// <summary>
    /// The pic1_26.png Entry
    /// </summary>
    Pic126PNG = 0x0000125B,

    /// <summary>
    /// The pic1_27.png Entry
    /// </summary>
    Pic127PNG = 0x0000125C,

    /// <summary>
    /// The pic1_28.png Entry
    /// </summary>
    Pic128PNG = 0x0000125D,

    /// <summary>
    /// The pic1_29.png Entry
    /// </summary>
    Pic129PNG = 0x0000125E,

    /// <summary>
    /// The pic1_30.png Entry
    /// </summary>
    Pic130PNG = 0x0000125F,

    /// <summary>
    /// The changeinfo/changeinfo.xml Entry
    /// </summary>
    [Description("changeinfo/changeinfo.xml")]
    ChangeInfoChangeInfoXML = 0x00001260,

    /// <summary>
    /// The changeinfo/changeinfo_00.xml Entry
    /// </summary>
    ChangeinfoChangeinfo00XML = 0x00001261,

    /// <summary>
    /// The changeinfo/changeinfo_01.xml Entry
    /// </summary>
    ChangeinfoChangeinfo01XML = 0x00001262,

    /// <summary>
    /// The changeinfo/changeinfo_02.xml Entry
    /// </summary>
    ChangeinfoChangeinfo02XML = 0x00001263,

    /// <summary>
    /// The changeinfo/changeinfo_03.xml Entry
    /// </summary>
    ChangeinfoChangeinfo03XML = 0x00001264,

    /// <summary>
    /// The changeinfo/changeinfo_04.xml Entry
    /// </summary>
    ChangeinfoChangeinfo04XML = 0x00001265,

    /// <summary>
    /// The changeinfo/changeinfo_05.xml Entry
    /// </summary>
    ChangeinfoChangeinfo05XML = 0x00001266,

    /// <summary>
    /// The changeinfo/changeinfo_06.xml Entry
    /// </summary>
    ChangeinfoChangeinfo06XML = 0x00001267,

    /// <summary>
    /// The changeinfo/changeinfo_07.xml Entry
    /// </summary>
    ChangeinfoChangeinfo07XML = 0x00001268,

    /// <summary>
    /// The changeinfo/changeinfo_08.xml Entry
    /// </summary>
    ChangeinfoChangeinfo08XML = 0x00001269,

    /// <summary>
    /// The changeinfo/changeinfo_09.xml Entry
    /// </summary>
    ChangeinfoChangeinfo09XML = 0x0000126A,

    /// <summary>
    /// The changeinfo/changeinfo_10.xml Entry
    /// </summary>
    ChangeinfoChangeinfo10XML = 0x0000126B,

    /// <summary>
    /// The changeinfo/changeinfo_11.xml Entry
    /// </summary>
    ChangeinfoChangeinfo11XML = 0x0000126C,

    /// <summary>
    /// The changeinfo/changeinfo_12.xml Entry
    /// </summary>
    ChangeinfoChangeinfo12XML = 0x0000126D,

    /// <summary>
    /// The changeinfo/changeinfo_13.xml Entry
    /// </summary>
    ChangeinfoChangeinfo13XML = 0x0000126E,

    /// <summary>
    /// The changeinfo/changeinfo_14.xml Entry
    /// </summary>
    ChangeinfoChangeinfo14XML = 0x0000126F,

    /// <summary>
    /// The changeinfo/changeinfo_15.xml Entry
    /// </summary>
    ChangeinfoChangeinfo15XML = 0x00001270,

    /// <summary>
    /// The changeinfo/changeinfo_16.xml Entry
    /// </summary>
    ChangeinfoChangeinfo16XML = 0x00001271,

    /// <summary>
    /// The changeinfo/changeinfo_17.xml Entry
    /// </summary>
    ChangeinfoChangeinfo17XML = 0x00001272,

    /// <summary>
    /// The changeinfo/changeinfo_18.xml Entry
    /// </summary>
    ChangeinfoChangeinfo18XML = 0x00001273,

    /// <summary>
    /// The changeinfo/changeinfo_19.xml Entry
    /// </summary>
    ChangeinfoChangeinfo19XML = 0x00001274,

    /// <summary>
    /// The changeinfo/changeinfo_20.xml Entry
    /// </summary>
    ChangeinfoChangeinfo20XML = 0x00001275,

    /// <summary>
    /// The changeinfo/changeinfo_21.xml Entry
    /// </summary>
    ChangeinfoChangeinfo21XML = 0x00001276,

    /// <summary>
    /// The changeinfo/changeinfo_22.xml Entry
    /// </summary>
    ChangeinfoChangeinfo22XML = 0x00001277,

    /// <summary>
    /// The changeinfo/changeinfo_23.xml Entry
    /// </summary>
    ChangeinfoChangeinfo23XML = 0x00001278,

    /// <summary>
    /// The changeinfo/changeinfo_24.xml Entry
    /// </summary>
    ChangeinfoChangeinfo24XML = 0x00001279,

    /// <summary>
    /// The changeinfo/changeinfo_25.xml Entry
    /// </summary>
    ChangeinfoChangeinfo25XML = 0x0000127A,

    /// <summary>
    /// The changeinfo/changeinfo_26.xml Entry
    /// </summary>
    ChangeinfoChangeinfo26XML = 0x0000127B,

    /// <summary>
    /// The changeinfo/changeinfo_27.xml Entry
    /// </summary>
    ChangeinfoChangeinfo27XML = 0x0000127C,

    /// <summary>
    /// The changeinfo/changeinfo_28.xml Entry
    /// </summary>
    ChangeinfoChangeinfo28XML = 0x0000127D,

    /// <summary>
    /// The changeinfo/changeinfo_29.xml Entry
    /// </summary>
    ChangeinfoChangeinfo29XML = 0x0000127E,

    /// <summary>
    /// The changeinfo/changeinfo_30.xml Entry
    /// </summary>
    ChangeinfoChangeinfo30XML = 0x0000127F,

    /// <summary>
    /// The icon0.dds Entry
    /// </summary>
    [Description("icon0.dds")]
    Icon0DDS = 0x00001280,

    /// <summary>
    /// The icon0_00.dds Entry
    /// </summary>
    Icon000DDS = 0x00001281,

    /// <summary>
    /// The icon0_01.dds Entry
    /// </summary>
    Icon001DDS = 0x00001282,

    /// <summary>
    /// The icon0_02.dds Entry
    /// </summary>
    Icon002DDS = 0x00001283,

    /// <summary>
    /// The icon0_03.dds Entry
    /// </summary>
    Icon003DDS = 0x00001284,

    /// <summary>
    /// The icon0_04.dds Entry
    /// </summary>
    Icon004DDS = 0x00001285,

    /// <summary>
    /// The icon0_05.dds Entry
    /// </summary>
    Icon005DDS = 0x00001286,

    /// <summary>
    /// The icon0_06.dds Entry
    /// </summary>
    Icon006DDS = 0x00001287,

    /// <summary>
    /// The icon0_07.dds Entry
    /// </summary>
    Icon007DDS = 0x00001288,

    /// <summary>
    /// The icon0_08.dds Entry
    /// </summary>
    Icon008DDS = 0x00001289,

    /// <summary>
    /// The icon0_09.dds Entry
    /// </summary>
    Icon009DDS = 0x0000128A,

    /// <summary>
    /// The icon0_10.dds Entry
    /// </summary>
    Icon010DDS = 0x0000128B,

    /// <summary>
    /// The icon0_11.dds Entry
    /// </summary>
    Icon011DDS = 0x0000128C,

    /// <summary>
    /// The icon0_12.dds Entry
    /// </summary>
    Icon012DDS = 0x0000128D,

    /// <summary>
    /// The icon0_13.dds Entry
    /// </summary>
    Icon013DDS = 0x0000128E,

    /// <summary>
    /// The icon0_14.dds Entry
    /// </summary>
    Icon014DDS = 0x0000128F,

    /// <summary>
    /// The icon0_15.dds Entry
    /// </summary>
    Icon015DDS = 0x00001290,

    /// <summary>
    /// The icon0_16.dds Entry
    /// </summary>
    Icon016DDS = 0x00001291,

    /// <summary>
    /// The icon0_17.dds Entry
    /// </summary>
    Icon017DDS = 0x00001292,

    /// <summary>
    /// The icon0_18.dds Entry
    /// </summary>
    Icon018DDS = 0x00001293,

    /// <summary>
    /// The icon0_19.dds Entry
    /// </summary>
    Icon019DDS = 0x00001294,

    /// <summary>
    /// The icon0_20.dds Entry
    /// </summary>
    Icon020DDS = 0x00001295,

    /// <summary>
    /// The icon0_21.dds Entry
    /// </summary>
    Icon021DDS = 0x00001296,

    /// <summary>
    /// The icon0_22.dds Entry
    /// </summary>
    Icon022DDS = 0x00001297,

    /// <summary>
    /// The icon0_23.dds Entry
    /// </summary>
    Icon023DDS = 0x00001298,

    /// <summary>
    /// The icon0_24.dds Entry
    /// </summary>
    Icon024DDS = 0x00001299,

    /// <summary>
    /// The icon0_25.dds Entry
    /// </summary>
    Icon025DDS = 0x0000129A,

    /// <summary>
    /// The icon0_26.dds Entry
    /// </summary>
    Icon026DDS = 0x0000129B,

    /// <summary>
    /// The icon0_27.dds Entry
    /// </summary>
    Icon027DDS = 0x0000129C,

    /// <summary>
    /// The icon0_28.dds Entry
    /// </summary>
    Icon028DDS = 0x0000129D,

    /// <summary>
    /// The icon0_29.dds Entry
    /// </summary>
    Icon029DDS = 0x0000129E,

    /// <summary>
    /// The icon0_30.dds Entry
    /// </summary>
    Icon030DDS = 0x0000129F,

    /// <summary>
    /// The pic0.dds Entry
    /// </summary>
    [Description("pic0.dds")]
    Pic0DDS = 0x000012A0,

    /// <summary>
    /// The pic1.dds Entry
    /// </summary>
    [Description("pic1.dds")]
    Pic1DDS = 0x000012C0,

    /// <summary>
    /// The pic1_00.dds Entry
    /// </summary>
    Pic100DDS = 0x000012C1,

    /// <summary>
    /// The pic1_01.dds Entry
    /// </summary>
    Pic101DDS = 0x000012C2,

    /// <summary>
    /// The pic1_02.dds Entry
    /// </summary>
    Pic102DDS = 0x000012C3,

    /// <summary>
    /// The pic1_03.dds Entry
    /// </summary>
    Pic103DDS = 0x000012C4,

    /// <summary>
    /// The pic1_04.dds Entry
    /// </summary>
    Pic104DDS = 0x000012C5,

    /// <summary>
    /// The pic1_05.dds Entry
    /// </summary>
    Pic105DDS = 0x000012C6,

    /// <summary>
    /// The pic1_06.dds Entry
    /// </summary>
    Pic106DDS = 0x000012C7,

    /// <summary>
    /// The pic1_07.dds Entry
    /// </summary>
    Pic107DDS = 0x000012C8,

    /// <summary>
    /// The pic1_08.dds Entry
    /// </summary>
    Pic108DDS = 0x000012C9,

    /// <summary>
    /// The pic1_09.dds Entry
    /// </summary>
    Pic109DDS = 0x000012CA,

    /// <summary>
    /// The pic1_10.dds Entry
    /// </summary>
    Pic110DDS = 0x000012CB,

    /// <summary>
    /// The pic1_11.dds Entry
    /// </summary>
    Pic111DDS = 0x000012CC,

    /// <summary>
    /// The pic1_12.dds Entry
    /// </summary>
    Pic112DDS = 0x000012CD,

    /// <summary>
    /// The pic1_13.dds Entry
    /// </summary>
    Pic113DDS = 0x000012CE,

    /// <summary>
    /// The pic1_14.dds Entry
    /// </summary>
    Pic114DDS = 0x000012CF,

    /// <summary>
    /// The pic1_15.dds Entry
    /// </summary>
    Pic115DDS = 0x000012D0,

    /// <summary>
    /// The pic1_16.dds Entry
    /// </summary>
    Pic116DDS = 0x000012D1,

    /// <summary>
    /// The pic1_17.dds Entry
    /// </summary>
    Pic117DDS = 0x000012D2,

    /// <summary>
    /// The pic1_18.dds Entry
    /// </summary>
    Pic118DDS = 0x000012D3,

    /// <summary>
    /// The pic1_19.dds Entry
    /// </summary>
    Pic119DDS = 0x000012D4,

    /// <summary>
    /// The pic1_20.dds Entry
    /// </summary>
    Pic120DDS = 0x000012D5,

    /// <summary>
    /// The pic1_21.dds Entry
    /// </summary>
    Pic121DDS = 0x000012D6,

    /// <summary>
    /// The pic1_22.dds Entry
    /// </summary>
    Pic122DDS = 0x000012D7,

    /// <summary>
    /// The pic1_23.dds Entry
    /// </summary>
    Pic123DDS = 0x000012D8,

    /// <summary>
    /// The pic1_24.dds Entry
    /// </summary>
    Pic124DDS = 0x000012D9,

    /// <summary>
    /// The pic1_25.dds Entry
    /// </summary>
    Pic125DDS = 0x000012DA,

    /// <summary>
    /// The pic1_26.dds Entry
    /// </summary>
    Pic126DDS = 0x000012DB,

    /// <summary>
    /// The pic1_27.dds Entry
    /// </summary>
    Pic127DDS = 0x000012DC,

    /// <summary>
    /// The pic1_28.dds Entry
    /// </summary>
    Pic128DDS = 0x000012DD,

    /// <summary>
    /// The pic1_29.dds Entry
    /// </summary>
    Pic129DDS = 0x000012DE,

    /// <summary>
    /// The pic1_30.dds Entry
    /// </summary>
    Pic130DDS = 0x000012DF,

    /// <summary>
    /// The trophy/trophy00.trp Entry
    /// </summary>
    TrophyTrophy00TRP = 0x00001400,

    /// <summary>
    /// The trophy/trophy01.trp Entry
    /// </summary>
    TrophyTrophy01TRP = 0x00001401,

    /// <summary>
    /// The trophy/trophy02.trp Entry
    /// </summary>
    TrophyTrophy02TRP = 0x00001402,

    /// <summary>
    /// The trophy/trophy03.trp Entry
    /// </summary>
    TrophyTrophy03TRP = 0x00001403,

    /// <summary>
    /// The trophy/trophy04.trp Entry
    /// </summary>
    TrophyTrophy04TRP = 0x00001404,

    /// <summary>
    /// The trophy/trophy05.trp Entry
    /// </summary>
    TrophyTrophy05TRP = 0x00001405,

    /// <summary>
    /// The trophy/trophy06.trp Entry
    /// </summary>
    TrophyTrophy06TRP = 0x00001406,

    /// <summary>
    /// The trophy/trophy07.trp Entry
    /// </summary>
    TrophyTrophy07TRP = 0x00001407,

    /// <summary>
    /// The trophy/trophy08.trp Entry
    /// </summary>
    TrophyTrophy08TRP = 0x00001408,

    /// <summary>
    /// The trophy/trophy09.trp Entry
    /// </summary>
    TrophyTrophy09TRP = 0x00001409,

    /// <summary>
    /// The trophy/trophy10.trp Entry
    /// </summary>
    TrophyTrophy10TRP = 0x0000140A,

    /// <summary>
    /// The trophy/trophy11.trp Entry
    /// </summary>
    TrophyTrophy11TRP = 0x0000140B,

    /// <summary>
    /// The trophy/trophy12.trp Entry
    /// </summary>
    TrophyTrophy12TRP = 0x0000140C,

    /// <summary>
    /// The trophy/trophy13.trp Entry
    /// </summary>
    TrophyTrophy13TRP = 0x0000140D,

    /// <summary>
    /// The trophy/trophy14.trp Entry
    /// </summary>
    TrophyTrophy14TRP = 0x0000140E,

    /// <summary>
    /// The trophy/trophy15.trp Entry
    /// </summary>
    TrophyTrophy15TRP = 0x0000140F,

    /// <summary>
    /// The trophy/trophy16.trp Entry
    /// </summary>
    TrophyTrophy16TRP = 0x00001410,

    /// <summary>
    /// The trophy/trophy17.trp Entry
    /// </summary>
    TrophyTrophy17TRP = 0x00001411,

    /// <summary>
    /// The trophy/trophy18.trp Entry
    /// </summary>
    TrophyTrophy18TRP = 0x00001412,

    /// <summary>
    /// The trophy/trophy19.trp Entry
    /// </summary>
    TrophyTrophy19TRP = 0x00001413,

    /// <summary>
    /// The trophy/trophy20.trp Entry
    /// </summary>
    TrophyTrophy20TRP = 0x00001414,

    /// <summary>
    /// The trophy/trophy21.trp Entry
    /// </summary>
    TrophyTrophy21TRP = 0x00001415,

    /// <summary>
    /// The trophy/trophy22.trp Entry
    /// </summary>
    TrophyTrophy22TRP = 0x00001416,

    /// <summary>
    /// The trophy/trophy23.trp Entry
    /// </summary>
    TrophyTrophy23TRP = 0x00001417,

    /// <summary>
    /// The trophy/trophy24.trp Entry
    /// </summary>
    TrophyTrophy24TRP = 0x00001418,

    /// <summary>
    /// The trophy/trophy25.trp Entry
    /// </summary>
    TrophyTrophy25TRP = 0x00001419,

    /// <summary>
    /// The trophy/trophy26.trp Entry
    /// </summary>
    TrophyTrophy26TRP = 0x0000141A,

    /// <summary>
    /// The trophy/trophy27.trp Entry
    /// </summary>
    TrophyTrophy27TRP = 0x0000141B,

    /// <summary>
    /// The trophy/trophy28.trp Entry
    /// </summary>
    TrophyTrophy28TRP = 0x0000141C,

    /// <summary>
    /// The trophy/trophy29.trp Entry
    /// </summary>
    TrophyTrophy29TRP = 0x0000141D,

    /// <summary>
    /// The trophy/trophy30.trp Entry
    /// </summary>
    TrophyTrophy30TRP = 0x0000141E,

    /// <summary>
    /// The trophy/trophy31.trp Entry
    /// </summary>
    TrophyTrophy31TRP = 0x0000141F,

    /// <summary>
    /// The trophy/trophy32.trp Entry
    /// </summary>
    TrophyTrophy32TRP = 0x00001420,

    /// <summary>
    /// The trophy/trophy33.trp Entry
    /// </summary>
    TrophyTrophy33TRP = 0x00001421,

    /// <summary>
    /// The trophy/trophy34.trp Entry
    /// </summary>
    TrophyTrophy34TRP = 0x00001422,

    /// <summary>
    /// The trophy/trophy35.trp Entry
    /// </summary>
    TrophyTrophy35TRP = 0x00001423,

    /// <summary>
    /// The trophy/trophy36.trp Entry
    /// </summary>
    TrophyTrophy36TRP = 0x00001424,

    /// <summary>
    /// The trophy/trophy37.trp Entry
    /// </summary>
    TrophyTrophy37TRP = 0x00001425,

    /// <summary>
    /// The trophy/trophy38.trp Entry
    /// </summary>
    TrophyTrophy38TRP = 0x00001426,

    /// <summary>
    /// The trophy/trophy39.trp Entry
    /// </summary>
    TrophyTrophy39TRP = 0x00001427,

    /// <summary>
    /// The trophy/trophy40.trp Entry
    /// </summary>
    TrophyTrophy40TRP = 0x00001428,

    /// <summary>
    /// The trophy/trophy41.trp Entry
    /// </summary>
    TrophyTrophy41TRP = 0x00001429,

    /// <summary>
    /// The trophy/trophy42.trp Entry
    /// </summary>
    TrophyTrophy42TRP = 0x0000142A,

    /// <summary>
    /// The trophy/trophy43.trp Entry
    /// </summary>
    TrophyTrophy43TRP = 0x0000142B,

    /// <summary>
    /// The trophy/trophy44.trp Entry
    /// </summary>
    TrophyTrophy44TRP = 0x0000142C,

    /// <summary>
    /// The trophy/trophy45.trp Entry
    /// </summary>
    TrophyTrophy45TRP = 0x0000142D,

    /// <summary>
    /// The trophy/trophy46.trp Entry
    /// </summary>
    TrophyTrophy46TRP = 0x0000142E,

    /// <summary>
    /// The trophy/trophy47.trp Entry
    /// </summary>
    TrophyTrophy47TRP = 0x0000142F,

    /// <summary>
    /// The trophy/trophy48.trp Entry
    /// </summary>
    TrophyTrophy48TRP = 0x00001430,

    /// <summary>
    /// The trophy/trophy49.trp Entry
    /// </summary>
    TrophyTrophy49TRP = 0x00001431,

    /// <summary>
    /// The trophy/trophy50.trp Entry
    /// </summary>
    TrophyTrophy50TRP = 0x00001432,

    /// <summary>
    /// The trophy/trophy51.trp Entry
    /// </summary>
    TrophyTrophy51TRP = 0x00001433,

    /// <summary>
    /// The trophy/trophy52.trp Entry
    /// </summary>
    TrophyTrophy52TRP = 0x00001434,

    /// <summary>
    /// The trophy/trophy53.trp Entry
    /// </summary>
    TrophyTrophy53TRP = 0x00001435,

    /// <summary>
    /// The trophy/trophy54.trp Entry
    /// </summary>
    TrophyTrophy54TRP = 0x00001436,

    /// <summary>
    /// The trophy/trophy55.trp Entry
    /// </summary>
    TrophyTrophy55TRP = 0x00001437,

    /// <summary>
    /// The trophy/trophy56.trp Entry
    /// </summary>
    TrophyTrophy56TRP = 0x00001438,

    /// <summary>
    /// The trophy/trophy57.trp Entry
    /// </summary>
    TrophyTrophy57TRP = 0x00001439,

    /// <summary>
    /// The trophy/trophy58.trp Entry
    /// </summary>
    TrophyTrophy58TRP = 0x0000143A,

    /// <summary>
    /// The trophy/trophy59.trp Entry
    /// </summary>
    TrophyTrophy59TRP = 0x0000143B,

    /// <summary>
    /// The trophy/trophy60.trp Entry
    /// </summary>
    TrophyTrophy60TRP = 0x0000143C,

    /// <summary>
    /// The trophy/trophy61.trp Entry
    /// </summary>
    TrophyTrophy61TRP = 0x0000143D,

    /// <summary>
    /// The trophy/trophy62.trp Entry
    /// </summary>
    TrophyTrophy62TRP = 0x0000143E,

    /// <summary>
    /// The trophy/trophy63.trp Entry
    /// </summary>
    TrophyTrophy63TRP = 0x0000143F,

    /// <summary>
    /// The trophy/trophy64.trp Entry
    /// </summary>
    TrophyTrophy64TRP = 0x00001440,

    /// <summary>
    /// The trophy/trophy65.trp Entry
    /// </summary>
    TrophyTrophy65TRP = 0x00001441,

    /// <summary>
    /// The trophy/trophy66.trp Entry
    /// </summary>
    TrophyTrophy66TRP = 0x00001442,

    /// <summary>
    /// The trophy/trophy67.trp Entry
    /// </summary>
    TrophyTrophy67TRP = 0x00001443,

    /// <summary>
    /// The trophy/trophy68.trp Entry
    /// </summary>
    TrophyTrophy68TRP = 0x00001444,

    /// <summary>
    /// The trophy/trophy69.trp Entry
    /// </summary>
    TrophyTrophy69TRP = 0x00001445,

    /// <summary>
    /// The trophy/trophy70.trp Entry
    /// </summary>
    TrophyTrophy70TRP = 0x00001446,

    /// <summary>
    /// The trophy/trophy71.trp Entry
    /// </summary>
    TrophyTrophy71TRP = 0x00001447,

    /// <summary>
    /// The trophy/trophy72.trp Entry
    /// </summary>
    TrophyTrophy72TRP = 0x00001448,

    /// <summary>
    /// The trophy/trophy73.trp Entry
    /// </summary>
    TrophyTrophy73TRP = 0x00001449,

    /// <summary>
    /// The trophy/trophy74.trp Entry
    /// </summary>
    TrophyTrophy74TRP = 0x0000144A,

    /// <summary>
    /// The trophy/trophy75.trp Entry
    /// </summary>
    TrophyTrophy75TRP = 0x0000144B,

    /// <summary>
    /// The trophy/trophy76.trp Entry
    /// </summary>
    TrophyTrophy76TRP = 0x0000144C,

    /// <summary>
    /// The trophy/trophy77.trp Entry
    /// </summary>
    TrophyTrophy77TRP = 0x0000144D,

    /// <summary>
    /// The trophy/trophy78.trp Entry
    /// </summary>
    TrophyTrophy78TRP = 0x0000144E,

    /// <summary>
    /// The trophy/trophy79.trp Entry
    /// </summary>
    TrophyTrophy79TRP = 0x0000144F,

    /// <summary>
    /// The trophy/trophy80.trp Entry
    /// </summary>
    TrophyTrophy80TRP = 0x00001450,

    /// <summary>
    /// The trophy/trophy81.trp Entry
    /// </summary>
    TrophyTrophy81TRP = 0x00001451,

    /// <summary>
    /// The trophy/trophy82.trp Entry
    /// </summary>
    TrophyTrophy82TRP = 0x00001452,

    /// <summary>
    /// The trophy/trophy83.trp Entry
    /// </summary>
    TrophyTrophy83TRP = 0x00001453,

    /// <summary>
    /// The trophy/trophy84.trp Entry
    /// </summary>
    TrophyTrophy84TRP = 0x00001454,

    /// <summary>
    /// The trophy/trophy85.trp Entry
    /// </summary>
    TrophyTrophy85TRP = 0x00001455,

    /// <summary>
    /// The trophy/trophy86.trp Entry
    /// </summary>
    TrophyTrophy86TRP = 0x00001456,

    /// <summary>
    /// The trophy/trophy87.trp Entry
    /// </summary>
    TrophyTrophy87TRP = 0x00001457,

    /// <summary>
    /// The trophy/trophy88.trp Entry
    /// </summary>
    TrophyTrophy88TRP = 0x00001458,

    /// <summary>
    /// The trophy/trophy89.trp Entry
    /// </summary>
    TrophyTrophy89TRP = 0x00001459,

    /// <summary>
    /// The trophy/trophy90.trp Entry
    /// </summary>
    TrophyTrophy90TRP = 0x0000145A,

    /// <summary>
    /// The trophy/trophy91.trp Entry
    /// </summary>
    TrophyTrophy91TRP = 0x0000145B,

    /// <summary>
    /// The trophy/trophy92.trp Entry
    /// </summary>
    TrophyTrophy92TRP = 0x0000145C,

    /// <summary>
    /// The trophy/trophy93.trp Entry
    /// </summary>
    TrophyTrophy93TRP = 0x0000145D,

    /// <summary>
    /// The trophy/trophy94.trp Entry
    /// </summary>
    TrophyTrophy94TRP = 0x0000145E,

    /// <summary>
    /// The trophy/trophy95.trp Entry
    /// </summary>
    TrophyTrophy95TRP = 0x0000145F,

    /// <summary>
    /// The trophy/trophy96.trp Entry
    /// </summary>
    TrophyTrophy96TRP = 0x00001460,

    /// <summary>
    /// The trophy/trophy97.trp Entry
    /// </summary>
    TrophyTrophy97TRP = 0x00001461,

    /// <summary>
    /// The trophy/trophy98.trp Entry
    /// </summary>
    TrophyTrophy98TRP = 0x00001462,

    /// <summary>
    /// The trophy/trophy99.trp Entry
    /// </summary>
    TrophyTrophy99TRP = 0x00001463,

    /// <summary>
    /// The keymap_rp/01.png Entry
    /// </summary>
    KeymapRp001PNG = 0x00001600,

    /// <summary>
    /// The keymap_rp/02.png Entry
    /// </summary>
    KeymapRp002PNG = 0x00001601,

    /// <summary>
    /// The keymap_rp/03.png Entry
    /// </summary>
    KeymapRp003PNG = 0x00001602,

    /// <summary>
    /// The keymap_rp/04.png Entry
    /// </summary>
    KeymapRp004PNG = 0x00001603,

    /// <summary>
    /// The keymap_rp/05.png Entry
    /// </summary>
    KeymapRp005PNG = 0x00001604,

    /// <summary>
    /// The keymap_rp/06.png Entry
    /// </summary>
    KeymapRp006PNG = 0x00001605,

    /// <summary>
    /// The keymap_rp/07.png Entry
    /// </summary>
    KeymapRp007PNG = 0x00001606,

    /// <summary>
    /// The keymap_rp/08.png Entry
    /// </summary>
    KeymapRp008PNG = 0x00001607,

    /// <summary>
    /// The keymap_rp/09.png Entry
    /// </summary>
    KeymapRp009PNG = 0x00001608,

    /// <summary>
    /// The keymap_rp/10.png Entry
    /// </summary>
    KeymapRp010PNG = 0x00001609,

    /// <summary>
    /// The keymap_rp/00/01.png Entry
    /// </summary>
    KeymapRp00001PNG = 0x00001610,

    /// <summary>
    /// The keymap_rp/00/02.png Entry
    /// </summary>
    KeymapRp00002PNG = 0x00001611,

    /// <summary>
    /// The keymap_rp/00/03.png Entry
    /// </summary>
    KeymapRp00003PNG = 0x00001612,

    /// <summary>
    /// The keymap_rp/00/04.png Entry
    /// </summary>
    KeymapRp00004PNG = 0x00001613,

    /// <summary>
    /// The keymap_rp/00/05.png Entry
    /// </summary>
    KeymapRp00005PNG = 0x00001614,

    /// <summary>
    /// The keymap_rp/00/06.png Entry
    /// </summary>
    KeymapRp00006PNG = 0x00001615,

    /// <summary>
    /// The keymap_rp/00/07.png Entry
    /// </summary>
    KeymapRp00007PNG = 0x00001616,

    /// <summary>
    /// The keymap_rp/00/08.png Entry
    /// </summary>
    KeymapRp00008PNG = 0x00001617,

    /// <summary>
    /// The keymap_rp/00/09.png Entry
    /// </summary>
    KeymapRp00009PNG = 0x00001618,

    /// <summary>
    /// The keymap_rp/00/10.png Entry
    /// </summary>
    KeymapRp00010PNG = 0x00001619,

    /// <summary>
    /// The keymap_rp/01/01.png Entry
    /// </summary>
    KeymapRp01001PNG = 0x00001620,

    /// <summary>
    /// The keymap_rp/01/02.png Entry
    /// </summary>
    KeymapRp01002PNG = 0x00001621,

    /// <summary>
    /// The keymap_rp/01/03.png Entry
    /// </summary>
    KeymapRp01003PNG = 0x00001622,

    /// <summary>
    /// The keymap_rp/01/04.png Entry
    /// </summary>
    KeymapRp01004PNG = 0x00001623,

    /// <summary>
    /// The keymap_rp/01/05.png Entry
    /// </summary>
    KeymapRp01005PNG = 0x00001624,

    /// <summary>
    /// The keymap_rp/01/06.png Entry
    /// </summary>
    KeymapRp01006PNG = 0x00001625,

    /// <summary>
    /// The keymap_rp/01/07.png Entry
    /// </summary>
    KeymapRp01007PNG = 0x00001626,

    /// <summary>
    /// The keymap_rp/01/08.png Entry
    /// </summary>
    KeymapRp01008PNG = 0x00001627,

    /// <summary>
    /// The keymap_rp/01/09.png Entry
    /// </summary>
    KeymapRp01009PNG = 0x00001628,

    /// <summary>
    /// The keymap_rp/01/10.png Entry
    /// </summary>
    KeymapRp01010PNG = 0x00001629,

    /// <summary>
    /// The keymap_rp/02/01.png Entry
    /// </summary>
    KeymapRp02001PNG = 0x00001630,

    /// <summary>
    /// The keymap_rp/02/02.png Entry
    /// </summary>
    KeymapRp02002PNG = 0x00001631,

    /// <summary>
    /// The keymap_rp/02/03.png Entry
    /// </summary>
    KeymapRp02003PNG = 0x00001632,

    /// <summary>
    /// The keymap_rp/02/04.png Entry
    /// </summary>
    KeymapRp02004PNG = 0x00001633,

    /// <summary>
    /// The keymap_rp/02/05.png Entry
    /// </summary>
    KeymapRp02005PNG = 0x00001634,

    /// <summary>
    /// The keymap_rp/02/06.png Entry
    /// </summary>
    KeymapRp02006PNG = 0x00001635,

    /// <summary>
    /// The keymap_rp/02/07.png Entry
    /// </summary>
    KeymapRp02007PNG = 0x00001636,

    /// <summary>
    /// The keymap_rp/02/08.png Entry
    /// </summary>
    KeymapRp02008PNG = 0x00001637,

    /// <summary>
    /// The keymap_rp/02/09.png Entry
    /// </summary>
    KeymapRp02009PNG = 0x00001638,

    /// <summary>
    /// The keymap_rp/02/10.png Entry
    /// </summary>
    KeymapRp02010PNG = 0x00001639,

    /// <summary>
    /// The keymap_rp/03/01.png Entry
    /// </summary>
    KeymapRp03001PNG = 0x00001640,

    /// <summary>
    /// The keymap_rp/03/02.png Entry
    /// </summary>
    KeymapRp03002PNG = 0x00001641,

    /// <summary>
    /// The keymap_rp/03/03.png Entry
    /// </summary>
    KeymapRp03003PNG = 0x00001642,

    /// <summary>
    /// The keymap_rp/03/04.png Entry
    /// </summary>
    KeymapRp03004PNG = 0x00001643,

    /// <summary>
    /// The keymap_rp/03/05.png Entry
    /// </summary>
    KeymapRp03005PNG = 0x00001644,

    /// <summary>
    /// The keymap_rp/03/06.png Entry
    /// </summary>
    KeymapRp03006PNG = 0x00001645,

    /// <summary>
    /// The keymap_rp/03/07.png Entry
    /// </summary>
    KeymapRp03007PNG = 0x00001646,

    /// <summary>
    /// The keymap_rp/03/08.png Entry
    /// </summary>
    KeymapRp03008PNG = 0x00001647,

    /// <summary>
    /// The keymap_rp/03/09.png Entry
    /// </summary>
    KeymapRp03009PNG = 0x00001648,

    /// <summary>
    /// The keymap_rp/03/10.png Entry
    /// </summary>
    KeymapRp03010PNG = 0x00001649,

    /// <summary>
    /// The keymap_rp/04/01.png Entry
    /// </summary>
    KeymapRp04001PNG = 0x00001650,

    /// <summary>
    /// The keymap_rp/04/02.png Entry
    /// </summary>
    KeymapRp04002PNG = 0x00001651,

    /// <summary>
    /// The keymap_rp/04/03.png Entry
    /// </summary>
    KeymapRp04003PNG = 0x00001652,

    /// <summary>
    /// The keymap_rp/04/04.png Entry
    /// </summary>
    KeymapRp04004PNG = 0x00001653,

    /// <summary>
    /// The keymap_rp/04/05.png Entry
    /// </summary>
    KeymapRp04005PNG = 0x00001654,

    /// <summary>
    /// The keymap_rp/04/06.png Entry
    /// </summary>
    KeymapRp04006PNG = 0x00001655,

    /// <summary>
    /// The keymap_rp/04/07.png Entry
    /// </summary>
    KeymapRp04007PNG = 0x00001656,

    /// <summary>
    /// The keymap_rp/04/08.png Entry
    /// </summary>
    KeymapRp04008PNG = 0x00001657,

    /// <summary>
    /// The keymap_rp/04/09.png Entry
    /// </summary>
    KeymapRp04009PNG = 0x00001658,

    /// <summary>
    /// The keymap_rp/04/10.png Entry
    /// </summary>
    KeymapRp04010PNG = 0x00001659,

    /// <summary>
    /// The keymap_rp/05/01.png Entry
    /// </summary>
    KeymapRp05001PNG = 0x00001660,

    /// <summary>
    /// The keymap_rp/05/02.png Entry
    /// </summary>
    KeymapRp05002PNG = 0x00001661,

    /// <summary>
    /// The keymap_rp/05/03.png Entry
    /// </summary>
    KeymapRp05003PNG = 0x00001662,

    /// <summary>
    /// The keymap_rp/05/04.png Entry
    /// </summary>
    KeymapRp05004PNG = 0x00001663,

    /// <summary>
    /// The keymap_rp/05/05.png Entry
    /// </summary>
    KeymapRp05005PNG = 0x00001664,

    /// <summary>
    /// The keymap_rp/05/06.png Entry
    /// </summary>
    KeymapRp05006PNG = 0x00001665,

    /// <summary>
    /// The keymap_rp/05/07.png Entry
    /// </summary>
    KeymapRp05007PNG = 0x00001666,

    /// <summary>
    /// The keymap_rp/05/08.png Entry
    /// </summary>
    KeymapRp05008PNG = 0x00001667,

    /// <summary>
    /// The keymap_rp/05/09.png Entry
    /// </summary>
    KeymapRp05009PNG = 0x00001668,

    /// <summary>
    /// The keymap_rp/05/10.png Entry
    /// </summary>
    KeymapRp05010PNG = 0x00001669,

    /// <summary>
    /// The keymap_rp/06/01.png Entry
    /// </summary>
    KeymapRp06001PNG = 0x00001670,

    /// <summary>
    /// The keymap_rp/06/02.png Entry
    /// </summary>
    KeymapRp06002PNG = 0x00001671,

    /// <summary>
    /// The keymap_rp/06/03.png Entry
    /// </summary>
    KeymapRp06003PNG = 0x00001672,

    /// <summary>
    /// The keymap_rp/06/04.png Entry
    /// </summary>
    KeymapRp06004PNG = 0x00001673,

    /// <summary>
    /// The keymap_rp/06/05.png Entry
    /// </summary>
    KeymapRp06005PNG = 0x00001674,

    /// <summary>
    /// The keymap_rp/06/06.png Entry
    /// </summary>
    KeymapRp06006PNG = 0x00001675,

    /// <summary>
    /// The keymap_rp/06/07.png Entry
    /// </summary>
    KeymapRp06007PNG = 0x00001676,

    /// <summary>
    /// The keymap_rp/06/08.png Entry
    /// </summary>
    KeymapRp06008PNG = 0x00001677,

    /// <summary>
    /// The keymap_rp/06/09.png Entry
    /// </summary>
    KeymapRp06009PNG = 0x00001678,

    /// <summary>
    /// The keymap_rp/06/10.png Entry
    /// </summary>
    KeymapRp06010PNG = 0x00001679,

    /// <summary>
    /// The keymap_rp/07/01.png Entry
    /// </summary>
    KeymapRp07001PNG = 0x00001680,

    /// <summary>
    /// The keymap_rp/07/02.png Entry
    /// </summary>
    KeymapRp07002PNG = 0x00001681,

    /// <summary>
    /// The keymap_rp/07/03.png Entry
    /// </summary>
    KeymapRp07003PNG = 0x00001682,

    /// <summary>
    /// The keymap_rp/07/04.png Entry
    /// </summary>
    KeymapRp07004PNG = 0x00001683,

    /// <summary>
    /// The keymap_rp/07/05.png Entry
    /// </summary>
    KeymapRp07005PNG = 0x00001684,

    /// <summary>
    /// The keymap_rp/07/06.png Entry
    /// </summary>
    KeymapRp07006PNG = 0x00001685,

    /// <summary>
    /// The keymap_rp/07/07.png Entry
    /// </summary>
    KeymapRp07007PNG = 0x00001686,

    /// <summary>
    /// The keymap_rp/07/08.png Entry
    /// </summary>
    KeymapRp07008PNG = 0x00001687,

    /// <summary>
    /// The keymap_rp/07/09.png Entry
    /// </summary>
    KeymapRp07009PNG = 0x00001688,

    /// <summary>
    /// The keymap_rp/07/10.png Entry
    /// </summary>
    KeymapRp07010PNG = 0x00001689,

    /// <summary>
    /// The keymap_rp/08/01.png Entry
    /// </summary>
    KeymapRp08001PNG = 0x00001690,

    /// <summary>
    /// The keymap_rp/08/02.png Entry
    /// </summary>
    KeymapRp08002PNG = 0x00001691,

    /// <summary>
    /// The keymap_rp/08/03.png Entry
    /// </summary>
    KeymapRp08003PNG = 0x00001692,

    /// <summary>
    /// The keymap_rp/08/04.png Entry
    /// </summary>
    KeymapRp08004PNG = 0x00001693,

    /// <summary>
    /// The keymap_rp/08/05.png Entry
    /// </summary>
    KeymapRp08005PNG = 0x00001694,

    /// <summary>
    /// The keymap_rp/08/06.png Entry
    /// </summary>
    KeymapRp08006PNG = 0x00001695,

    /// <summary>
    /// The keymap_rp/08/07.png Entry
    /// </summary>
    KeymapRp08007PNG = 0x00001696,

    /// <summary>
    /// The keymap_rp/08/08.png Entry
    /// </summary>
    KeymapRp08008PNG = 0x00001697,

    /// <summary>
    /// The keymap_rp/08/09.png Entry
    /// </summary>
    KeymapRp08009PNG = 0x00001698,

    /// <summary>
    /// The keymap_rp/08/10.png Entry
    /// </summary>
    KeymapRp08010PNG = 0x00001699,

    /// <summary>
    /// The keymap_rp/09/01.png Entry
    /// </summary>
    KeymapRp09001PNG = 0x000016A0,

    /// <summary>
    /// The keymap_rp/09/02.png Entry
    /// </summary>
    KeymapRp09002PNG = 0x000016A1,

    /// <summary>
    /// The keymap_rp/09/03.png Entry
    /// </summary>
    KeymapRp09003PNG = 0x000016A2,

    /// <summary>
    /// The keymap_rp/09/04.png Entry
    /// </summary>
    KeymapRp09004PNG = 0x000016A3,

    /// <summary>
    /// The keymap_rp/09/05.png Entry
    /// </summary>
    KeymapRp09005PNG = 0x000016A4,

    /// <summary>
    /// The keymap_rp/09/06.png Entry
    /// </summary>
    KeymapRp09006PNG = 0x000016A5,

    /// <summary>
    /// The keymap_rp/09/07.png Entry
    /// </summary>
    KeymapRp09007PNG = 0x000016A6,

    /// <summary>
    /// The keymap_rp/09/08.png Entry
    /// </summary>
    KeymapRp09008PNG = 0x000016A7,

    /// <summary>
    /// The keymap_rp/09/09.png Entry
    /// </summary>
    KeymapRp09009PNG = 0x000016A8,

    /// <summary>
    /// The keymap_rp/09/10.png Entry
    /// </summary>
    KeymapRp09010PNG = 0x000016A9,

    /// <summary>
    /// The keymap_rp/10/01.png Entry
    /// </summary>
    KeymapRp10001PNG = 0x000016B0,

    /// <summary>
    /// The keymap_rp/10/02.png Entry
    /// </summary>
    KeymapRp10002PNG = 0x000016B1,

    /// <summary>
    /// The keymap_rp/10/03.png Entry
    /// </summary>
    KeymapRp10003PNG = 0x000016B2,

    /// <summary>
    /// The keymap_rp/10/04.png Entry
    /// </summary>
    KeymapRp10004PNG = 0x000016B3,

    /// <summary>
    /// The keymap_rp/10/05.png Entry
    /// </summary>
    KeymapRp10005PNG = 0x000016B4,

    /// <summary>
    /// The keymap_rp/10/06.png Entry
    /// </summary>
    KeymapRp10006PNG = 0x000016B5,

    /// <summary>
    /// The keymap_rp/10/07.png Entry
    /// </summary>
    KeymapRp10007PNG = 0x000016B6,

    /// <summary>
    /// The keymap_rp/10/08.png Entry
    /// </summary>
    KeymapRp10008PNG = 0x000016B7,

    /// <summary>
    /// The keymap_rp/10/09.png Entry
    /// </summary>
    KeymapRp10009PNG = 0x000016B8,

    /// <summary>
    /// The keymap_rp/10/10.png Entry
    /// </summary>
    KeymapRp10010PNG = 0x000016B9,

    /// <summary>
    /// The keymap_rp/11/01.png Entry
    /// </summary>
    KeymapRp11001PNG = 0x000016C0,

    /// <summary>
    /// The keymap_rp/11/02.png Entry
    /// </summary>
    KeymapRp11002PNG = 0x000016C1,

    /// <summary>
    /// The keymap_rp/11/03.png Entry
    /// </summary>
    KeymapRp11003PNG = 0x000016C2,

    /// <summary>
    /// The keymap_rp/11/04.png Entry
    /// </summary>
    KeymapRp11004PNG = 0x000016C3,

    /// <summary>
    /// The keymap_rp/11/05.png Entry
    /// </summary>
    KeymapRp11005PNG = 0x000016C4,

    /// <summary>
    /// The keymap_rp/11/06.png Entry
    /// </summary>
    KeymapRp11006PNG = 0x000016C5,

    /// <summary>
    /// The keymap_rp/11/07.png Entry
    /// </summary>
    KeymapRp11007PNG = 0x000016C6,

    /// <summary>
    /// The keymap_rp/11/08.png Entry
    /// </summary>
    KeymapRp11008PNG = 0x000016C7,

    /// <summary>
    /// The keymap_rp/11/09.png Entry
    /// </summary>
    KeymapRp11009PNG = 0x000016C8,

    /// <summary>
    /// The keymap_rp/11/10.png Entry
    /// </summary>
    KeymapRp11010PNG = 0x000016C9,

    /// <summary>
    /// The keymap_rp/12/01.png Entry
    /// </summary>
    KeymapRp12001PNG = 0x000016D0,

    /// <summary>
    /// The keymap_rp/12/02.png Entry
    /// </summary>
    KeymapRp12002PNG = 0x000016D1,

    /// <summary>
    /// The keymap_rp/12/03.png Entry
    /// </summary>
    KeymapRp12003PNG = 0x000016D2,

    /// <summary>
    /// The keymap_rp/12/04.png Entry
    /// </summary>
    KeymapRp12004PNG = 0x000016D3,

    /// <summary>
    /// The keymap_rp/12/05.png Entry
    /// </summary>
    KeymapRp12005PNG = 0x000016D4,

    /// <summary>
    /// The keymap_rp/12/06.png Entry
    /// </summary>
    KeymapRp12006PNG = 0x000016D5,

    /// <summary>
    /// The keymap_rp/12/07.png Entry
    /// </summary>
    KeymapRp12007PNG = 0x000016D6,

    /// <summary>
    /// The keymap_rp/12/08.png Entry
    /// </summary>
    KeymapRp12008PNG = 0x000016D7,

    /// <summary>
    /// The keymap_rp/12/09.png Entry
    /// </summary>
    KeymapRp12009PNG = 0x000016D8,

    /// <summary>
    /// The keymap_rp/12/10.png Entry
    /// </summary>
    KeymapRp12010PNG = 0x000016D9,

    /// <summary>
    /// The keymap_rp/13/01.png Entry
    /// </summary>
    KeymapRp13001PNG = 0x000016E0,

    /// <summary>
    /// The keymap_rp/13/02.png Entry
    /// </summary>
    KeymapRp13002PNG = 0x000016E1,

    /// <summary>
    /// The keymap_rp/13/03.png Entry
    /// </summary>
    KeymapRp13003PNG = 0x000016E2,

    /// <summary>
    /// The keymap_rp/13/04.png Entry
    /// </summary>
    KeymapRp13004PNG = 0x000016E3,

    /// <summary>
    /// The keymap_rp/13/05.png Entry
    /// </summary>
    KeymapRp13005PNG = 0x000016E4,

    /// <summary>
    /// The keymap_rp/13/06.png Entry
    /// </summary>
    KeymapRp13006PNG = 0x000016E5,

    /// <summary>
    /// The keymap_rp/13/07.png Entry
    /// </summary>
    KeymapRp13007PNG = 0x000016E6,

    /// <summary>
    /// The keymap_rp/13/08.png Entry
    /// </summary>
    KeymapRp13008PNG = 0x000016E7,

    /// <summary>
    /// The keymap_rp/13/09.png Entry
    /// </summary>
    KeymapRp13009PNG = 0x000016E8,

    /// <summary>
    /// The keymap_rp/13/10.png Entry
    /// </summary>
    KeymapRp13010PNG = 0x000016E9,

    /// <summary>
    /// The keymap_rp/14/01.png Entry
    /// </summary>
    KeymapRp14001PNG = 0x000016F0,

    /// <summary>
    /// The keymap_rp/14/02.png Entry
    /// </summary>
    KeymapRp14002PNG = 0x000016F1,

    /// <summary>
    /// The keymap_rp/14/03.png Entry
    /// </summary>
    KeymapRp14003PNG = 0x000016F2,

    /// <summary>
    /// The keymap_rp/14/04.png Entry
    /// </summary>
    KeymapRp14004PNG = 0x000016F3,

    /// <summary>
    /// The keymap_rp/14/05.png Entry
    /// </summary>
    KeymapRp14005PNG = 0x000016F4,

    /// <summary>
    /// The keymap_rp/14/06.png Entry
    /// </summary>
    KeymapRp14006PNG = 0x000016F5,

    /// <summary>
    /// The keymap_rp/14/07.png Entry
    /// </summary>
    KeymapRp14007PNG = 0x000016F6,

    /// <summary>
    /// The keymap_rp/14/08.png Entry
    /// </summary>
    KeymapRp14008PNG = 0x000016F7,

    /// <summary>
    /// The keymap_rp/14/09.png Entry
    /// </summary>
    KeymapRp14009PNG = 0x000016F8,

    /// <summary>
    /// The keymap_rp/14/10.png Entry
    /// </summary>
    KeymapRp14010PNG = 0x000016F9,

    /// <summary>
    /// The keymap_rp/15/01.png Entry
    /// </summary>
    KeymapRp15001PNG = 0x00001700,

    /// <summary>
    /// The keymap_rp/15/02.png Entry
    /// </summary>
    KeymapRp15002PNG = 0x00001701,

    /// <summary>
    /// The keymap_rp/15/03.png Entry
    /// </summary>
    KeymapRp15003PNG = 0x00001702,

    /// <summary>
    /// The keymap_rp/15/04.png Entry
    /// </summary>
    KeymapRp15004PNG = 0x00001703,

    /// <summary>
    /// The keymap_rp/15/05.png Entry
    /// </summary>
    KeymapRp15005PNG = 0x00001704,

    /// <summary>
    /// The keymap_rp/15/06.png Entry
    /// </summary>
    KeymapRp15006PNG = 0x00001705,

    /// <summary>
    /// The keymap_rp/15/07.png Entry
    /// </summary>
    KeymapRp15007PNG = 0x00001706,

    /// <summary>
    /// The keymap_rp/15/08.png Entry
    /// </summary>
    KeymapRp15008PNG = 0x00001707,

    /// <summary>
    /// The keymap_rp/15/09.png Entry
    /// </summary>
    KeymapRp15009PNG = 0x00001708,

    /// <summary>
    /// The keymap_rp/15/10.png Entry
    /// </summary>
    KeymapRp15010PNG = 0x00001709,

    /// <summary>
    /// The keymap_rp/16/01.png Entry
    /// </summary>
    KeymapRp16001PNG = 0x00001710,

    /// <summary>
    /// The keymap_rp/16/02.png Entry
    /// </summary>
    KeymapRp16002PNG = 0x00001711,

    /// <summary>
    /// The keymap_rp/16/03.png Entry
    /// </summary>
    KeymapRp16003PNG = 0x00001712,

    /// <summary>
    /// The keymap_rp/16/04.png Entry
    /// </summary>
    KeymapRp16004PNG = 0x00001713,

    /// <summary>
    /// The keymap_rp/16/05.png Entry
    /// </summary>
    KeymapRp16005PNG = 0x00001714,

    /// <summary>
    /// The keymap_rp/16/06.png Entry
    /// </summary>
    KeymapRp16006PNG = 0x00001715,

    /// <summary>
    /// The keymap_rp/16/07.png Entry
    /// </summary>
    KeymapRp16007PNG = 0x00001716,

    /// <summary>
    /// The keymap_rp/16/08.png Entry
    /// </summary>
    KeymapRp16008PNG = 0x00001717,

    /// <summary>
    /// The keymap_rp/16/09.png Entry
    /// </summary>
    KeymapRp16009PNG = 0x00001718,

    /// <summary>
    /// The keymap_rp/16/10.png Entry
    /// </summary>
    KeymapRp16010PNG = 0x00001719,

    /// <summary>
    /// The keymap_rp/17/01.png Entry
    /// </summary>
    KeymapRp17001PNG = 0x00001720,

    /// <summary>
    /// The keymap_rp/17/02.png Entry
    /// </summary>
    KeymapRp17002PNG = 0x00001721,

    /// <summary>
    /// The keymap_rp/17/03.png Entry
    /// </summary>
    KeymapRp17003PNG = 0x00001722,

    /// <summary>
    /// The keymap_rp/17/04.png Entry
    /// </summary>
    KeymapRp17004PNG = 0x00001723,

    /// <summary>
    /// The keymap_rp/17/05.png Entry
    /// </summary>
    KeymapRp17005PNG = 0x00001724,

    /// <summary>
    /// The keymap_rp/17/06.png Entry
    /// </summary>
    KeymapRp17006PNG = 0x00001725,

    /// <summary>
    /// The keymap_rp/17/07.png Entry
    /// </summary>
    KeymapRp17007PNG = 0x00001726,

    /// <summary>
    /// The keymap_rp/17/08.png Entry
    /// </summary>
    KeymapRp17008PNG = 0x00001727,

    /// <summary>
    /// The keymap_rp/17/09.png Entry
    /// </summary>
    KeymapRp17009PNG = 0x00001728,

    /// <summary>
    /// The keymap_rp/17/10.png Entry
    /// </summary>
    KeymapRp17010PNG = 0x00001729,

    /// <summary>
    /// The keymap_rp/18/01.png Entry
    /// </summary>
    KeymapRp18001PNG = 0x00001730,

    /// <summary>
    /// The keymap_rp/18/02.png Entry
    /// </summary>
    KeymapRp18002PNG = 0x00001731,

    /// <summary>
    /// The keymap_rp/18/03.png Entry
    /// </summary>
    KeymapRp18003PNG = 0x00001732,

    /// <summary>
    /// The keymap_rp/18/04.png Entry
    /// </summary>
    KeymapRp18004PNG = 0x00001733,

    /// <summary>
    /// The keymap_rp/18/05.png Entry
    /// </summary>
    KeymapRp18005PNG = 0x00001734,

    /// <summary>
    /// The keymap_rp/18/06.png Entry
    /// </summary>
    KeymapRp18006PNG = 0x00001735,

    /// <summary>
    /// The keymap_rp/18/07.png Entry
    /// </summary>
    KeymapRp18007PNG = 0x00001736,

    /// <summary>
    /// The keymap_rp/18/08.png Entry
    /// </summary>
    KeymapRp18008PNG = 0x00001737,

    /// <summary>
    /// The keymap_rp/18/09.png Entry
    /// </summary>
    KeymapRp18009PNG = 0x00001738,

    /// <summary>
    /// The keymap_rp/18/10.png Entry
    /// </summary>
    KeymapRp18010PNG = 0x00001739,

    /// <summary>
    /// The keymap_rp/19/01.png Entry
    /// </summary>
    KeymapRp19001PNG = 0x00001740,

    /// <summary>
    /// The keymap_rp/19/02.png Entry
    /// </summary>
    KeymapRp19002PNG = 0x00001741,

    /// <summary>
    /// The keymap_rp/19/03.png Entry
    /// </summary>
    KeymapRp19003PNG = 0x00001742,

    /// <summary>
    /// The keymap_rp/19/04.png Entry
    /// </summary>
    KeymapRp19004PNG = 0x00001743,

    /// <summary>
    /// The keymap_rp/19/05.png Entry
    /// </summary>
    KeymapRp19005PNG = 0x00001744,

    /// <summary>
    /// The keymap_rp/19/06.png Entry
    /// </summary>
    KeymapRp19006PNG = 0x00001745,

    /// <summary>
    /// The keymap_rp/19/07.png Entry
    /// </summary>
    KeymapRp19007PNG = 0x00001746,

    /// <summary>
    /// The keymap_rp/19/08.png Entry
    /// </summary>
    KeymapRp19008PNG = 0x00001747,

    /// <summary>
    /// The keymap_rp/19/09.png Entry
    /// </summary>
    KeymapRp19009PNG = 0x00001748,

    /// <summary>
    /// The keymap_rp/19/10.png Entry
    /// </summary>
    KeymapRp19010PNG = 0x00001749,

    /// <summary>
    /// The keymap_rp/20/01.png Entry
    /// </summary>
    KeymapRp20001PNG = 0x00001750,

    /// <summary>
    /// The keymap_rp/20/02.png Entry
    /// </summary>
    KeymapRp20002PNG = 0x00001751,

    /// <summary>
    /// The keymap_rp/20/03.png Entry
    /// </summary>
    KeymapRp20003PNG = 0x00001752,

    /// <summary>
    /// The keymap_rp/20/04.png Entry
    /// </summary>
    KeymapRp20004PNG = 0x00001753,

    /// <summary>
    /// The keymap_rp/20/05.png Entry
    /// </summary>
    KeymapRp20005PNG = 0x00001754,

    /// <summary>
    /// The keymap_rp/20/06.png Entry
    /// </summary>
    KeymapRp20006PNG = 0x00001755,

    /// <summary>
    /// The keymap_rp/20/07.png Entry
    /// </summary>
    KeymapRp20007PNG = 0x00001756,

    /// <summary>
    /// The keymap_rp/20/08.png Entry
    /// </summary>
    KeymapRp20008PNG = 0x00001757,

    /// <summary>
    /// The keymap_rp/20/09.png Entry
    /// </summary>
    KeymapRp20009PNG = 0x00001758,

    /// <summary>
    /// The keymap_rp/20/10.png Entry
    /// </summary>
    KeymapRp20010PNG = 0x00001759,

    /// <summary>
    /// The keymap_rp/21/01.png Entry
    /// </summary>
    KeymapRp21001PNG = 0x00001760,

    /// <summary>
    /// The keymap_rp/21/02.png Entry
    /// </summary>
    KeymapRp21002PNG = 0x00001761,

    /// <summary>
    /// The keymap_rp/21/03.png Entry
    /// </summary>
    KeymapRp21003PNG = 0x00001762,

    /// <summary>
    /// The keymap_rp/21/04.png Entry
    /// </summary>
    KeymapRp21004PNG = 0x00001763,

    /// <summary>
    /// The keymap_rp/21/05.png Entry
    /// </summary>
    KeymapRp21005PNG = 0x00001764,

    /// <summary>
    /// The keymap_rp/21/06.png Entry
    /// </summary>
    KeymapRp21006PNG = 0x00001765,

    /// <summary>
    /// The keymap_rp/21/07.png Entry
    /// </summary>
    KeymapRp21007PNG = 0x00001766,

    /// <summary>
    /// The keymap_rp/21/08.png Entry
    /// </summary>
    KeymapRp21008PNG = 0x00001767,

    /// <summary>
    /// The keymap_rp/21/09.png Entry
    /// </summary>
    KeymapRp21009PNG = 0x00001768,

    /// <summary>
    /// The keymap_rp/21/10.png Entry
    /// </summary>
    KeymapRp21010PNG = 0x00001769,

    /// <summary>
    /// The keymap_rp/22/01.png Entry
    /// </summary>
    KeymapRp22001PNG = 0x00001770,

    /// <summary>
    /// The keymap_rp/22/02.png Entry
    /// </summary>
    KeymapRp22002PNG = 0x00001771,

    /// <summary>
    /// The keymap_rp/22/03.png Entry
    /// </summary>
    KeymapRp22003PNG = 0x00001772,

    /// <summary>
    /// The keymap_rp/22/04.png Entry
    /// </summary>
    KeymapRp22004PNG = 0x00001773,

    /// <summary>
    /// The keymap_rp/22/05.png Entry
    /// </summary>
    KeymapRp22005PNG = 0x00001774,

    /// <summary>
    /// The keymap_rp/22/06.png Entry
    /// </summary>
    KeymapRp22006PNG = 0x00001775,

    /// <summary>
    /// The keymap_rp/22/07.png Entry
    /// </summary>
    KeymapRp22007PNG = 0x00001776,

    /// <summary>
    /// The keymap_rp/22/08.png Entry
    /// </summary>
    KeymapRp22008PNG = 0x00001777,

    /// <summary>
    /// The keymap_rp/22/09.png Entry
    /// </summary>
    KeymapRp22009PNG = 0x00001778,

    /// <summary>
    /// The keymap_rp/22/10.png Entry
    /// </summary>
    KeymapRp22010PNG = 0x00001779,

    /// <summary>
    /// The keymap_rp/23/01.png Entry
    /// </summary>
    KeymapRp23001PNG = 0x00001780,

    /// <summary>
    /// The keymap_rp/23/02.png Entry
    /// </summary>
    KeymapRp23002PNG = 0x00001781,

    /// <summary>
    /// The keymap_rp/23/03.png Entry
    /// </summary>
    KeymapRp23003PNG = 0x00001782,

    /// <summary>
    /// The keymap_rp/23/04.png Entry
    /// </summary>
    KeymapRp23004PNG = 0x00001783,

    /// <summary>
    /// The keymap_rp/23/05.png Entry
    /// </summary>
    KeymapRp23005PNG = 0x00001784,

    /// <summary>
    /// The keymap_rp/23/06.png Entry
    /// </summary>
    KeymapRp23006PNG = 0x00001785,

    /// <summary>
    /// The keymap_rp/23/07.png Entry
    /// </summary>
    KeymapRp23007PNG = 0x00001786,

    /// <summary>
    /// The keymap_rp/23/08.png Entry
    /// </summary>
    KeymapRp23008PNG = 0x00001787,

    /// <summary>
    /// The keymap_rp/23/09.png Entry
    /// </summary>
    KeymapRp23009PNG = 0x00001788,

    /// <summary>
    /// The keymap_rp/23/10.png Entry
    /// </summary>
    KeymapRp23010PNG = 0x00001789,

    /// <summary>
    /// The keymap_rp/24/01.png Entry
    /// </summary>
    KeymapRp24001PNG = 0x00001790,

    /// <summary>
    /// The keymap_rp/24/02.png Entry
    /// </summary>
    KeymapRp24002PNG = 0x00001791,

    /// <summary>
    /// The keymap_rp/24/03.png Entry
    /// </summary>
    KeymapRp24003PNG = 0x00001792,

    /// <summary>
    /// The keymap_rp/24/04.png Entry
    /// </summary>
    KeymapRp24004PNG = 0x00001793,

    /// <summary>
    /// The keymap_rp/24/05.png Entry
    /// </summary>
    KeymapRp24005PNG = 0x00001794,

    /// <summary>
    /// The keymap_rp/24/06.png Entry
    /// </summary>
    KeymapRp24006PNG = 0x00001795,

    /// <summary>
    /// The keymap_rp/24/07.png Entry
    /// </summary>
    KeymapRp24007PNG = 0x00001796,

    /// <summary>
    /// The keymap_rp/24/08.png Entry
    /// </summary>
    KeymapRp24008PNG = 0x00001797,

    /// <summary>
    /// The keymap_rp/24/09.png Entry
    /// </summary>
    KeymapRp24009PNG = 0x00001798,

    /// <summary>
    /// The keymap_rp/24/10.png Entry
    /// </summary>
    KeymapRp24010PNG = 0x00001799,

    /// <summary>
    /// The keymap_rp/25/01.png Entry
    /// </summary>
    KeymapRp25001PNG = 0x000017A0,

    /// <summary>
    /// The keymap_rp/25/02.png Entry
    /// </summary>
    KeymapRp25002PNG = 0x000017A1,

    /// <summary>
    /// The keymap_rp/25/03.png Entry
    /// </summary>
    KeymapRp25003PNG = 0x000017A2,

    /// <summary>
    /// The keymap_rp/25/04.png Entry
    /// </summary>
    KeymapRp25004PNG = 0x000017A3,

    /// <summary>
    /// The keymap_rp/25/05.png Entry
    /// </summary>
    KeymapRp25005PNG = 0x000017A4,

    /// <summary>
    /// The keymap_rp/25/06.png Entry
    /// </summary>
    KeymapRp25006PNG = 0x000017A5,

    /// <summary>
    /// The keymap_rp/25/07.png Entry
    /// </summary>
    KeymapRp25007PNG = 0x000017A6,

    /// <summary>
    /// The keymap_rp/25/08.png Entry
    /// </summary>
    KeymapRp25008PNG = 0x000017A7,

    /// <summary>
    /// The keymap_rp/25/09.png Entry
    /// </summary>
    KeymapRp25009PNG = 0x000017A8,

    /// <summary>
    /// The keymap_rp/25/10.png Entry
    /// </summary>
    KeymapRp25010PNG = 0x000017A9,

    /// <summary>
    /// The keymap_rp/26/01.png Entry
    /// </summary>
    KeymapRp26001PNG = 0x000017B0,

    /// <summary>
    /// The keymap_rp/26/02.png Entry
    /// </summary>
    KeymapRp26002PNG = 0x000017B1,

    /// <summary>
    /// The keymap_rp/26/03.png Entry
    /// </summary>
    KeymapRp26003PNG = 0x000017B2,

    /// <summary>
    /// The keymap_rp/26/04.png Entry
    /// </summary>
    KeymapRp26004PNG = 0x000017B3,

    /// <summary>
    /// The keymap_rp/26/05.png Entry
    /// </summary>
    KeymapRp26005PNG = 0x000017B4,

    /// <summary>
    /// The keymap_rp/26/06.png Entry
    /// </summary>
    KeymapRp26006PNG = 0x000017B5,

    /// <summary>
    /// The keymap_rp/26/07.png Entry
    /// </summary>
    KeymapRp26007PNG = 0x000017B6,

    /// <summary>
    /// The keymap_rp/26/08.png Entry
    /// </summary>
    KeymapRp26008PNG = 0x000017B7,

    /// <summary>
    /// The keymap_rp/26/09.png Entry
    /// </summary>
    KeymapRp26009PNG = 0x000017B8,

    /// <summary>
    /// The keymap_rp/26/10.png Entry
    /// </summary>
    KeymapRp26010PNG = 0x000017B9,

    /// <summary>
    /// The keymap_rp/27/01.png Entry
    /// </summary>
    KeymapRp27001PNG = 0x000017C0,

    /// <summary>
    /// The keymap_rp/27/02.png Entry
    /// </summary>
    KeymapRp27002PNG = 0x000017C1,

    /// <summary>
    /// The keymap_rp/27/03.png Entry
    /// </summary>
    KeymapRp27003PNG = 0x000017C2,

    /// <summary>
    /// The keymap_rp/27/04.png Entry
    /// </summary>
    KeymapRp27004PNG = 0x000017C3,

    /// <summary>
    /// The keymap_rp/27/05.png Entry
    /// </summary>
    KeymapRp27005PNG = 0x000017C4,

    /// <summary>
    /// The keymap_rp/27/06.png Entry
    /// </summary>
    KeymapRp27006PNG = 0x000017C5,

    /// <summary>
    /// The keymap_rp/27/07.png Entry
    /// </summary>
    KeymapRp27007PNG = 0x000017C6,

    /// <summary>
    /// The keymap_rp/27/08.png Entry
    /// </summary>
    KeymapRp27008PNG = 0x000017C7,

    /// <summary>
    /// The keymap_rp/27/09.png Entry
    /// </summary>
    KeymapRp27009PNG = 0x000017C8,

    /// <summary>
    /// The keymap_rp/27/10.png Entry
    /// </summary>
    KeymapRp27010PNG = 0x000017C9,

    /// <summary>
    /// The keymap_rp/28/01.png Entry
    /// </summary>
    KeymapRp28001PNG = 0x000017D0,

    /// <summary>
    /// The keymap_rp/28/02.png Entry
    /// </summary>
    KeymapRp28002PNG = 0x000017D1,

    /// <summary>
    /// The keymap_rp/28/03.png Entry
    /// </summary>
    KeymapRp28003PNG = 0x000017D2,

    /// <summary>
    /// The keymap_rp/28/04.png Entry
    /// </summary>
    KeymapRp28004PNG = 0x000017D3,

    /// <summary>
    /// The keymap_rp/28/05.png Entry
    /// </summary>
    KeymapRp28005PNG = 0x000017D4,

    /// <summary>
    /// The keymap_rp/28/06.png Entry
    /// </summary>
    KeymapRp28006PNG = 0x000017D5,

    /// <summary>
    /// The keymap_rp/28/07.png Entry
    /// </summary>
    KeymapRp28007PNG = 0x000017D6,

    /// <summary>
    /// The keymap_rp/28/08.png Entry
    /// </summary>
    KeymapRp28008PNG = 0x000017D7,

    /// <summary>
    /// The keymap_rp/28/09.png Entry
    /// </summary>
    KeymapRp28009PNG = 0x000017D8,

    /// <summary>
    /// The keymap_rp/28/10.png Entry
    /// </summary>
    KeymapRp28010PNG = 0x000017D9,

    /// <summary>
    /// The keymap_rp/29/01.png Entry
    /// </summary>
    KeymapRp29001PNG = 0x000017E0,

    /// <summary>
    /// The keymap_rp/29/02.png Entry
    /// </summary>
    KeymapRp29002PNG = 0x000017E1,

    /// <summary>
    /// The keymap_rp/29/03.png Entry
    /// </summary>
    KeymapRp29003PNG = 0x000017E2,

    /// <summary>
    /// The keymap_rp/29/04.png Entry
    /// </summary>
    KeymapRp29004PNG = 0x000017E3,

    /// <summary>
    /// The keymap_rp/29/05.png Entry
    /// </summary>
    KeymapRp29005PNG = 0x000017E4,

    /// <summary>
    /// The keymap_rp/29/06.png Entry
    /// </summary>
    KeymapRp29006PNG = 0x000017E5,

    /// <summary>
    /// The keymap_rp/29/07.png Entry
    /// </summary>
    KeymapRp29007PNG = 0x000017E6,

    /// <summary>
    /// The keymap_rp/29/08.png Entry
    /// </summary>
    KeymapRp29008PNG = 0x000017E7,

    /// <summary>
    /// The keymap_rp/29/09.png Entry
    /// </summary>
    KeymapRp29009PNG = 0x000017E8,

    /// <summary>
    /// The keymap_rp/29/10.png Entry
    /// </summary>
    KeymapRp29010PNG = 0x000017E9,

    /// <summary>
    /// The keymap_rp/30/01.png Entry
    /// </summary>
    KeymapRp30001PNG = 0x000017F0,

    /// <summary>
    /// The keymap_rp/30/02.png Entry
    /// </summary>
    KeymapRp30002PNG = 0x000017F1,

    /// <summary>
    /// The keymap_rp/30/03.png Entry
    /// </summary>
    KeymapRp30003PNG = 0x000017F2,

    /// <summary>
    /// The keymap_rp/30/04.png Entry
    /// </summary>
    KeymapRp30004PNG = 0x000017F3,

    /// <summary>
    /// The keymap_rp/30/05.png Entry
    /// </summary>
    KeymapRp30005PNG = 0x000017F4,

    /// <summary>
    /// The keymap_rp/30/06.png Entry
    /// </summary>
    KeymapRp30006PNG = 0x000017F5,

    /// <summary>
    /// The keymap_rp/30/07.png Entry
    /// </summary>
    KeymapRp30007PNG = 0x000017F6,

    /// <summary>
    /// The keymap_rp/30/08.png Entry
    /// </summary>
    KeymapRp30008PNG = 0x000017F7,

    /// <summary>
    /// The keymap_rp/30/09.png Entry
    /// </summary>
    KeymapRp30009PNG = 0x000017F8,

    /// <summary>
    /// The keymap_rp/30/10.png Entry
    /// </summary>
    KeymapRp30010PNG = 0x000017F9

}
