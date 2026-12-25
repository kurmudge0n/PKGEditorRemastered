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
/// Writes Package files to a Stream
/// </summary>
/// <param name="stream">Destination Stream</param>
public class PKGWriter(Stream stream) : PKGEditorRemastered.Helpers.IO.WriterBase(true, stream)
{

    #region Public Methods

    /// <summary>
    /// Write Body
    /// </summary>
    /// <param name="package">PKG</param>
    /// <param name="contentID">Content ID</param>
    /// <param name="passcode">Passcode</param>
    /// <param name="progress">Entry Progress Callback</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public void WriteBody(
        Package package,
        string contentID,
        string passcode,
        IProgress<(int Completed, int Total, string Message)>? progress = null,
        CancellationToken cancellationToken = default
    )
    {
        Stream stream = SourceStream;

        List<Entry> entries = package.Entries
            ?? throw new InvalidOperationException("The package entry list was not initialized.");

        // Write each entry in the package to the stream
        for (int index = 0; index < entries.Count; index++)
        {
            Entry entry = entries[index];
            string entryName = entry.Name ?? entry.ID.ToString();

            cancellationToken.ThrowIfCancellationRequested();

            progress?.Report(
                (index, entries.Count, $"Writing package file {index + 1} of {entries.Count}: {entryName}")
            );

            stream.Position = entry.EntryMetadata.DataOffset;

            if (entry.EntryMetadata.Encrypted)
            {
                entry.WriteEncrypted(stream, contentID, passcode, cancellationToken);
            }
            else
            {
                entry.Write(stream, cancellationToken);
            }

            progress?.Report(
                (index + 1, entries.Count, $"Wrote package file {index + 1} of {entries.Count}: {entryName}")
            );
        }
    }

    /// <summary>
    /// Writes the Header to the Stream
    /// </summary>
    /// <param name="header">Header</param>
    public void WriteHeader(in HeaderModel header)
    {
        Stream stream = SourceStream;

        stream.Position = Constants.HEX_0;
        Write(Encoding.ASCII.GetBytes(header.ContainerMagicNumber));

        stream.Position = Constants.HEX_4;
        Write((uint)header.Flags);

        stream.Position = Constants.HEX_8;
        Write(header.Unknown0x008);

        stream.Position = Constants.HEX_C;
        Write(header.Unknown0x00C); /* 0xF */

        stream.Position = Constants.HEX_10;
        Write(header.EntryCount);

        stream.Position = Constants.HEX_14;
        Write(header.SCEntryCount);

        stream.Position = Constants.HEX_16;
        Write(header.EntryCount2); /* same as entry_count */

        stream.Position = Constants.HEX_18;
        Write(header.EntryTableOffset);

        stream.Position = Constants.HEX_1C;
        Write(header.MainEntDataSize);

        stream.Position = Constants.HEX_20;
        Write(header.BodyOffset);

        stream.Position = Constants.HEX_28;
        Write(header.BodySize);

        stream.Position = Constants.HEX_40;
        Write(Encoding.ASCII.GetBytes(header.ContentID)); // Length = PKG_CONTENT_ID_SIZE

        stream.Position = Constants.HEX_70;
        Write((uint)header.DRMType);

        stream.Position = Constants.HEX_74;
        Write((uint)header.ContentType);

        stream.Position = Constants.HEX_78;
        Write((uint)header.ContentFlags);

        stream.Position = Constants.HEX_7C;
        Write(header.PromoteSize);

        stream.Position = Constants.HEX_80;
        Write(header.VersionDate);

        stream.Position = Constants.HEX_84;
        Write(header.VersionHash);

        stream.Position = Constants.HEX_88;
        Write(header.Unknown0x088); /* for delta patches only? */

        stream.Position = Constants.HEX_8C;
        Write(header.Unknown0x08C); /* for delta patches only? */

        stream.Position = Constants.HEX_90;
        Write(header.Unknown0x090); /* for delta patches only? */

        stream.Position = Constants.HEX_94;
        Write(header.Unknown0x094); /* for delta patches only? */

        stream.Position = Constants.HEX_98;
        Write((uint)header.IROTag);

        stream.Position = Constants.HEX_9C;
        Write(header.EKCVersion); /* drm type version */

        stream.Position = Constants.HEX_100;
        Write(header.SCEntries1Hash);

        stream.Position = Constants.HEX_120;
        Write(header.SCEntries2Hash);

        stream.Position = Constants.HEX_140;
        Write(header.DigestTableHash);

        stream.Position = Constants.HEX_160;
        Write(header.BodyDigest);

        stream.Position = Constants.HEX_400;
        Write(header.Unknown0x400);

        stream.Position = Constants.HEX_404;
        Write(header.PFS_image_count);

        stream.Position = Constants.HEX_408;
        Write(header.PFS_flags);

        stream.Position = Constants.HEX_410;
        Write(header.PFS_image_offset);

        stream.Position = Constants.HEX_418;
        Write(header.PFS_image_size);

        stream.Position = Constants.HEX_420;
        Write(header.MountImageOffset);

        stream.Position = Constants.HEX_428;
        Write(header.MountImageSize);

        stream.Position = Constants.HEX_430;
        Write(header.PackageSize);

        stream.Position = Constants.HEX_438;
        Write(header.PFS_signed_size);

        stream.Position = Constants.HEX_43C;
        Write(header.PFS_cache_size);

        stream.Position = Constants.HEX_440;
        Write(header.PFS_image_digest);

        stream.Position = Constants.HEX_460;
        Write(header.PFS_signed_digest);

        stream.Position = Constants.HEX_480;
        Write(header.PFS_split_size_nth_0);

        stream.Position = Constants.HEX_488;
        Write(header.PFS_split_size_nth_1);
    }

    #endregion Public Methods

}
