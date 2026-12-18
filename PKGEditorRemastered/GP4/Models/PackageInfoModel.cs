using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// Represents the package information within a volume.
/// </summary>
/// <remarks>
/// This is the &lt;package&gt; element within the &lt;volume&gt; element.
/// </remarks>
[XmlType(TypeName = "PackageInfo")]
public class PackageInfoModel
{

    #region Properties

    /// <summary>
    /// The content ID of the package.
    /// </summary>
    [XmlAttribute("content_id")]
    public string? ContentID;

    /// <summary>
    /// The passcode for the package.
    /// </summary>
    [XmlAttribute("passcode")]
    public string? Passcode;

    /// <summary>
    /// The entitlement key for the package.
    /// </summary>
    [XmlAttribute("entitlement_key")]
    public string? EntitlementKey;

    /// <summary>
    /// The storage type of the package.
    /// </summary>
    [XmlAttribute("storage_type")]
    public string? StorageType;

    /// <summary>
    /// The application type of the package.
    /// </summary>
    [XmlAttribute("app_type")]
    public string? ApplicationType;

    /// <summary>
    /// The creation date of the package.
    /// </summary>
    [XmlAttribute("c_date")]
    public string? CreationDate;

    /// <summary>
    /// The creation timestamp of the package as a <see cref="DateTime"/> object.
    /// </summary>
    [XmlIgnore]
    public DateTime CreationTimeStamp
    {
        get => DateTime
            .Parse(CreationDate ?? throw new InvalidDataException("The creation date is missing."))
            .ToUniversalTime();
    }

    #endregion Properties

}
