using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Helpers;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// This is an element of the GP4 project that defines certain metadata for the PKG.
/// </summary>
[XmlType(TypeName = "Volume")]
public class VolumeModel
{

    #region Properties

    /// <summary>
    /// The volume type as a string.
    /// </summary>
    /// <remarks>
    /// This is used for serialization and deserialization of the volume type in the GP4 project.
    /// </remarks>
    [XmlElement(ElementName = "volume_type")]
    public string? VolumeType;

    /// <summary>
    /// The volume type as an enum.
    /// </summary>
    /// <remarks>This is ignored during XML serialization.</remarks>
    [XmlIgnore]
    public VOLUME_TYPE Type
    {
        get => VolumeTypeUtililities.OfString(
            VolumeType ?? throw new InvalidDataException("The GP4 volume type is missing.")
        );

        set => VolumeType = VolumeTypeUtililities.ToSerializedString(value);
    }

    /// <summary>
    /// The volume ID as a string.
    /// </summary>
    [XmlElement(ElementName = "volume_id")]
    public string? ID;

    /// <summary>
    /// The volume timestamp as a string.
    /// </summary>
    [XmlElement(ElementName = "volume_ts")]
    public string? VolumeTimestamp;

    /// <summary>
    /// The volume timestamp as a <see cref="DateTime"/>.
    /// </summary>
    /// <remarks>This is ignored during XML serialization.</remarks>
    [XmlIgnore]
    public DateTime Timestamp
    {
        get => DateTime
            .Parse(VolumeTimestamp ?? throw new InvalidDataException("The GP4 volume timestamp is missing."))
            .ToUniversalTime();

        set => VolumeTimestamp = value.ToString("s").Replace('T', ' ');
    }

    /// <summary>
    /// The package information associated with this volume.
    /// </summary>
    [XmlElement(ElementName = "package")]
    public required PackageInfoModel Package;

    /// <summary>
    /// The chunk information associated with this volume.
    /// </summary>
    [XmlElement(ElementName = "chunk_info")]
    public ChunkInfoModel? ChunkInfo;

    #endregion Properties

}
