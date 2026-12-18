using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Helpers;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a File in a PFS image builder.
/// </summary>
public class FSFile : FSNode
{

    #region Constructors

    /// <summary>
    /// Creates an FSFile from a real on-disk file.
    /// You need to set the name, inode, and parent.
    /// </summary>
    /// <param name="origFileName">Real path to the file.</param>
    public FSFile(
        string origFileName
    )
    {
        Write = s =>
        {
            using FileStream f = File.OpenRead(origFileName);

            f.CopyTo(s);
        };

        Size = new FileInfo(origFileName).Length;

        _compressedSize = Size;
    }

    /// <summary>
    /// Creates an FSFile that represents the PFS image that will be created by the given PFSBuilder.
    /// Useful for creating the pfs_image.dat file within an outer PFS.
    /// You need to set the inode and parent.
    /// </summary>
    /// <param name="b">the PFSBuilder that this file represents</param>
    public FSFile(
        PFSBuilder b
    )
    {
        PFSCWriter pfsc = new(b.CalculatePFSSize());

        Write = s =>
        {
            pfsc.WritePFSCHeader(s);
            b.WriteImage(new OffsetStream(s, s.Position));
        };

        _compressedSize = b.CalculatePFSSize();

        Size = _compressedSize + pfsc.HeaderSize;

        Name = "pfs_image.dat";

        Compress = true;
    }

    /// <summary>
    /// A generic constructor for anything that can be written to a stream.
    /// Don't forget to set the inode and parent.
    /// </summary>
    /// <param name="writer">A function that takes a Stream and writes this file's data to it.</param>
    /// <param name="name">This file's name</param>
    /// <param name="size">The total size in bytes that will be written by writer</param>
    public FSFile(
        Action<Stream> writer,
        string name,
        long size
    )
    {
        Write = writer;

        Name = name;

        Size = size;

        _compressedSize = Size;
    }

    #endregion Constructors

    #region Fields

    /// <summary>
    /// Compressed Size
    /// </summary>
    private readonly long _compressedSize;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the compressed file size.
    /// </summary>
    /// <value>The compressed size in bytes.</value>
    public override long CompressedSize => _compressedSize;

    #endregion Properties

    #region Fields

    /// <summary>
    /// Call this to write the file to a stream.
    /// </summary>
    public readonly Action<Stream> Write;

    /// <summary>
    /// Flag for PFSC encoded files
    /// </summary>
    public bool Compress = false;

    #endregion Fields

}
