using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.PKG.Models;

/// <summary>
/// Header Model
/// </summary>
public struct HeaderModel
{

    #region Properties

    /// <summary>
    /// CNT Magic
    /// </summary>
    public string CNTMagic;

    /// <summary>
    /// Flags
    /// </summary>
    public PKG_FLAGS Flags;

    /// <summary>
    /// Unk 0x08
    /// </summary>
    public uint Unk0x08;

    /// <summary>
    /// Unk 0x0 C
    /// </summary>
    public uint Unk0x0C; /* 0xF */

    /// <summary>
    /// Entry Count
    /// </summary>
    public uint EntryCount;

    /// <summary>
    /// Sc Entry Count
    /// </summary>
    public ushort SCEntryCount;

    /// <summary>
    /// Entry Count 2
    /// </summary>
    public ushort EntryCount2; /* same as entry_count */

    /// <summary>
    /// Entry Table Offset
    /// </summary>
    public uint EntryTableOffset;

    /// <summary>
    /// Main Ent Data Size
    /// </summary>
    public uint MainEntDataSize;

    /// <summary>
    /// Body Offset
    /// </summary>
    public ulong BodyOffset;

    /// <summary>
    /// Body Size
    /// </summary>
    public ulong BodySize;

    /// <summary>
    /// Content ID
    /// </summary>
    public string ContentID; // Length = PKG_CONTENT_ID_SIZE

    /// <summary>
    /// DRM Type
    /// </summary>
    public DRM_TYPE DRMType;

    /// <summary>
    /// Content Type
    /// </summary>
    public CONTENT_TYPE ContentType;

    /// <summary>
    /// Content Flags
    /// </summary>
    public CONTENT_FLAGS ContentFlags;

    /// <summary>
    /// Promote Size
    /// </summary>
    public uint PromoteSize;

    /// <summary>
    /// Version Date
    /// </summary>
    public uint VersionDate;

    /// <summary>
    /// Version Hash
    /// </summary>
    public uint VersionHash;

    /// <summary>
    /// Unk 0x88
    /// </summary>
    public uint Unk0x88; /* for delta patches only? */

    /// <summary>
    /// Unk 0x8 C
    /// </summary>
    public uint Unk0x8C; /* for delta patches only? */

    /// <summary>
    /// Unk 0x90
    /// </summary>
    public uint Unk0x90; /* for delta patches only? */

    /// <summary>
    /// Unk 0x94
    /// </summary>
    public uint Unk0x94; /* for delta patches only? */

    /// <summary>
    /// IRO Tag
    /// </summary>
    public IRO_TAG IROTag;

    /// <summary>
    /// Ekc Version
    /// </summary>
    public uint EKCVersion; /* drm type version */

    /// <summary>
    /// Sc Entries1 Hash
    /// </summary>
    public byte[] SCEntries1Hash;

    /// <summary>
    /// Sc Entries2 Hash
    /// </summary>
    public byte[] SCEntries2Hash;

    /// <summary>
    /// Digest Table Hash
    /// </summary>
    public byte[] DigestTableHash;

    /// <summary>
    /// Body Digest
    /// </summary>
    public byte[] BodyDigest;

    // TODO: i think these fields are actually members of element of container array

    /// <summary>
    /// Unknown Field at Offset <see cref="Constants.HEX_400"/>
    /// </summary>
    public uint Unk0x400;

    /// <summary>
    /// PFS Image Count
    /// </summary>
    public uint PFS_image_count;

    /// <summary>
    /// PFS Flags
    /// </summary>
    public ulong PFS_flags;

    /// <summary>
    /// PFS Image Offset
    /// </summary>
    public ulong PFS_image_offset;

    /// <summary>
    /// PFS Image Size
    /// </summary>
    public ulong PFS_image_size;

    /// <summary>
    /// Mount Image Offset
    /// </summary>
    public ulong MountImageOffset;

    /// <summary>
    /// Mount Image Size
    /// </summary>
    public ulong MountImageSize;

    /// <summary>
    /// Package Size
    /// </summary>
    public ulong PackageSize;

    /// <summary>
    /// PFS Signed Size
    /// </summary>
    public uint PFS_signed_size;

    /// <summary>
    /// PFS Cache Size
    /// </summary>
    public uint PFS_cache_size;

    /// <summary>
    /// PFS Image Digest
    /// </summary>
    public byte[] PFS_image_digest;

    /// <summary>
    /// PFS Signed Digest
    /// </summary>
    public byte[] PFS_signed_digest;

    /// <summary>
    /// PFS Split Size Nth 0
    /// </summary>
    public ulong PFS_split_size_nth_0;

    /// <summary>
    /// PFS Split Size Nth 1
    /// </summary>
    public ulong PFS_split_size_nth_1;

    #endregion Properties

}
