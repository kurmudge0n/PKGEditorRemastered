using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PKG.Entries;
using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Models;
using System;
using System.IO;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Reads Packages From a Stream
/// </summary>
/// <remarks>
/// Assumes exclusive use of the stream (reads are absolute, relative to 0).
/// </remarks>
/// <param name="s">Source Stream</param>
public class PKGReader(Stream s) : ReaderBase(true, s)
{

    #region Public Methods

    /// <summary>
    /// Reads the Package From the Stream
    /// </summary>
    /// <returns>The read Package</returns>
    public Package ReadPackage()
    {
        Stream stream = SourceStream;

        HeaderModel header = ReadPackageHeader();

        stream.Position = Constants.HEX_FE0;

        byte[] headerDigest = stream.ReadBytes(32);
        byte[] headerSignature = stream.ReadBytes(256);

        stream.Position = header.EntryTableOffset;

        MetadataEntry metasEntry = new();

        for (int i = 0; i < header.EntryCount; i++)
        {
            metasEntry.Metadata.Add(MetaEntryModel.Read(stream));
        }

        Package retVal = new() {
            Header = header,
            HeaderDigest = headerDigest,
            HeaderSignature = headerSignature,
            Metas = metasEntry,
        };

        foreach (MetaEntryModel metaEntry in retVal.Metas.Metadata)
        {
            switch (metaEntry.ID)
            {
                case ENTRY_ID.Metas:
                    retVal.Metas.EntryMetadata = metaEntry;

                    break;

                case ENTRY_ID.EntryNames:
                    retVal.EntryNames = NameTableEntry.Read(metaEntry, stream);

                    break;

                case ENTRY_ID.ParamSFO:
                    stream.Position = metaEntry.DataOffset;

                    retVal.ParamSFO = new SFOEntry(SFO.ParamSFO.FromStream(stream)) {
                        EntryMetadata = metaEntry
                    };

                    break;

                case ENTRY_ID.EntryKeys:
                    retVal.EntryKeys = KeysEntry.Read(metaEntry, stream);

                    retVal.EntryKeys.EntryMetadata = metaEntry;

                    break;

                case ENTRY_ID.ImageKey:
                    stream.Position = metaEntry.DataOffset;

                    retVal.ImageKey = new GenericEntry(ENTRY_ID.ImageKey) {
                        FileData = stream.ReadBytes((int)metaEntry.DataSize),
                        EntryMetadata = metaEntry
                    };

                    break;

                case ENTRY_ID.GeneralDigests:
                    stream.Position = metaEntry.DataOffset;

                    retVal.GeneralDigests = GeneralDigestsEntry.Read(stream);

                    retVal.GeneralDigests.EntryMetadata = metaEntry;

                    break;

                case ENTRY_ID.Digests:
                    stream.Position = metaEntry.DataOffset;

                    retVal.Digests = new GenericEntry(ENTRY_ID.Digests) {
                        FileData = stream.ReadBytes((int)metaEntry.DataSize),
                        EntryMetadata = metaEntry,
                    };

                    break;

                case ENTRY_ID.LicenseDAT:
                    try
                    {
                        byte[] licenseDatBytes = new byte[metaEntry.DataSize];

                        stream.Position = metaEntry.DataOffset;

                        stream.ReadExactly(licenseDatBytes);

                        using MemoryStream ms = new(Entry.Decrypt(licenseDatBytes, retVal, metaEntry));

                        retVal.LicenseDAT = new RIF.LicenseDatReader(ms).Read();

                        retVal.LicenseDAT.EntryMetadata = metaEntry;
                    }
                    catch (Exception) { }

                    break;
            }
        }

        return retVal;
    }

