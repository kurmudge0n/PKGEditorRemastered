using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Source and Decryption Parameters for a Browser Snapshot
/// </summary>
/// <param name="path">Source File Path</param>
/// <param name="isPackage">Whether The Source Is A Package</param>
/// <param name="ekpfs">Optional EKPFS Key</param>
/// <param name="dataKey">Optional XTS Data Key</param>
/// <param name="tweakKey">Optional XTS Tweak Key</param>
/// <param name="passcode">Optional Package Passcode</param>
/// <param name="length">Source File Length</param>
/// <param name="lastWriteTimeUtc">Source Last Modification Time</param>
internal sealed class PFSBrowserSourceModel(
    string path,
    bool isPackage,
    byte[]? ekpfs,
    byte[]? dataKey,
    byte[]? tweakKey,
    string? passcode,
    long length,
    DateTime lastWriteTimeUtc
)
{

    #region Properties

    /// <summary>
    /// Source File Path
    /// </summary>
    public string Path { get; } = path;

    /// <summary>
    /// Whether the Source Is a Package
    /// </summary>
    public bool IsPackage { get; } = isPackage;

    /// <summary>
    /// Optional EKPFS Key
    /// </summary>
    public byte[]? EKPFS { get; } = ekpfs;

    /// <summary>
    /// Optional XTS Data Key
    /// </summary>
    public byte[]? DataKey { get; } = dataKey;

    /// <summary>
    /// Optional XTS Tweak Key
    /// </summary>
    public byte[]? TweakKey { get; } = tweakKey;

    /// <summary>
    /// Optional Package Passcode
    /// </summary>
    public string? Passcode { get; } = passcode;

    /// <summary>
    /// Source File Length
    /// </summary>
    public long Length { get; } = length;

    /// <summary>
    /// Source Last Modification Time
    /// </summary>
    public DateTime LastWriteTimeUtc { get; } = lastWriteTimeUtc;

    #endregion Properties

}
