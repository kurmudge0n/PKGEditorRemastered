using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4;

/// <summary>
/// Represents a GP4 project, which is an XML file used to describe the contents and structure of
/// a PlayStation package (PKG) file.
/// </summary>
[XmlRoot(ElementName = "psproject")]
public class GP4Project
{

    #region Properties

    /// <summary>
    /// The format of the GP4 project.
    /// </summary>
    /// <remarks>
    /// This is typically "gp4" for GP4 projects.
    /// </remarks>
    [XmlAttribute("fmt")]
    public string? Format;

    /// <summary>
    /// The version of the GP4 project.
    /// </summary>
    /// <remarks>
    /// This is typically an integer value representing the version of the GP4 format.
    /// </remarks>
    [XmlAttribute("version")]
    public int Version;

    /// <summary>
    /// The volume information for the GP4 project, which includes details about the package type,
    /// </summary>
    [XmlElement(ElementName = "volume")]
    public required VolumeModel Volume;

    /// <summary>
    /// The list of files included in the GP4 project, represented by a FilesModel object.
    /// </summary>
    [XmlElement(ElementName = "files")]
    public required FilesModel Files;

    /// <summary>
    /// The root directories of the GP4 project, represented as a list of DirectoryModel objects.
    /// </summary>
    [XmlArrayItem(Type = typeof(DirectoryModel), ElementName = "dir")]
    [XmlArray(ElementName = "rootdir")]
    public List<DirectoryModel> RootDirectory = [];

    #endregion Properties

    #region Public Static Methods

    #region GP4Project Utilities

    /// <summary>
    /// Creates a new blank <see cref="GP4Project"/> with default values for the specified <see cref="VOLUME_TYPE"/>.
    /// </summary>
    /// <param name="type">Volume Type</param>
    /// <returns>
    /// A new blank <see cref="GP4Project"/> with default values for the specified <see cref="VOLUME_TYPE"/>.
    /// </returns>
    public static GP4Project Create(VOLUME_TYPE type)
    {
        GP4Project proj = new()
        {
            Files = new FilesModel(),
            Format = "gp4",
            RootDirectory = [],
            Version = 1000,
            Volume = new VolumeModel
            {
                VolumeTimestamp = DateTime.UtcNow.ToString("s").Replace('T', ' '),
                Package = new PackageInfoModel
                {
                    ContentID = "XXXXXX-CUSA00000_00-ZZZZZZZZZZZZZZZZ",
                    Passcode = "00000000000000000000000000000000"
                }
            }
        };

        proj.SetType(type);

        return proj;
    }

    /// <summary>
    /// Writes the given <see cref="GP4Project"/> to the specified <see cref="Stream"/> in XML format.
    /// </summary>
    /// <param name="proj">GP4 Project</param>
    /// <param name="s">Stream</param>
    public static void WriteTo(GP4Project proj, Stream s)
    {
        XmlSerializer mySerializer = new(typeof(GP4Project));

        mySerializer.Serialize(s, proj);
    }

    /// <summary>
    /// Reads a <see cref="GP4Project"/> from the specified <see cref="Stream"/>.
    /// </summary>
    /// <param name="s">Stream</param>
    /// <returns>A deserialized <see cref="GP4Project"/> object.</returns>
    public static GP4Project ReadFrom(Stream s)
    {
        XmlSerializer mySerializer = new(typeof(GP4Project));

        GP4Project proj = mySerializer.Deserialize(s) as GP4Project
            ?? throw new InvalidDataException("The GP4 project is missing.");

        if (
            proj.Volume is null
            || proj.Volume.Package is null
            || proj.Files is null
        )
        {
            throw new InvalidDataException("The GP4 project is missing its volume, package, or file list.");
        }

        if (proj.Volume.ChunkInfo is { ScenariosInfo.Count: 0 } chunkInfo)
        {
            chunkInfo.ScenariosInfo = null;
        }

        // Fix up the directory tree by linking each child to its parent.
        SetParent(proj.RootDirectory, null);

        // We want each file entry to have an explicit path to simplify later code.
        foreach (GP4FileModel file in proj.Files.Files)
        {
            if (file.TargetPath is null)
            {
                throw new InvalidDataException("A GP4 file is missing its target path.");
            }

            file.OriginalPath ??= file.SourcePath;
        }

        // An entitlement key is required for AC PKGs. So here we ensure that one exists.
        if (
            proj.Volume.Package.EntitlementKey is null
            && (
                proj.Volume.Type == VOLUME_TYPE.PKGPS4ACData
                || proj.Volume.Type == VOLUME_TYPE.PKGPS4ACNoData
            )
        )
        {
            proj.Volume.Package.EntitlementKey = "00000000000000000000000000000000";
        }

        return proj;
    }

    #endregion GP4Project Utilities

    #region File Management

    /// <summary>
    /// Renames the given <see cref="GP4FileModel"/> and updates its target path accordingly.
    /// </summary>
    /// <param name="f">File</param>
    /// <param name="newName">New Name</param>
    public static void RenameFile(GP4FileModel f, string newName)
    {
        f.TargetPath = f.DirName + newName;
    }

    /// <summary>
    /// Deletes the given <see cref="GP4FileModel"/> from the project.
    /// </summary>
    /// <param name="f">File</param>
    public void DeleteFile(GP4FileModel f)
    {
        Files.Files.Remove(f);
    }

    #endregion File Management

    #region Directory Management