    /// <summary>
    /// Reads the Package Header From the Stream
    /// </summary>
    /// <returns>The read package header model</returns>
    public HeaderModel ReadPackageHeader()
    {
        Stream stream = SourceStream;

        HeaderModel retVal = new();

        stream.Position = Constants.HEX_0;

        retVal.ContainerMagicNumber = stream.ReadASCIINullTerminated(4);

        if (retVal.ContainerMagicNumber != Constants.MAGIC_PKG)
        {
            throw new Exception("Invalid CNT header");
        }

        stream.Position = Constants.HEX_4;
        retVal.Flags = (PKG_FLAGS)NextUnsignedInt;

        stream.Position = Constants.HEX_8;
        retVal.Unknown0x008 = NextUnsignedInt;

        stream.Position = Constants.HEX_C;
        retVal.Unknown0x00C = NextUnsignedInt; /* 0xF */

        stream.Position = Constants.HEX_10;
        retVal.EntryCount = NextUnsignedInt;

        stream.Position = Constants.HEX_14;
        retVal.SCEntryCount = NextUnsignedShort;

        stream.Position = Constants.HEX_16;
        retVal.EntryCount2 = NextUnsignedShort; /* same as entry_count */

        stream.Position = Constants.HEX_18;
        retVal.EntryTableOffset = NextUnsignedInt;

        stream.Position = Constants.HEX_1C;
        retVal.MainEntDataSize = NextUnsignedInt;

        stream.Position = Constants.HEX_20;
        retVal.BodyOffset = NextUnsignedLong;

        stream.Position = Constants.HEX_28;
        retVal.BodySize = NextUnsignedLong;

        stream.Position = Constants.HEX_40;
        retVal.ContentID = stream.ReadASCIINullTerminated(Package.PKG_CONTENT_ID_SIZE); // Length = PKG_CONTENT_ID_SIZE

        stream.Position = Constants.HEX_70;
        retVal.DRMType = (DRM_TYPE)NextUnsignedInt;

        stream.Position = Constants.HEX_74;
        retVal.ContentType = (CONTENT_TYPE)NextUnsignedInt;

        stream.Position = Constants.HEX_78;
        retVal.ContentFlags = (CONTENT_FLAGS)NextUnsignedInt;

        stream.Position = Constants.HEX_7C;
        retVal.PromoteSize = NextUnsignedInt;

        stream.Position = Constants.HEX_80;
        retVal.VersionDate = NextUnsignedInt;

        stream.Position = Constants.HEX_84;
        retVal.VersionHash = NextUnsignedInt;

        stream.Position = Constants.HEX_88;
        retVal.Unknown0x088 = NextUnsignedInt; /* for delta patches only? */

        stream.Position = Constants.HEX_8C;
        retVal.Unknown0x08C = NextUnsignedInt; /* for delta patches only? */

        stream.Position = Constants.HEX_90;
        retVal.Unknown0x090 = NextUnsignedInt; /* for delta patches only? */

        stream.Position = Constants.HEX_94;
        retVal.Unknown0x094 = NextUnsignedInt; /* for delta patches only? */

        stream.Position = Constants.HEX_98;
        retVal.IROTag = (IRO_TAG)NextUnsignedInt;

        stream.Position = Constants.HEX_9C;
        retVal.EKCVersion = NextUnsignedInt; /* drm type version */

        stream.Position = Constants.HEX_100;
        retVal.SCEntries1Hash = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_120;
        retVal.SCEntries2Hash = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_140;
        retVal.DigestTableHash = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_160;
        retVal.BodyDigest = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_400;
        retVal.Unknown0x400 = NextUnsignedInt;

        stream.Position = Constants.HEX_404;
        retVal.PFS_image_count = NextUnsignedInt;

        stream.Position = Constants.HEX_408;
        retVal.PFS_flags = NextUnsignedLong;

        stream.Position = Constants.HEX_410;
        retVal.PFS_image_offset = NextUnsignedLong;

        stream.Position = Constants.HEX_418;
        retVal.PFS_image_size = NextUnsignedLong;

        stream.Position = Constants.HEX_420;
        retVal.MountImageOffset = NextUnsignedLong;

        stream.Position = Constants.HEX_428;
        retVal.MountImageSize = NextUnsignedLong;

        stream.Position = Constants.HEX_430;
        retVal.PackageSize = NextUnsignedLong;

        stream.Position = Constants.HEX_438;
        retVal.PFS_signed_size = NextUnsignedInt;

        stream.Position = Constants.HEX_43C;
        retVal.PFS_cache_size = NextUnsignedInt;

        stream.Position = Constants.HEX_440;
        retVal.PFS_image_digest = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_460;
        retVal.PFS_signed_digest = ReadBytes(Package.HASH_SIZE);

        stream.Position = Constants.HEX_480;
        retVal.PFS_split_size_nth_0 = NextUnsignedLong;

        stream.Position = Constants.HEX_488;
        retVal.PFS_split_size_nth_1 = NextUnsignedLong;

        return retVal;
    }

    #endregion Public Methods

}
