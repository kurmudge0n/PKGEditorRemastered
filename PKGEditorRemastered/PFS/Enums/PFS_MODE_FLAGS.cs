using PKGEditorRemastered.Helpers;
using System.ComponentModel;

namespace PKGEditorRemastered.PFS.Enums;

/// <summary>
/// PlayStation File System Mode Flags
/// </summary>
public enum PFS_MODE_FLAGS : ushort
{

    /// <summary>
    /// None
    /// </summary>
    [Description("None")]
    None = 0,

    /// <summary>
    /// Signed (Blocks Contain Cryptographic Hashes/Signatures)
    /// </summary>
    [Description("Signed (Bit 0)")]
    Signed = Constants.HEX_1,

    /// <summary>
    /// 64-Bit Mode (Uses 64-Bit Disk Inodes Instead of 32-Bit)
    /// </summary>
    [Description("64-Bit Mode (Bit 1)")]
    Is64BitMode = Constants.HEX_2,

    /// <summary>
    /// Encrypted (PFS Payload is XTS-Encrypted)
    /// </summary>
    [Description("Encrypted (Bit 2)")]
    Encrypted = Constants.HEX_4,

    /// <summary>
    /// Case-Insensitive Filenames
    /// </summary>
    [Description("Case-Insensitive Filenames (Bit 3)")]
    CaseInsensitiveFilenames = Constants.HEX_8,

    /// <summary>
    /// Unknown
    /// </summary>
    [Description("Unknown (Bit 4)")]
    Unknown = Constants.HEX_10

}
