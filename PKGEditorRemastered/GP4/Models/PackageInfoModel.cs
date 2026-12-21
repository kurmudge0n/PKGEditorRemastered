using System;
using System.IO;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// Represents the Package Information Within a Volume
/// </summary>
/// <remarks>
/// This is the &lt;package&gt; element within the &lt;volume&gt; element.
/// </remarks>
[XmlType(TypeName = "PackageInfo")]
public class PackageInfoModel
{

    #region Properties

    /// <summary>
    /// The Content ID of the Package
    /// </summary>
    [XmlAttribute("content_id")]
    public string? ContentID;

    /// <summary>
    /// The Passcode for the Package
    /// </summary>
    [XmlAttribute("passcode")]
    public string? Passcode;

    /// <summary>
    /// The Entitlement Key for the Package
    /// </summary>
    [XmlAttribute("entitlement_key")]
    public string? EntitlementKey;

    /// <summary>
    /// The Storage Type of the Package
    /// </summary>
    [XmlAttribute("storage_type")]
    public string? StorageType;

    /// <summary>
    /// The Application Type of the Package
    /// </summary>
    [XmlAttribute("app_type")]
    public string? ApplicationType;

    /// <summary>
    /// The Creation Date of the Package
    /// </summary>
    [XmlAttribute("c_date")]
    public string? CreationDate;

    /// <summary>
    /// The Creation Timestamp of the Package as a <see cref="DateTime"/> Object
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
