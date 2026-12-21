
using PKGEditorRemastered.SFO.Models;
using System.Collections.Generic;

namespace PKGEditorRemastered.SFO;

/// <summary>
/// SFO Data
/// </summary>
public static class SFOData
{
    // Source: https://psdevwiki.com/ps4/param.sfo

    #region Fields

    /// <summary>
    /// Attribute Names
    /// </summary>
    public static readonly string[] AttributeNames =
    [
        "The application does support the initial user's logout",
        "Enter Button Assignment for the common dialog: Cross button",
        "Menu for Warning Dialog for PS Move is displayed in the option menu",
        "The application supports Stereoscopic 3D",
        "The application is suspended when PS button is pressed (e.g. Amazon Instant Video)",
        "Enter Button Assignment for the common dialog: Assigned by the System Software",
        "The application overwrites the default behavior of the Share Menu",
        "Auto-scaling(?)",
        "The application is suspended when the special output resolution is set and PS button is pressed",
        "HDCP is enabled",
        "HDCP is disabled for non games app",
        "USB dir no limit",
        "Check sign up",
        "Over 25GB patch",
        "This Application supports PlayStation VR",
        "CPU mode (6 CPU)",
        "CPU mode (7 CPU)",
        "Unknown(18)",
        "Use extra USB audio",
        "Over 1GB savedata",
        "Use HEVC decoder",
        "Disable BGDL best-effort",
        "Improve NP signaling receive message",
        "The application supports NEO mode (PS4 pro)",
        "Support VR Big app",
        "Enable TTS",
        "The Application Requires PlayStation VR",
        "Shrink download data",
        "Not suspend on HDCP version down",
        "This Application Supports HDR",
        "Expect HDCP 2.2 on startup",
        "Check RIF on disc"
    ];

    /// <summary>
    /// Attribute2 Names
    /// </summary>
    public static readonly string[] Attribute2Names =
    [
        "Initial payload for disc",
        "The application supports Video Recording Feature",
        "The application supports Content Search Feature",
        "Content format compatible",
        "PSVR Personal Eye-to-Eye distance setting disabled",
        "PSVR Personal Eye-to-Eye distance dynamically changeable",
        "Use resize download data API",
        "Exclude TTS bitstream by sys",
        "The application supports broadcast separate mode",
        "The library does not apply dummy load for tracking Playstation Move to CPU",
        "Download data version 2",
        "The application supports One on One match event with an old SDK",
        "The application supports Team on team tournament with an old SDK",
        "Use resize download data 1 API",
        "Enlarge FMEM 256MB",
        "SELF 2MiB page mode - unknown(16)",
        "SELF 2MiB page mode - unknown(17)",
        "Savedata backup force app IO budget",
        "Support free-for-all tournament",
        "Unknown(20)",
        "Enable 0650 scheduler",
        "Enable hub app util",
        "Improve savedata performance",
        "Unknown(24)",
        "Unknown(25)",
        "Unknown(26)",
        "Unknown(27)",
        "Unknown(28)",
        "Unknown(29)",
        "Unknown(30)",
        "Unknown(31)",
        "Unknown(32)",
    ];

    /// <summary>
    /// SFO Types
    /// </summary>
    public static readonly List<SFOTypeModel> SFOTypes =
    [
        new("ac", "Additional Content"),
        new("bd", "Blu-ray Disc?"),
        new("gc", "Game Content(?)"),
        new("gd", "Game Digital Application"),
        new("gda", "System Application"),
        new("gdb", "Unknown"),
        new("gdc", "Non-Game Big Application"),
        new("gdd", "BG Application"),
        new("gde", "Non-Game Mini App / Video Service Native App"),
        new("gdk", "Video Service Web App"),
        new("gdl", "PS Cloud Beta App"),
        new("gdO", "PS2 Classic"),
        new("gp", "Game Application Patch"),
        new("gpc", "Non-Game Big App Patch"),
        new("gpd", "BG Application patch"),
        new("gpe", "Non-Game Mini App Patch / Video Service Native App Patch"),
        new("gpk", "Video Service Web App Patch"),
        new("gpl", "PS Cloud Beta App Patch"),
        new("sd", "Save Data"),
        new("la", "License Area (Vita)?"),
        new("wda", "Unknown"),
    ];

    /// <summary>
    /// App Types
    /// </summary>
    public static readonly List<AppTypeModel> AppTypes =
    [
        new(0, "Not Specified"),
        new(1, "Paid standalone full app"),
        new(2, "Upgradable app"),
        new(3, "Demo app"),
        new(4, "Freemium app"),
    ];

    /// <summary>
    /// Download Sizes
    /// </summary>
    public static readonly string[] DownloadSizes =
    [
        "0MiB (Disable)",
        "64MiB",
        "128MiB",
        "256MiB",
        "512MiB",
        "1GiB"
    ];

    #endregion Fields

}
