using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a file in a PlayStation file system image builder.
/// </summary>
public class PFSFile : PFSNode
{

    #region Properties

    /// <summary>
    /// Gets the compressed file size.
    /// </summary>
    /// <value>The compressed size in bytes.</value>
    public override long CompressedSize { get; }

    /// <summary>
    /// Gets the action that writes this file to a stream.
    /// </summary>
    public Action<Stream> Write { get; }

    /// <summary>
    /// Gets or sets whether the file is PFSC encoded.
    /// </summary>
    public bool Compress { get; set; } = false;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates a <see cref="PFSFile"/> from a real physical file.
    /// </summary>
    /// <remarks>
    /// The name, inode, and parent must be set.
    /// </remarks>
    /// <param name="filePath">Absolute File Path</param>
    public PFSFile(string filePath)
    {
        Write = s =>
        {
            using FileStream f = File.OpenRead(filePath);

            f.CopyTo(s);
        };

        CompressedSize = Size = new FileInfo(filePath).Length;
    }

    /// <summary>
    /// Creates a <see cref="PFSFile"/> that represents the PFS image that will be created by the given PFSBuilder;
    /// useful for creating the <b>pfs_image.dat</b> file within an outer PFS.
    /// </summary>
    /// <remarks>
    /// The name, inode, and parent must be set.
    /// </remarks>
    /// <param name="b">The <see cref="PFSBuilder"/> that this file represents.</param>
    public PFSFile(PFSBuilder b)
    {
        PFSCWriter pfsc = new(b.CalculatePFSSize());

        Write = s =>
        {
            pfsc.WritePFSCHeader(s);
            b.WriteImage(new OffsetStream(s, s.Position));
        };

        CompressedSize = b.CalculatePFSSize();
        Size = CompressedSize + pfsc.HeaderSize;
        Name = Constants.FILE_PFS_IMAGE_DAT;
        Compress = true;
    }

    /// <summary>
    /// A generic constructor for anything that can be written to a stream.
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
        Name = name;
        Size = size;
        CompressedSize = Size;
    }

    #endregion Constructors

}
