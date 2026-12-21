using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;
using System;
using System.IO;
using System.Threading;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a File in a PlayStation File System Image Builder
/// </summary>
public class PFSFile : PFSNode
{

    #region Properties

    /// <summary>
    /// Gets the Compressed File Size
    /// </summary>
    /// <value>The compressed size in bytes.</value>
    public override long CompressedSize { get; }

    /// <summary>
    /// Gets the Action That Writes This File to a Stream
    /// </summary>
    public Action<Stream> Write { get; }

    /// <summary>
    /// Token-Aware Writer for Operations That Support Cancellation
    /// </summary>
    private readonly Action<Stream, CancellationToken> _writeWithCancellation;

    /// <summary>
    /// Gets or Sets Whether the File Is PFSC Encoded
    /// </summary>
    public bool Compress { get; set; } = false;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates a <see cref="PFSFile"/> From a Real Physical File
    /// </summary>
    /// <remarks>
    /// The name, inode, and parent must be set.
    /// </remarks>
    /// <param name="filePath">Absolute File Path</param>
    public PFSFile(string filePath)
    {
        Write = s => CopyFile(filePath, s, CancellationToken.None);

        _writeWithCancellation = (stream, cancellationToken) => {
            CopyFile(filePath, stream, cancellationToken);
        };

        CompressedSize = Size = new FileInfo(filePath).Length;
    }

    /// <summary>
    /// Creates a <see cref="PFSFile"/> That Represents the PFS Image That Will Be Created by the Given PFSBuilder;
    /// Useful for Creating the <b>pfs_image.dat</b> File Within an Outer PFS
    /// </summary>
    /// <remarks>
    /// The name, inode, and parent must be set.
    /// </remarks>
    /// <param name="b">The <see cref="PFSBuilder"/> that this file represents.</param>
    public PFSFile(PFSBuilder b)
    {
        PFSCWriter pfsc = new(b.CalculatePFSSize());

        Write = s => {
            pfsc.WritePFSCHeader(s);
            b.WriteImage(new OffsetStream(s, s.Position));
        };

        _writeWithCancellation = (stream, cancellationToken) => {
            cancellationToken.ThrowIfCancellationRequested();
            pfsc.WritePFSCHeader(stream);
            b.WriteImage(new OffsetStream(stream, stream.Position), cancellationToken);
        };

        CompressedSize = b.CalculatePFSSize();
        Size = CompressedSize + pfsc.HeaderSize;
        Name = Constants.FILE_PFS_IMAGE_DAT;
        Compress = true;
    }

    /// <summary>
    /// A Generic Constructor for Anything That Can Be Written to a Stream
    /// </summary>
    /// <remarks>
    /// The name, inode, and parent must be set.
    /// </remarks>
    /// <param name="writer">A Stream Action For Writing File Data</param>
    /// <param name="name">File Name</param>
    /// <param name="size">Bytes To Be Written</param>
    public PFSFile(
        Action<Stream> writer,
        string name,
        long size
    )
    {
        Write = writer;

        _writeWithCancellation = (stream, cancellationToken) => {
            cancellationToken.ThrowIfCancellationRequested();
            writer(stream);
            cancellationToken.ThrowIfCancellationRequested();
        };

        Name = name;
        Size = size;
        CompressedSize = Size;
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Writes File Data While Honoring Cancellation Between Copy Chunks
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    public void WriteToStream(Stream stream, CancellationToken cancellationToken)
    {
        _writeWithCancellation(stream, cancellationToken);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Copies a Physical File to the Destination Stream in Cancellable Chunks
    /// </summary>
    /// <param name="filePath">Source File Path</param>
    /// <param name="destination">Destination Stream</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void CopyFile(string filePath, Stream destination, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        byte[] buffer = new byte[Constants.HEX_10000];

        using FileStream source = File.OpenRead(filePath);

        int bytesRead;

        while (
            (bytesRead = source.Read(buffer, 0, buffer.Length)) > 0
        )
        {
            cancellationToken.ThrowIfCancellationRequested();
            destination.Write(buffer, 0, bytesRead);
        }
    }

    #endregion Private Methods

}
