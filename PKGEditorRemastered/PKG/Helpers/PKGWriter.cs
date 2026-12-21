using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKG.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using Entry = PKGEditorRemastered.PKG.Entries.Entry;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// PKG Writer
/// </summary>
/// <param name="s">S</param>
public class PKGWriter(Stream s) : PKGEditorRemastered.Helpers.IO.WriterBase(true, s)
{

    #region Public Methods

    /// <summary>
    /// Write Body
    /// </summary>
    /// <param name="pkg">PKG</param>
    /// <param name="contentId">Content ID</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="progress">Entry Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public void WriteBody(
        PKG pkg,
        string contentId,
        string passcode,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        Stream s = SourceStream;

        List<Entry> entries = pkg.Entries
            ?? throw new InvalidOperationException("The package entry list was not initialized.");

        for (int index = 0; index < entries.Count; index++)
        {
            Entry entry = entries[index];
            string entryName = entry.Name ?? entry.ID.ToString();

            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report((index, entries.Count, $"Writing package file {index + 1} of {entries.Count}: {entryName}"));
            s.Position = entry.Metadata.DataOffset;

            if (entry.Metadata.Encrypted)
            {
                entry.WriteEncrypted(s, contentId, passcode, cancellationToken);
            }
            else
            {
                entry.Write(s, cancellationToken);
            }

            progress?.Report((index + 1, entries.Count, $"Wrote package file {index + 1} of {entries.Count}: {entryName}"));
        }
    }

    /// <summary>
    /// Write Header
    /// </summary>
    /// <param name="hdr">Hdr</param>
    public void WriteHeader(in HeaderModel hdr)
    {
        Stream s = SourceStream;

        s.Position = 0x00;

        Write(Encoding.ASCII.GetBytes(hdr.CNTMagic));

        s.Position = 0x04;

        Write((uint)hdr.Flags);

        s.Position = 0x08;

        Write(hdr.Unk0x08);

        s.Position = 0x0C;

        Write(hdr.Unk0x0C); /* 0xF */

        s.Position = Constants.HEX_10;

        Write(hdr.EntryCount);

        s.Position = 0x14;

        Write(hdr.SCEntryCount);

        s.Position = 0x16;

        Write(hdr.EntryCount2); /* same as entry_count */

        s.Position = Constants.HEX_18;

        Write(hdr.EntryTableOffset);

        s.Position = 0x1C;

        Write(hdr.MainEntDataSize);

        s.Position = 0x20;

        Write(hdr.BodyOffset);

        s.Position = 0x28;

        Write(hdr.BodySize);

        s.Position = 0x40;

        Write(Encoding.ASCII.GetBytes(hdr.ContentID)); // Length = PKG_CONTENT_ID_SIZE

        s.Position = 0x70;

        Write((uint)hdr.DRMType);

        s.Position = 0x74;

        Write((uint)hdr.ContentType);

        s.Position = 0x78;

        Write((uint)hdr.ContentFlags);

        s.Position = 0x7C;

        Write(hdr.PromoteSize);

        s.Position = 0x80;

        Write(hdr.VersionDate);

        s.Position = 0x84;

        Write(hdr.VersionHash);

        s.Position = 0x88;

        Write(hdr.Unk0x88); /* for delta patches only? */

        s.Position = 0x8C;

        Write(hdr.Unk0x8C); /* for delta patches only? */

        s.Position = 0x90;

        Write(hdr.Unk0x90); /* for delta patches only? */

        s.Position = 0x94;

        Write(hdr.Unk0x94); /* for delta patches only? */

        s.Position = 0x98;

        Write((uint)hdr.IROTag);

        s.Position = 0x9C;

        Write(hdr.EKCVersion); /* drm type version */

        s.Position = 0x100;

        Write(hdr.SCEntries1Hash);

        s.Position = 0x120;

        Write(hdr.SCEntries2Hash);

        s.Position = 0x140;

        Write(hdr.DigestTableHash);

        s.Position = 0x160;

        Write(hdr.BodyDigest);

        // TODO: i think these fields are actually members of element of container array
        s.Position = Constants.HEX_400;

        Write(hdr.Unk0x400);

        s.Position = 0x404;

        Write(hdr.PFS_image_count);

        s.Position = 0x408;

        Write(hdr.PFS_flags);

        s.Position = 0x410;

        Write(hdr.PFS_image_offset);

        s.Position = 0x418;

        Write(hdr.PFS_image_size);

        s.Position = 0x420;

        Write(hdr.MountImageOffset);

        s.Position = 0x428;

        Write(hdr.MountImageSize);

        s.Position = 0x430;

        Write(hdr.PackageSize);

        s.Position = 0x438;

        Write(hdr.PFS_signed_size);

        s.Position = 0x43C;

        Write(hdr.PFS_cache_size);

        s.Position = 0x440;

        Write(hdr.PFS_image_digest);

        s.Position = 0x460;

        Write(hdr.PFS_signed_digest);

        s.Position = 0x480;

        Write(hdr.PFS_split_size_nth_0);

        s.Position = 0x488;

        Write(hdr.PFS_split_size_nth_1);
    }

    #endregion Public Methods

}
