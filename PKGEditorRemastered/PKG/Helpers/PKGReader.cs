using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Entries;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// PKG Reader
/// </summary>
/// <param name="s">S</param>
public class PKGReader(Stream s) : ReaderBase(true, s)
{

    #region Public Methods

    /// <summary>
    /// Read PKG
    /// </summary>
    /// <returns>PKG Result</returns>
    public PKG ReadPKG()
    {
        Stream s = SourceStream;

        HeaderModel header = ReadHeader();

        s.Position = 0xFE0;

        byte[] headerDigest = s.ReadBytes(32);
        byte[] headerSignature = s.ReadBytes(256);

        s.Position = header.entry_table_offset;

        MetasEntry metasEntry = new();

        for (int i = 0; i < header.entry_count; i++)
        {
            metasEntry.Metas.Add(MetaEntryModel.Read(s));
        }

        PKG pkg = new()
        {
            Header = header,
            HeaderDigest = headerDigest,
            HeaderSignature = headerSignature,
            Metas = metasEntry,
        };

        foreach (MetaEntryModel entry in pkg.Metas.Metas)
        {
            switch (entry.ID)
            {
                case ENTRY_ID.Metas:
                    pkg.Metas.Metadata = entry;

                    break;
                case ENTRY_ID.EntryNames:
                    pkg.EntryNames = NameTableEntry.Read(entry, s);

                    break;
                case ENTRY_ID.ParamSFO:
                    s.Position = entry.DataOffset;

                    pkg.ParamSFO = new SFOEntry(SFO.ParamSFO.FromStream(s))
                    {
                        Metadata = entry
                    };

                    break;
                case ENTRY_ID.EntryKeys:
                    pkg.EntryKeys = KeysEntry.Read(entry, s);

                    pkg.EntryKeys.Metadata = entry;

                    break;
                case ENTRY_ID.ImageKey:
                    s.Position = entry.DataOffset;

                    pkg.ImageKey = new GenericEntry(ENTRY_ID.ImageKey)
                    {
                        FileData = s.ReadBytes((int)entry.DataSize),
                        Metadata = entry
                    };

                    break;
                case ENTRY_ID.GeneralDigests:
                    s.Position = entry.DataOffset;

                    pkg.GeneralDigests = GeneralDigestsEntry.Read(s);

                    pkg.GeneralDigests.Metadata = entry;

                    break;
                case ENTRY_ID.Digests:
                    s.Position = entry.DataOffset;

                    pkg.Digests = new GenericEntry(ENTRY_ID.Digests)
                    {
                        FileData = s.ReadBytes((int)entry.DataSize),
                        Metadata = entry,
                    };

                    break;
                case ENTRY_ID.LicenseDAT:
                    try
                    {
                        byte[] licenseDatBytes = new byte[entry.DataSize];

                        s.Position = entry.DataOffset;

                        s.ReadExactly(licenseDatBytes);

                        using MemoryStream ms = new(Entry.Decrypt(licenseDatBytes, pkg, entry));

                        pkg.LicenseDat = new RIF.LicenseDatReader(ms).Read();

                        pkg.LicenseDat.Metadata = entry;
                    }
                    catch (Exception) { }

                    break;
            }
        }

        return pkg;
    }

    /// <summary>
    /// Read Header
    /// </summary>
    /// <returns>Header Model Result</returns>
    public HeaderModel ReadHeader()
    {
        Stream s = SourceStream;

        HeaderModel hdr = new();

        s.Position = 0x00;

        hdr.CNTMagic = s.ReadASCIINullTerminated(4);

        if (hdr.CNTMagic != Constants.MAGIC_PKG)
        {
            throw new Exception("Invalid CNT header");
        }

        s.Position = 0x04;

        hdr.flags = (PKG_FLAGS)UInt;

        s.Position = 0x08;

        hdr.unk_0x08 = UInt;

        s.Position = 0x0C;

        hdr.unk_0x0C = UInt; /* 0xF */

        s.Position = Constants.HEX_10;

        hdr.entry_count = UInt;

        s.Position = 0x14;

        hdr.sc_entry_count = UShort;

        s.Position = 0x16;

        hdr.entry_count_2 = UShort; /* same as entry_count */

        s.Position = Constants.HEX_18;

        hdr.entry_table_offset = UInt;

        s.Position = 0x1C;

        hdr.main_ent_data_size = UInt;

        s.Position = 0x20;

        hdr.body_offset = ULong;

        s.Position = 0x28;

        hdr.body_size = ULong;

        s.Position = 0x40;

        hdr.content_id = s.ReadASCIINullTerminated(PKG.PKG_CONTENT_ID_SIZE); // Length = PKG_CONTENT_ID_SIZE

        s.Position = 0x70;

        hdr.drm_type = (DRM_TYPE)UInt;

        s.Position = 0x74;

        hdr.content_type = (CONTENT_TYPE)UInt;

        s.Position = 0x78;

        hdr.content_flags = (CONTENT_FLAGS)UInt;

        s.Position = 0x7C;

        hdr.promote_size = UInt;

        s.Position = 0x80;

        hdr.version_date = UInt;

        s.Position = 0x84;

        hdr.version_hash = UInt;

        s.Position = 0x88;

        hdr.unk_0x88 = UInt; /* for delta patches only? */

        s.Position = 0x8C;

        hdr.unk_0x8C = UInt; /* for delta patches only? */

        s.Position = 0x90;

        hdr.unk_0x90 = UInt; /* for delta patches only? */

        s.Position = 0x94;

        hdr.unk_0x94 = UInt; /* for delta patches only? */

        s.Position = 0x98;

        hdr.iro_tag = (IRO_TAG)UInt;

        s.Position = 0x9C;

        hdr.ekc_version = UInt; /* drm type version */

        s.Position = 0x100;

        hdr.sc_entries1_hash = ReadBytes(PKG.HASH_SIZE);

        s.Position = 0x120;

        hdr.sc_entries2_hash = ReadBytes(PKG.HASH_SIZE);

        s.Position = 0x140;

        hdr.digest_table_hash = ReadBytes(PKG.HASH_SIZE);

        s.Position = 0x160;

        hdr.body_digest = ReadBytes(PKG.HASH_SIZE);

        // TODO: i think these fields are actually members of element of container array
        s.Position = Constants.HEX_400;

        hdr.unk_0x400 = UInt;

        s.Position = 0x404;

        hdr.PFS_image_count = UInt;

        s.Position = 0x408;

        hdr.PFS_flags = ULong;

        s.Position = 0x410;

        hdr.PFS_image_offset = ULong;

        s.Position = 0x418;

        hdr.PFS_image_size = ULong;

        s.Position = 0x420;

        hdr.mount_image_offset = ULong;

        s.Position = 0x428;

        hdr.mount_image_size = ULong;

        s.Position = 0x430;

        hdr.package_size = ULong;

        s.Position = 0x438;

        hdr.PFS_signed_size = UInt;

        s.Position = 0x43C;

        hdr.PFS_cache_size = UInt;

        s.Position = 0x440;

        hdr.PFS_image_digest = ReadBytes(PKG.HASH_SIZE);

        s.Position = 0x460;

        hdr.PFS_signed_digest = ReadBytes(PKG.HASH_SIZE);

        s.Position = 0x480;

        hdr.PFS_split_size_nth_0 = ULong;

        s.Position = 0x488;

        hdr.PFS_split_size_nth_1 = ULong;

        return hdr;
    }

    #endregion Public Methods

}
