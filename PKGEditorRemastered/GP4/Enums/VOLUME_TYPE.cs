namespace PKGEditorRemastered.GP4.Enums;

/// <summary>
/// Represents the Various Types of Volumes That Can Be Encountered in the Context of PlayStation 4
/// Package Files (PKG) and Related Formats
/// </summary>
public enum VOLUME_TYPE
{

    /// <summary>
    /// A 25 GB Single-LLayer Blu-ray Disc
    /// </summary>
    BD25,

    /// <summary>
    /// A 50 GB Dual-Layer Blu-ray Disc
    /// </summary>
    BD50,

    /// <summary>
    /// A Two-Disc Physical Retail Release Consisting of Two Dual-Layer 50 GB Blu-ray Discs (BD50)
    /// </summary>
    BD5050,

    /// <summary>
    /// A Two-Disc Physical Retail Release Consisting of One Dual-Layer 50 GB Blu-ray Disc (BD50) and One
    /// Single-Layer 25 GB Blu-ray Disc (BD25)
    /// </summary>
    BD5025,

    /// <summary>
    /// A Two-Disc Physical Retail Release Consisting of One Single-Layer 25 GB Blu-ray Disc (BD25) and One
    /// Dual-Layer 50 GB Blu-ray Disc (BD50)
    /// </summary>
    BD2550,

    /// <summary>
    /// An exFAT Formatted Volume, Typically Used for External Storage Devices or USB Drives
    /// </summary>
    exFAT,

    /// <summary>
    /// The Unencrypted, Inner PlayStation File System (PFS) Image Contained Inside a PKG Package
    /// </summary>
    PFSPlain,

    /// <summary>
    /// The Encrypted and Signed PlayStation File System (PFS) Image Contained Inside a PKG Package
    /// </summary>
    PFSSigned,

    /// <summary>
    /// A PFS Image That Contains Another PFS Image Inside It, Often Used for Nested Packaging Scenarios
    /// </summary>
    PFSNested,

    /// <summary>
    /// Sony's Proprietary Encrypted Container Format Used to Package, Distribute, and Install Digital Games,
    /// Applications, Updates, and DLC on the PlayStation 4
    /// </summary>
    PKGPS4App,

    /// <summary>
    /// A PlayStation 4 Software Update Package That Contains Game Updates, Bug Fixes, or New Features Meant
    /// to Modify an Installed Base Game
    /// </summary>
    PKGPS4Patch,

    /// <summary>
    /// A Specific Application Package Format—and a Corresponding .gp4 Project Type—Used When a Base Game Is
    /// Re-Released with a Pre-Integrated Update or When a Base Game and Patch Are Merged Into a Single
    /// Standalone Installer
    /// </summary>
    PKGPS4Remaster,

    /// <summary>
    /// A PS4 Additional Content (DLC) Package That Includes Actual Game Data Files
    /// </summary>
    PKGPS4ACData,

    /// <summary>
    /// A PlayStation 4 Package (PKG) Type Identifier for Additional Content (DLC) That Contains No Extra
    /// Payload Data—Acting Strictly as an Entitlement Unlock
    /// </summary>
    PKGPS4ACNoData,

    /// <summary>
    /// A PS4 System Software Theme Package
    /// </summary>
    PKGPS4SfTheme,

    /// <summary>
    /// A PS4 Theme PKG
    /// </summary>
    PKGPS4Theme

}
