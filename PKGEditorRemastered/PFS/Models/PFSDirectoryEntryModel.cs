using PKGEditorRemastered.Helpers.Enums;
using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using System;
using System.IO;
using System.Text;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Represents a PlayStation File System (PFS) directory entry, which contains metadata about files and
/// directories within the PFS.
/// </summary>
/// <remarks>
/// Directories are stored ondisk as blocks of dirents.
/// </remarks>
public class PFSDirectoryEntryModel
{

    #region Properties

    /// <summary>
    /// Directory Entry Max Size
    /// </summary>
    /// <value>Maximum Directory Entry Size</value>
    public static int MaxSize { get; set; } = 280;

    /// <summary>
    /// Directory Entry Inode Number
    /// </summary>
    public uint InodeNumber;

    /// <summary>
    /// Directory Entry Type
    /// </summary>
    public DIRECTORY_ENTRY_TYPE Type;

    /// <summary>
    /// Directory Entry Name Length
    /// </summary>
    public int NameLength;

    /// <summary>
    /// Directory Entry Size
    /// </summary>
    public int Size;

    /// <summary>
    /// Directory Entry Name
    /// </summary>
    /// <value>Directory Entry Name</value>
    public string Name
    {
        get => _name ?? throw new InvalidOperationException("The PFS directory entry has no name.");
        set
        {
            _name = value;
            NameLength = _name.Length;

            Size = CalculateDirectoryEntrySize();
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Calculate Directory Entry Size
    /// </summary>
    /// <returns>Integer Result</returns>
    public int CalculateDirectoryEntrySize()
    {
        int retVal = NameLength + 17;

        if (retVal % 8 != 0)
        {
            retVal += 8 - (retVal % 8);
        }

        return retVal;
    }

    #endregion Public Methods

    #region Fields

    /// <summary>
    /// Directory Entry Name
    /// </summary>
    private string? _name;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Writes the Directory Entry to a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    public void WriteToStream(Stream stream)
    {
        long startingPosition = stream.Position;

        stream.WriteUnsignedInt(InodeNumber, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt((int)Type, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(NameLength, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.WriteSignedInt(Size, BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE);
        stream.Write(Encoding.ASCII.GetBytes(Name), 0, NameLength);

        int remaining = (int)(Size - (stream.Position - startingPosition));

        stream.Write(new byte[remaining], 0, remaining);
    }

    /// <summary>
    /// Reads the Directory Entry from a Stream
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>A PFS Directory Entry</returns>
    public static PFSDirectoryEntryModel ReadFromStream(Stream stream)
    {
        long startingPosition = stream.Position;

        PFSDirectoryEntryModel retVal = new()
        {
            InodeNumber = stream.ReadUnsignedInt<uint>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Type = (DIRECTORY_ENTRY_TYPE)stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            NameLength = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
            Size = stream.ReadSignedInt<int>(BIT_DEPTH.THIRTY_TWO_BIT, ENDIAN_TYPE.LITTLE),
        };

        retVal._name = stream.ReadASCIINullTerminated(retVal.NameLength);

        stream.Position = startingPosition + retVal.Size;

        return retVal;
    }

    #endregion Public Methods

}
