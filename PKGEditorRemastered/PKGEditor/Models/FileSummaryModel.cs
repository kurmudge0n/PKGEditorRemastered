using PKGEditorRemastered.GP4;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.SFO;
using PKGData = PKGEditorRemastered.PKG.Package;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// File Summary Model
/// </summary>
/// <param name="details">File Details</param>
/// <param name="pkg">PKG Data</param>
/// <param name="gp4">GP4 Project Data</param>
/// <param name="isPfs">PFS Flag</param>
/// <param name="sfo">SFO Data</param>
/// <param name="artwork">Package Artwork</param>
/// <param name="artworkError">Package Artwork Error</param>
internal sealed class FileSummaryModel(
    string details,
    PKGData? pkg,
    GP4Project? gp4,
    bool isPfs = false,
    ParamSFO? sfo = null,
    byte[]? artwork = null,
    string? artworkError = null,
    PFSHeaderModel? outerHeader = null,
    string? outerHeaderError = null
)
{

    #region Properties

    /// <summary>
    /// Outer PFS Header Read Without Decrypting Files
    /// </summary>
    public PFSHeaderModel? OuterHeader { get; } = outerHeader;

    /// <summary>
    /// Outer Header Read Error
    /// </summary>
    public string? OuterHeaderError { get; } = outerHeaderError;

    /// <summary>
    /// Details
    /// </summary>
    public string Details { get; } = details;

    /// <summary>
    /// PKG
    /// </summary>
    public PKGData? PKG { get; } = pkg;

    /// <summary>
    /// GP4 Project
    /// </summary>
    public GP4Project? GP4 { get; } = gp4;

    /// <summary>
    /// PFS Flag
    /// </summary>
    public bool IsPFS { get; } = isPfs;

    /// <summary>
    /// SFO Data
    /// </summary>
    public ParamSFO? SFO { get; } = sfo;

    /// <summary>
    /// Package Artwork
    /// </summary>
    public byte[]? Artwork { get; } = artwork;

    /// <summary>
    /// Package Artwork Error
    /// </summary>
    public string? ArtworkError { get; } = artworkError;

    #endregion Properties

}
