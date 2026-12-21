using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Helpers;
using System;
using System.IO;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// This Is an Element of the GP4 Project That Defines Certain Metadata for the PKG
/// </summary>
[XmlType(TypeName = "Volume")]
public class VolumeModel
{

    #region Properties

    /// <summary>
    /// The Volume Type as a String
    /// </summary>
    /// <remarks>
    /// This is used for serialization and deserialization of the volume type in the GP4 project.
    /// </remarks>
    [XmlElement(ElementName = "volume_type")]
    public string? VolumeType;

    /// <summary>
    /// The Volume Type as an Enum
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
    /// The Volume ID as a String
    /// </summary>
    [XmlElement(ElementName = "volume_id")]
    public string? ID;

    /// <summary>
    /// The Volume Timestamp as a String
    /// </summary>
    [XmlElement(ElementName = "volume_ts")]
    public string? VolumeTimestamp;

    /// <summary>
    /// The Volume Timestamp as A <see cref="DateTime"/>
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
    /// The Package Information Associated with This Volume
    /// </summary>
    [XmlElement(ElementName = "package")]
    public required PackageInfoModel Package;

    /// <summary>
    /// The Chunk Information Associated with This Volume
    /// </summary>
    [XmlElement(ElementName = "chunk_info")]
    public ChunkInfoModel? ChunkInfo;

    #endregion Properties

}
