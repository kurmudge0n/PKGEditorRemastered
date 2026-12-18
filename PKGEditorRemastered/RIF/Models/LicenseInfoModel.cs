using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.RIF.Models;

/// <summary>
/// License Info Model
/// </summary>
internal class LicenseInfoModel
{
    /// <summary>
    /// License Info Model
    /// </summary>
    /// <param name="contentId">Content ID</param>
    /// <param name="type">Type</param>
    /// <param name="entitlement">Entitlement</param>
    public LicenseInfoModel(
        string contentId,
        CONTENT_TYPE type,
        byte[]? entitlement
    )
    {
        ContentId = contentId;

        ContentType = type;

        EntitlementKey = entitlement;

        Unknown_40 = ContentType == CONTENT_TYPE.AL
            ? 1
            : 0;

        Unknown_48 = 0;

        Unknown_4C = 1;
    }

    #region Properties

    /// <summary>
    /// Content ID
    /// </summary>
    public string ContentId;

    /// <summary>
    /// Entitlement Key
    /// </summary>
    public byte[]? EntitlementKey;

    /// <summary>
    /// Unknown 40
    /// </summary>
    public int Unknown_40;

    /// <summary>
    /// Content Type
    /// </summary>
    public CONTENT_TYPE ContentType = CONTENT_TYPE.AC;

    /// <summary>
    /// Unknown 48
    /// </summary>
    public int Unknown_48;

    /// <summary>
    /// Unknown 4 C
    /// </summary>
    public int Unknown_4C;

    #endregion Properties

}
