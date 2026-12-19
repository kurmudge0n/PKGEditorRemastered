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
    public PKG_FLAGS flags;

    /// <summary>
    /// Unk 0x08
    /// </summary>
    public uint unk_0x08;

    /// <summary>
    /// Unk 0x0 C
    /// </summary>
    public uint unk_0x0C; /* 0xF */

    /// <summary>
    /// Entry Count
    /// </summary>
    public uint entry_count;

    /// <summary>
    /// Sc Entry Count
    /// </summary>
    public ushort sc_entry_count;

    /// <summary>
    /// Entry Count 2
    /// </summary>
    public ushort entry_count_2; /* same as entry_count */

    /// <summary>
    /// Entry Table Offset
    /// </summary>
    public uint entry_table_offset;

    /// <summary>
    /// Main Ent Data Size
    /// </summary>
    public uint main_ent_data_size;

    /// <summary>
    /// Body Offset
    /// </summary>
    public ulong body_offset;

    /// <summary>
    /// Body Size
    /// </summary>
    public ulong body_size;

    /// <summary>
    /// Content ID
    /// </summary>
    public string content_id; // Length = PKG_CONTENT_ID_SIZE

    /// <summary>
    /// DRM Type
    /// </summary>
    public DRM_TYPE drm_type;

    /// <summary>
    /// Content Type
    /// </summary>
    public CONTENT_TYPE content_type;

    /// <summary>
    /// Content Flags
    /// </summary>
    public CONTENT_FLAGS content_flags;

    /// <summary>
    /// Promote Size
    /// </summary>
    public uint promote_size;

    /// <summary>
    /// Version Date
    /// </summary>
    public uint version_date;

    /// <summary>
    /// Version Hash
    /// </summary>
    public uint version_hash;

    /// <summary>
    /// Unk 0x88
    /// </summary>
    public uint unk_0x88; /* for delta patches only? */

    /// <summary>
    /// Unk 0x8 C
    /// </summary>
    public uint unk_0x8C; /* for delta patches only? */

    /// <summary>
    /// Unk 0x90
    /// </summary>
    public uint unk_0x90; /* for delta patches only? */

    /// <summary>
    /// Unk 0x94
    /// </summary>
    public uint unk_0x94; /* for delta patches only? */

    /// <summary>
    /// IRO Tag
    /// </summary>
    public IRO_TAG iro_tag;

    /// <summary>
    /// Ekc Version
    /// </summary>
    public uint ekc_version; /* drm type version */

    /// <summary>
    /// Sc Entries1 Hash
    /// </summary>
    public byte[] sc_entries1_hash;

    /// <summary>
    /// Sc Entries2 Hash
    /// </summary>
    public byte[] sc_entries2_hash;

    /// <summary>
    /// Digest Table Hash
    /// </summary>
    public byte[] digest_table_hash;

    /// <summary>
    /// Body Digest
    /// </summary>
    public byte[] body_digest;

    // TODO: i think these fields are actually members of element of container array

    /// <summary>
    /// Unknown field at offset <see cref="Constants.HEX_400"/>.
    /// </summary>
    public uint unk_0x400;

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
    public ulong mount_image_offset;

    /// <summary>
    /// Mount Image Size
    /// </summary>
    public ulong mount_image_size;

    /// <summary>
    /// Package Size
    /// </summary>
    public ulong package_size;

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
