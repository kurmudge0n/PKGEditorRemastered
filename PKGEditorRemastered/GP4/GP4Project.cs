using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace PKGEditorRemastered.GP4;

/// <summary>
/// Represents a GP4 Project, Which Is an XML File Used to Describe the Contents and Structure of
/// a PlayStation Package (PKG) File
/// </summary>
[XmlRoot(ElementName = "psproject")]
public class GP4Project
{

    #region Properties

    /// <summary>
    /// The Format of the GP4 Project
    /// </summary>
    /// <remarks>
    /// This is typically "gp4" for GP4 projects.
    /// </remarks>
    [XmlAttribute("fmt")]
    public string? Format;

    /// <summary>
    /// The Version of the GP4 Project
    /// </summary>
    /// <remarks>
    /// This is typically an integer value representing the version of the GP4 format.
    /// </remarks>
    [XmlAttribute("version")]
    public int Version;

    /// <summary>
    /// The Volume Information for the GP4 Project, Which Includes Details About the Package Type,
    /// </summary>
    [XmlElement(ElementName = "volume")]
    public required VolumeModel Volume;

    /// <summary>
    /// The List of Files Included in the GP4 Project, Represented by a FilesModel Object
    /// </summary>
    [XmlElement(ElementName = "files")]
    public required FilesModel Files;

    /// <summary>
    /// The Root Directories of the GP4 Project, Represented as a List of DirectoryModel Objects
    /// </summary>
    [XmlArrayItem(Type = typeof(DirectoryModel), ElementName = "dir")]
    [XmlArray(ElementName = "rootdir")]
    public List<DirectoryModel> RootDirectory = [];

    #endregion Properties

    #region Public Static Methods

    #region GP4Project Utilities

