using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PFS.Builders;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// A data structure representing everything configurable in a PFS image.
/// Gets fed to a PFSBuilder.
/// </summary>
public class PFSPropertiesModel
{

    #region Properties

    /// <summary>
    /// Root
    /// </summary>
    public required FSDir Root;

    /// <summary>
    /// File Time
    /// </summary>
    public long FileTime;

    /// <summary>
    /// Block Size
    /// </summary>
    public uint BlockSize;

    /// <summary>
    /// Min Blocks
    /// </summary>
    public uint MinBlocks = 0;

    /// <summary>
    /// Encrypt
    /// </summary>
    public bool Encrypt;

    /// <summary>
    /// Sign
    /// </summary>
    public bool Sign;

    /// <summary>
    /// EKPFS
    /// </summary>
    public byte[]? EKPFS;

    /// <summary>
    /// Seed
    /// </summary>
    public byte[]? Seed;

    #endregion Properties

    /// <summary>
    /// Generates a PFSPropertiesModel object for the inner PFS image of a PKG with the given properties.
    /// </summary>
    /// <param name="props"></param>
    /// <returns></returns>
    public static PFSPropertiesModel MakeInnerPFSProps(
        PKG.Models.PKGPropertiesModel props
    )
    {
        // Generate keystone for GP PKGs if it is not already there
        if (props.VolumeType == VOLUME_TYPE.PKGPS4App && props.RootDir.GetFile("sce_sys/keystone") is null)
        {
            AddFile(props.RootDir, "sce_sys", "keystone", Crypto.CreateKeystone(props.Passcode));
        }

        _ = props.TimeStamp.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;

        return new PFSPropertiesModel()
        {
            Root = props.RootDir,
            BlockSize = 0x10000,

            // Hack: allocate a minimum of 5.5MiB of blocks for GP
            MinBlocks = props.VolumeType == VOLUME_TYPE.PKGPS4App
                ? 0x55u
                : 0,
            Encrypt = false,
            Sign = false,
            FileTime = GetTimeStamp(props),
        };
    }

    /// <summary>
    /// Generates a PFSPropertiesModel object for the outer PFS image of a PKG with the given properties.
    /// </summary>
    /// <param name="props">PKG properties to convert from</param>
    /// <param name="innerPfs">Inner pfs image to use, presumably from MakeInnerPFSProps</param>
    /// <param name="ekpfs">Encryption key for PFS</param>
    /// <param name="encrypt">Set to false to make a non-encrypted PFS</param>
    /// <returns>Outer PFS Properties</returns>
    public static PFSPropertiesModel MakeOuterPFSProps(
        PKG.Models.PKGPropertiesModel props,
        PFSBuilder innerPfs,
        byte[] ekpfs,
        bool encrypt = true
    )
    {
        FSDir Root = new();

        Root.Files.Add(new FSFile(innerPfs)
        {
            Parent = Root,
        });

        return new PFSPropertiesModel()
        {
            Root = Root,
            BlockSize = 0x10000,
            Encrypt = encrypt,
            Sign = true,
            EKPFS = ekpfs,

            // This doesn't seem to really matter when verifying a PKG so use all zeroes for now
            Seed = new byte[16],
            FileTime = GetTimeStamp(props),
        };
    }

    /// <summary>
    /// Get Time Stamp
    /// </summary>
    /// <param name="props">Props</param>
    /// <returns>Long Integer Result</returns>
    private static long GetTimeStamp(
        PKG.Models.PKGPropertiesModel props
    )
    {
        // FIXME: This is incorrect when DST of current time and project time are different
        double timestamp = props.TimeStamp.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;

        return (long)timestamp;
    }

    /// <summary>
    /// Add File
    /// </summary>
    /// <param name="Root">Root</param>
    /// <param name="path">Path</param>
    /// <param name="name">Name</param>
    /// <param name="data">Data</param>
    private static void AddFile(
        FSDir Root,
        string path,
        string name,
        byte[] data
    )
    {
        FSDir dir = FindDir(path, Root);

        dir.Files.Add(new FSFile(s => s.Write(data, 0, data.Length), name, data.Length) { Parent = dir });
    }

    /// <summary>
    /// Build Filesystem Tree
    /// </summary>
    /// <param name="proj">GP4 Project</param>
    /// <param name="projDir">GP4 Project Directory</param>
    /// <returns>Root Filesystem Directory</returns>
    public static FSDir BuildFSTree(
        GP4.GP4Project proj,
        string projDir
    )
    {
        FSDir Root = new();

        AddDirs(Root, proj.RootDirectory);

        foreach (GP4FileModel f in proj.Files.Files)
        {
            int lastSlash = f.TargetPath.LastIndexOf('/') + 1;
            string name = f.TargetPath[lastSlash..];
            string source = Path.Combine(projDir, f.SourcePath);

            FSDir parent = lastSlash == 0
                ? Root
                : FindDir(f.TargetPath[..(lastSlash - 1)], Root);

            parent.Files.Add(new FSFile(source)
            {
                Parent = parent,
                Name = name,
            });
        }

        return Root;
    }

    /// <summary>
    /// Find Dir
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="Root">Root</param>
    /// <returns>FS Dir Result</returns>
    private static FSDir FindDir(
        string name,
        FSDir Root
    )
    {
        FSDir dir = Root;
        string[] breadcrumbs = name.Split('/');

        foreach (string crumb in breadcrumbs)
        {
            dir = dir.Dirs.First(d => d.Name == crumb);
        }

        return dir;
    }

    /// <summary>
    /// Add Directories
    /// </summary>
    /// <param name="parent">Parent Directory</param>
    /// <param name="imgDir">Image Directories</param>
    private static void AddDirs(
        FSDir parent,
        List<DirectoryModel> imgDir
    )
    {
        foreach (DirectoryModel dirModel in imgDir)
        {
            FSDir dir = new()
            {
                Name = dirModel.TargetName,
                Parent = parent
            };

            parent.Dirs.Add(dir);
            AddDirs(dir, dirModel.Children);
        }
    }
}
