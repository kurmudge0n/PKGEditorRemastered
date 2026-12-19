namespace PKGEditorRemastered.GP4.Enums;

/// <summary>
/// Represents the various types of volumes that can be encountered in the context of PlayStation 4
/// package files (PKG) and related formats.
/// </summary>
public enum VOLUME_TYPE
{

    /// <summary>
    /// A 25 GB Single-LLayer Blu-ray Disc.
    /// </summary>
    BD25,

    /// <summary>
    /// A 50 GB Dual-Layer Blu-ray Disc.
    /// </summary>
    BD50,

    /// <summary>
    /// A two-disc physical retail release consisting of two dual-layer 50 GB Blu-ray discs (BD50).
    /// </summary>
    BD5050,

    /// <summary>
    /// A two-disc physical retail release consisting of one dual-layer 50 GB Blu-ray disc (BD50) and one
    /// single-layer 25 GB Blu-ray disc (BD25).
    /// </summary>
    BD5025,

    /// <summary>
    /// A two-disc physical retail release consisting of one single-layer 25 GB Blu-ray disc (BD25) and one
    /// dual-layer 50 GB Blu-ray disc (BD50).
    /// </summary>
    BD2550,

    /// <summary>
    /// An exFAT formatted volume, typically used for external storage devices or USB drives.
    /// </summary>
    exFAT,

    /// <summary>
    /// The unencrypted, inner PlayStation File System (PFS) image contained inside a PKG package.
    /// </summary>
    PFSPlain,

    /// <summary>
    /// The encrypted and signed PlayStation File System (PFS) image contained inside a PKG package.
    /// </summary>
    PFSSigned,

    /// <summary>
    /// A PFS image that contains another PFS image inside it, often used for nested packaging scenarios.
    /// </summary>
    PFSNested,

    /// <summary>
    /// Sony's proprietary encrypted container format used to package, distribute, and install digital games,
    /// applications, updates, and DLC on the PlayStation 4.
    /// </summary>
    PKGPS4App,

    /// <summary>
    /// A PlayStation 4 software update package that contains game updates, bug fixes, or new features meant
    /// to modify an installed base game.
    /// </summary>
    PKGPS4Patch,

    /// <summary>
    /// a specific application package format—and a corresponding .gp4 project type—used when a base game is
    /// re-released with a pre-integrated update or when a base game and patch are merged into a single
    /// standalone installer.
    /// </summary>
    PKGPS4Remaster,

    /// <summary>
    /// A PS4 Additional Content (DLC) package that includes actual game data files.
    /// </summary>
    PKGPS4ACData,

    /// <summary>
    /// A PlayStation 4 package (PKG) type identifier for Additional Content (DLC) that contains no extra
    /// payload data—acting strictly as an entitlement unlock.
    /// </summary>
    PKGPS4ACNoData,

    /// <summary>
    /// A PS4 System Software Theme package.
    /// </summary>
    PKGPS4SfTheme,

    /// <summary>
    /// A PS4 Theme PKG.
    /// </summary>
    PKGPS4Theme

}