    /// <summary>
    /// Creates a new <see cref="DirectoryModel"/> under the given parent directory with the given name.
    /// </summary>
    /// <param name="parent">Parent Directory</param>
    /// <param name="name">New Directory Name</param>
    /// <returns>The new directory</returns>
    public DirectoryModel AddDirectory(
        DirectoryModel? parent,
        string name
    )
    {
        // Idempotence
        DirectoryModel? existingDir = (parent?.Children ?? RootDirectory)
            .FirstOrDefault(d => d.TargetName == name);

        if (existingDir is not null)
        {
            return existingDir;
        }

        DirectoryModel newDir = new()
        {
            TargetName = name,
            Parent = parent,
            Children = [],
        };

        (parent?.Children ?? RootDirectory).Add(newDir);

        return newDir;
    }

    /// <summary>
    /// Renames the given <see cref="DirectoryModel"/> and updates the target paths of all files within that
    /// directory and its subdirectories accordingly.
    /// </summary>
    /// <param name="d">Directory to rename</param>
    /// <param name="newName">New name for the directory.</param>
    public void RenameDirectory(DirectoryModel d, string newName)
    {
        string origPath = d.Path;
        d.TargetName = newName;
        string newPath = d.Path;

        foreach (GP4FileModel file in Files.Files)
        {
            if (file.TargetPath.StartsWith(origPath))
            {
                file.TargetPath = newPath + file.FileName;
            }
        }
    }

    /// <summary>
    /// Deletes the given <see cref="DirectoryModel"/> and all its child directories and files from the project.
    /// </summary>
    /// <param name="d">Directory</param>
    public void DeleteDirectory(DirectoryModel d)
    {
        string path = d.Path;
        List<GP4FileModel> deleteQueue = [];

        // This covers all children files, too.
        foreach (GP4FileModel f in Files.Files)
        {
            if (f.TargetPath.StartsWith(path))
            {
                deleteQueue.Add(f);
            }
        }

        foreach (GP4FileModel f in deleteQueue)
        {
            Files.Files.Remove(f);
        }

        RootDirectory.Remove(d);
        DeleteDirectories(d);
    }

    /// <summary>
    /// Recursively deletes the given <see cref="DirectoryModel"/> and all its child directories from the project.
    /// </summary>
    /// <param name="dir">Directory</param>
    private static void DeleteDirectories(DirectoryModel dir)
    {
        dir.Parent?.Children.Remove(dir);

        dir.Parent = null;

        // Work on a copy of the children so we can modify the original list
        foreach (DirectoryModel d2 in dir.Children.ToList())
        {
            DeleteDirectories(d2);
        }

        dir.Children.Clear();
    }

    #endregion Directory Management

    #region Project Type Management

    /// <summary>
    /// Sets the volume type of the project to the specified <see cref="VOLUME_TYPE"/>.
    /// </summary>
    /// <remarks>
    ///     Notes:
    ///     <list type="bullet">
    ///         <item>
    ///             This method updates the volume type and adjusts related properties accordingly to ensure
    ///             the project is valid.
    ///         </item>
    ///         <item>
    ///             If the specified type is the same as the current type, no changes are made.
    ///         </item>
    ///         <item>Examples include:
    ///             <list type="bullet">
    ///                 <item>
    ///                     Changing the type to a <see cref="VOLUME_TYPE.PKGPS4App"/> will create PlayGo data.
    ///                 </item>
    ///                 <item>
    ///                     Changing the type to a <see cref="VOLUME_TYPE.PKGPS4ACNoData"/> will create an
    ///                     entitlement key.
    ///                 </item>
    ///             </list>    
    ///         </item>
    ///     </list>
    /// </remarks>
    /// <param name="type">The new volume type for the project</param>
    public void SetType(VOLUME_TYPE type)
    {
        if (Volume.VolumeType is not null && type == Volume.Type)
        {
            return;
        }

        switch (type)
        {
            case VOLUME_TYPE.PKGPS4App:

                Volume.Package.EntitlementKey = null;
                Volume.Package.StorageType = "digital50";
                Volume.Package.ApplicationType = "full";

                Volume.ChunkInfo = new ChunkInfoModel
                {
                    Chunks = [
                        new()
                        {
                            ID = 0,
                            LayerNumber = 0,
                            Label = "Chunk #0",
                        }
                    ],
                    ChunkCount = 1,
                    Scenarios = new ScenariosModel
                    {
                        DefaultID = 0,
                        Scenarios = [
                            new()
                            {
                                ID = 0,
                                Type = "sp",
                                InitialChunkCount = 1,
                                Label = "Scenario #0",
                                Chunks = "0",
                            }
                        ]
                    },
                    ScenarioCount = 1
                };

                break;

            case VOLUME_TYPE.PKGPS4ACData:
            case VOLUME_TYPE.PKGPS4ACNoData:

                Volume.Package.EntitlementKey = "00000000000000000000000000000000";
                Volume.Package.StorageType = null;
                Volume.Package.ApplicationType = null;
                Volume.ChunkInfo = null;

                break;

            default:
                throw new Exception($"The volume type '{type}' is not supported.");
        }

        Volume.Type = type;
    }

    #endregion Project Type Management

    #endregion Public Static Methods

    #region Private Static Methods

    /// <summary>
    /// Recursively sets the parent directory for each directory in the given list of directories.
    /// </summary>
    /// <param name="dirs">Directories To Link</param>
    /// <param name="parent">Parent Directory</param>
    private static void SetParent(
        List<DirectoryModel> dirs,
        DirectoryModel? parent
    )
    {
        foreach (DirectoryModel dir in dirs)
        {
            if (dir.TargetName is null)
            {
                throw new InvalidDataException("A GP4 directory is missing its target name.");
            }

            dir.Parent = parent;

            SetParent(dir.Children, dir);
        }
    }

    #endregion Private Static Methods

}
