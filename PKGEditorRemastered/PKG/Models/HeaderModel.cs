using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// Represents the PKG Header Structure (Offsets 0x000 - 0x5A0)
/// </summary>
public struct HeaderModel
{

    #region Properties

    /// <summary>
    /// CNT Magic Number Identifying a Valid PKG
    /// <para/>(0x000, String[4])
    /// </summary>
    public string ContainerMagicNumber;

    /// <summary>
    /// Bitmask of Flags Describing the Package State
    /// <para/>(0x004, UInt32)
    /// </summary>
    public PKG_FLAGS Flags;

    /// <summary>
    /// Unknown Field at Offset 0x008
    /// <para/>(0x008, UInt32)
    /// </summary>
    public uint Unknown0x008;

    /// <summary>
    /// Unknown Field at Offset 0x00C
    /// <para/>(0x00C, UInt32)
    /// </summary>
    public uint Unknown0x00C; /* 0xF */

    /// <summary>
    /// Number of Entries in the Entry Table
    /// <para/>(0x010, UInt32)
    /// </summary>
    public uint EntryCount;

    /// <summary>
    /// Number of Superroot Container Entries
    /// <para/>(0x014, UInt16)
    /// </summary>
    public ushort SCEntryCount;

    /// <summary>
    /// Secondary Entry Count
    /// <para/>(0x016, UInt16)
    /// </summary>
    public ushort EntryCount2; /* same as entry_count */

    /// <summary>
    /// Offset of the Entry Table in the PKG
    /// <para/>(0x018, UInt32)
    /// </summary>
    public uint EntryTableOffset;

    /// <summary>
    /// Size of the Main Entry Data
    /// <para/>(0x01C, UInt32)
    /// </summary>
    public uint MainEntDataSize;

    /// <summary>
    /// Offset of the PKG Body in the PKG
    /// <para/>(0x020, UInt64)
    /// </summary>
    public ulong BodyOffset;

    /// <summary>
    /// Size of the PKG Body in Bytes
    /// <para/>(0x028, UInt64)
    /// </summary>
    public ulong BodySize;

    /// <summary>
    /// 36-Character Content ID of the Package
    /// <para/>(0x040, String[36])
    /// </summary>
    public string ContentID; // Length = PKG_CONTENT_ID_SIZE

    /// <summary>
    /// DRM Type Used by the Package
    /// <para/>(0x070, UInt32)
    /// </summary>
    public DRM_TYPE DRMType;

    /// <summary>
    /// Content Type of the Package
    /// <para/>(0x074, UInt32)
    /// </summary>
    public CONTENT_TYPE ContentType;

    /// <summary>
    /// Bitmask of Content Flags Describing the Package
    /// <para/>(0x078, UInt32)
    /// </summary>
    public CONTENT_FLAGS ContentFlags;

    /// <summary>
    /// Promote Size
    /// <para/>(0x07C, UInt32)
    /// </summary>
    public uint PromoteSize;

    /// <summary>
    /// Version Date
    /// <para/>(0x080, UInt32)
    /// </summary>
    public uint VersionDate;

    /// <summary>
    /// Version Hash
    /// <para/>(0x084, UInt32)
    /// </summary>
    public uint VersionHash;

    /// <summary>
    /// Unknown Field at Offset 0x088
    /// <para/>(0x088, UInt32)
    /// </summary>
    public uint Unknown0x088; /* for delta patches only? */

    /// <summary>
    /// Unknown Field at Offset 0x08C
    /// <para/>(0x08C, UInt32)
    /// </summary>
    public uint Unknown0x08C; /* for delta patches only? */

    /// <summary>
    /// Unknown Field at Offset 0x090
    /// <para/>(0x090, UInt32)
    /// </summary>
    public uint Unknown0x090; /* for delta patches only? */

    /// <summary>
    /// Unknown Field at Offset 0x094
    /// <para/>(0x094, UInt32)
    /// </summary>
    public uint Unknown0x094; /* for delta patches only? */

    /// <summary>
    /// IRO Tag Identifying the Theme Type
    /// <para/>(0x098, UInt32)
    /// </summary>
    public IRO_TAG IROTag;

    /// <summary>
    /// Entitlement Key Container Version
    /// <para/>(0x09C, UInt32)
    /// </summary>
    public uint EKCVersion; /* drm type version */

    /// <summary>
    /// Hash of the First Set of Superroot Container Entries
    /// <para/>(0x100, Byte[32])
    /// </summary>
    public byte[] SCEntries1Hash;

    /// <summary>
    /// Hash of the Second Set of Superroot Container Entries
    /// <para/>(0x120, Byte[32])
    /// </summary>
    public byte[] SCEntries2Hash;

    /// <summary>
    /// Hash of the Entry Digest Table
    /// <para/>(0x140, Byte[32])
    /// </summary>
    public byte[] DigestTableHash;

    /// <summary>
    /// Hash of the PKG Body (Entry Filesystem)
    /// <para/>(0x160, Byte[32])
    /// </summary>
    public byte[] BodyDigest;

    /// <summary>
    /// Unknown Field at Offset 0x400
    /// <para/>(0x400, UInt32)
    /// </summary>
    public uint Unknown0x400;

    /// <summary>
    /// Number of PFS Images in the Package
    /// <para/>(0x404, UInt32)
    /// </summary>
    public uint PFS_image_count;

    /// <summary>
    /// Bitmask of PFS Flags
    /// <para/>(0x408, UInt64)
    /// </summary>
    public ulong PFS_flags;

    /// <summary>
    /// Offset of the PFS Image in the PKG
    /// <para/>(0x410, UInt64)
    /// </summary>
    public ulong PFS_image_offset;

    /// <summary>
    /// Size of the PFS Image in Bytes
    /// <para/>(0x418, UInt64)
    /// </summary>
    public ulong PFS_image_size;

    /// <summary>
    /// Offset of the Mount Image in the PKG
    /// <para/>(0x420, UInt64)
    /// </summary>
    public ulong MountImageOffset;

    /// <summary>
    /// Size of the Mount Image in Bytes
    /// <para/>(0x428, UInt64)
    /// </summary>
    public ulong MountImageSize;

    /// <summary>
    /// Total Size of the Package in Bytes
    /// <para/>(0x430, UInt64)
    /// </summary>
    public ulong PackageSize;

    /// <summary>
    /// Signed Size of the PFS Image
    /// <para/>(0x438, UInt32)
    /// </summary>
    public uint PFS_signed_size;

    /// <summary>
    /// Cache Size of the PFS Image
    /// <para/>(0x43C, UInt32)
    /// </summary>
    public uint PFS_cache_size;

    /// <summary>
    /// Hash of the Entire PFS Image
    /// <para/>(0x440, Byte[32])
    /// </summary>
    public byte[] PFS_image_digest;

    /// <summary>
    /// Hash of the First Bytes of the PFS Image
    /// <para/>(0x460, Byte[32])
    /// </summary>
    public byte[] PFS_signed_digest;

    /// <summary>
    /// Split Size of the First PFS Image Segment
    /// <para/>(0x480, UInt64)
    /// </summary>
    public ulong PFS_split_size_nth_0;

    /// <summary>
    /// Split Size of the Second PFS Image Segment
    /// <para/>(0x488, UInt64)
    /// </summary>
    public ulong PFS_split_size_nth_1;

    #endregion Properties

}