    /// <summary>
    /// Creates a New Blank <see cref="GP4Project"/> with Default Values for the Specified <see cref="VOLUME_TYPE"/>
    /// </summary>
    /// <param name="type">Volume Type</param>
    /// <returns>
    /// A new blank <see cref="GP4Project"/> with default values for the specified <see cref="VOLUME_TYPE"/>.
    /// </returns>
    public static GP4Project Create(VOLUME_TYPE type)
    {
        GP4Project retVal = new()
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
                    Passcode = Constants.DEFAULT_CODE_KEY
                }
            }
        };

        retVal.SetType(type);

        return retVal;
    }

    /// <summary>
    /// Writes the Given <see cref="GP4Project"/> to the Specified <see cref="Stream"/> in XML Format
    /// </summary>
    /// <param name="project">GP4 Project</param>
    /// <param name="stream">Stream</param>
    public static void WriteTo(GP4Project project, Stream stream)
    {
        XmlSerializer mySerializer = new(typeof(GP4Project));

        mySerializer.Serialize(stream, project);
    }

    /// <summary>
    /// Reads a <see cref="GP4Project"/> From the Specified <see cref="Stream"/>
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>A deserialized <see cref="GP4Project"/> object.</returns>
    public static GP4Project ReadFrom(Stream stream)
    {
        XmlSerializer mySerializer = new(typeof(GP4Project));

        GP4Project retVal = mySerializer.Deserialize(stream) as GP4Project
            ?? throw new InvalidDataException("The GP4 project is missing.");

        if (
            retVal.Volume is null
            || retVal.Volume.Package is null
            || retVal.Files is null
        )
        {
            throw new InvalidDataException("The GP4 project is missing its volume, package, or file list.");
        }

        if (retVal.Volume.ChunkInfo is { ScenariosInfo.Count: 0 } chunkInfo)
        {
            chunkInfo.ScenariosInfo = null;
        }

        // Fix up the directory tree by linking each child to its parent.
        SetParentForDirectories(retVal.RootDirectory, null);

        // We want each file entry to have an explicit path to simplify later code.
        foreach (GP4FileModel file in retVal.Files.Files)
        {
            if (file.TargetPath is null)
            {
                throw new InvalidDataException("A GP4 file is missing its target path.");
            }

            file.OriginalPath ??= file.SourcePath;
        }

        // An entitlement key is required for AC PKGs. So here we ensure that one exists.
        if (
            retVal.Volume.Package.EntitlementKey is null
            && (
                retVal.Volume.Type == VOLUME_TYPE.PKGPS4ACData
                || retVal.Volume.Type == VOLUME_TYPE.PKGPS4ACNoData
            )
        )
        {
            retVal.Volume.Package.EntitlementKey = Constants.DEFAULT_CODE_KEY;
        }

        return retVal;
    }

    #endregion GP4Project Utilities

    #region File Management

    /// <summary>
    /// Renames the Given <see cref="GP4FileModel"/> and Updates Its Target Path Accordingly
    /// </summary>
    /// <param name="file">File</param>
    /// <param name="newName">New Name</param>
    public static void RenameFile(GP4FileModel file, string newName)
    {
        file.TargetPath = file.DirName + newName;
    }

    /// <summary>
    /// Deletes the Given <see cref="GP4FileModel"/> From the Project
    /// </summary>
    /// <param name="file">File</param>
    public void DeleteFile(GP4FileModel file)
    {
        _ = Files.Files.Remove(file);
    }

    #endregion File Management

    #region Directory Management

    /// <summary>
    /// Creates a New <see cref="DirectoryModel"/> Under the Given Parent Directory with the Given Name
    /// </summary>
    /// <param name="parent">Parent Directory</param>
    /// <param name="name">New Directory Name</param>
    /// <returns>The new directory</returns>
    public DirectoryModel AddDirectory(DirectoryModel? parent, string name)
    {
        // Check if a directory with the same name already exists under the parent directory
        DirectoryModel? existingDir = (parent?.Children ?? RootDirectory)
            .FirstOrDefault(d => d.TargetName == name);

        if (existingDir is not null)
        {
            return existingDir;
        }

        DirectoryModel retVal = new()
        {
            TargetName = name,
            Parent = parent,
            Children = [],
        };

        (parent?.Children ?? RootDirectory).Add(retVal);

        return retVal;
    }

    /// <summary>
    /// Renames the Given <see cref="DirectoryModel"/> and Updates the Target Paths of All Files Within That
    /// Directory and Its Subdirectories Accordingly
    /// </summary>
    /// <param name="directory">Directory to rename</param>
    /// <param name="newName">New name for the directory.</param>
    public void RenameDirectory(DirectoryModel directory, string newName)
    {
        string origPath = directory.Path;
        directory.TargetName = newName;
        string newPath = directory.Path;

        foreach (GP4FileModel file in Files.Files)
        {
            if (file.TargetPath.StartsWith(origPath))
            {
                file.TargetPath = newPath + file.FileName;
            }
        }
    }

    /// <summary>
    /// Deletes the Given <see cref="DirectoryModel"/> and All Its Child Directories and Files From the Project
    /// </summary>
    /// <param name="directory">Directory</param>
    public void DeleteDirectoryAndChildren(DirectoryModel directory)
    {
        string path = directory.Path;
        List<GP4FileModel> deleteQueue = [];

        // This covers all children files, too.
        foreach (GP4FileModel file in Files.Files)
        {
            if (file.TargetPath.StartsWith(path))
            {
                deleteQueue.Add(file);
            }
        }

        foreach (GP4FileModel f in deleteQueue)
        {
            _ = Files.Files.Remove(f);
        }

        _ = RootDirectory.Remove(directory);
        DeleteDirectoryAndChildDirectories(directory);
    }

    /// <summary>
    /// Recursively Deletes the Given <see cref="DirectoryModel"/> and All Its Child Directories From the Project
    /// </summary>
    /// <param name="directory">Directory</param>
    private static void DeleteDirectoryAndChildDirectories(DirectoryModel directory)
    {
        _ = directory.Parent?.Children.Remove(directory);

        directory.Parent = null;

        // Work on a copy of the children so we can modify the original list
        foreach (DirectoryModel childDirectory in directory.Children.ToList())
        {
            DeleteDirectoryAndChildDirectories(childDirectory);
        }

        directory.Children.Clear();
    }

    #endregion Directory Management

    #region Project Type Management

    /// <summary>
    /// Sets the Volume Type of the Project to the Specified <see cref="VOLUME_TYPE"/>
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

                Volume.Package.EntitlementKey = Constants.DEFAULT_CODE_KEY;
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
    /// Recursively Sets the Parent Directory for Each Directory in the Given List of Directories
    /// </summary>
    /// <param name="directories">Directories To Link</param>
    /// <param name="parent">Parent Directory</param>
    private static void SetParentForDirectories(List<DirectoryModel> directories, DirectoryModel? parent)
    {
        foreach (DirectoryModel directory in directories)
        {
            if (directory.TargetName is null)
            {
                throw new InvalidDataException("A GP4 directory is missing its target name.");
            }

            directory.Parent = parent;

            SetParentForDirectories(directory.Children, directory);
        }
    }

    #endregion Private Static Methods

}
