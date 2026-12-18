using PKGEditorRemastered.Helpers.IO;
using PKGEditorRemastered.PFS.Enums;
using System.Text;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// Represents a PFS dirent. Directories are stored ondisk as blocks of dirents.
/// </summary>
public class PFSDirectoryEntryModel
{

    #region Properties

    /// <summary>
    /// Max Size
    /// </summary>
    /// <value>Maximum Directory Entry Size</value>
    public static int MaxSize { get; set; } = 280;

    /// <summary>
    /// Inode Number
    /// </summary>
    public uint InodeNumber;

    /// <summary>
    /// Type
    /// </summary>
    public DIRECTORY_ENTRY_TYPE Type;

    /// <summary>
    /// Name Length
    /// </summary>
    public int NameLength;

    /// <summary>
    /// Ent Size
    /// </summary>
    public int EntSize;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Directory Entry Name</value>
    public string Name
    {
        get { return _name ?? throw new InvalidOperationException("The PFS directory entry has no name."); }
        set
        {
            _name = value;

            NameLength = _name.Length;

            EntSize = CalculateEntSize();
        }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Calculate Ent Size
    /// </summary>
    /// <returns>Integer Result</returns>
    public int CalculateEntSize()
    {
        int EntSize = NameLength + 17;

        if (EntSize % 8 != 0)
        {
            EntSize += 8 - (EntSize % 8);
        }

        return EntSize;
    }

    #endregion Public Methods

    #region Fields

    /// <summary>
    /// Name
    /// </summary>
    private string? _name;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Write To Stream
    /// </summary>
    /// <param name="s">S</param>
    public void WriteToStream(Stream s)
    {
        long pos = s.Position;

        s.WriteLE(InodeNumber);
        s.WriteLE((int)Type);
        s.WriteLE(NameLength);
        s.WriteLE(EntSize);
        s.Write(Encoding.ASCII.GetBytes(Name), 0, NameLength);

        int remaining = (int)(EntSize - (s.Position - pos));

        s.Write(new byte[remaining], 0, remaining);
    }

    /// <summary>
    /// Read From Stream
    /// </summary>
    /// <param name="s">S</param>
    /// <returns>PFS Dirent Model Result</returns>
    public static PFSDirectoryEntryModel ReadFromStream(Stream s)
    {
        long pos = s.Position;

        PFSDirectoryEntryModel d = new()
        {
            InodeNumber = s.ReadUInt32LE(),
            Type = (DIRECTORY_ENTRY_TYPE)s.ReadInt32LE(),
            NameLength = s.ReadInt32LE(),
            EntSize = s.ReadInt32LE(),
        };

        d._name = s.ReadASCIINullTerminated(d.NameLength);

        s.Position = pos + d.EntSize;

        return d;
    }

    #endregion Public Methods

}
