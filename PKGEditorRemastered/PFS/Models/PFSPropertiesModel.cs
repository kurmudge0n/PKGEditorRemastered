using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PFS.Builders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PKGEditorRemastered.PFS.Models;

/// <summary>
/// A Data Structure Representing Everything Configurable in a PFS Image Which Gets Fed to a PFSBuilder
/// </summary>
public class PFSPropertiesModel
{

    #region Properties

    /// <summary>
    /// The Root PFS Directory
    /// </summary>
    public required PFSDirectory Root { get; set; }

    /// <summary>
    /// File Time
    /// </summary>
    /// <remarks>
    /// The value represents a file time in 100-nanosecond intervals since January 1, 1601 UTC (epoch date).
    /// </remarks>
    public long FileTime { get; set; }

    /// <summary>
    /// Block Size
    /// </summary>
    public uint BlockSize { get; set; }

    /// <summary>
    /// Minimum Number of Blocks to Allocate for the PFS Image
    /// </summary>
    public uint MinimumBlocks { get; set; }

    /// <summary>
    /// PFS Image Encryption Flag
    /// </summary>
    public bool Encrypt { get; set; }

    /// <summary>
    /// Indicates Item Is Signed
    /// </summary>
    public bool Sign { get; set; }

    /// <summary>
    /// PlayStation File System Encryption Key
    /// </summary>
    public byte[]? EKPFS { get; set; }

    /// <summary>
    /// Seed Data Byte Array
    /// </summary>
    public byte[]? Seed { get; set; }

    #endregion Properties

    #region Public Static Methods

    /// <summary>
    /// Generates a <see cref="PFSPropertiesModel"/> Object for the Inner PlayStation File System Image of a
    /// PKG with the Given Properties
    /// </summary>
    /// <param name="props">PKG Properties</param>
    /// <returns>Inner PFS Properties</returns>
    public static PFSPropertiesModel MakeInnerPFSProps(PKG.Models.PKGPropertiesModel props)
    {
        // Add the keystone file to the root directory if it doesn't exist and the volume type is PKGPS4App.
        if (
            props.VolumeType == VOLUME_TYPE.PKGPS4App
            && props.RootDirectory.GetPFSFile($"{Constants.DIRECTORY_SCE_SYS}/{Constants.FILE_KEYSTONE}") is null
        )
        {
            AddFile(
                props.RootDirectory,
                Constants.DIRECTORY_SCE_SYS,
                Constants.FILE_KEYSTONE,
                Utilities.CreateKeystone(props.Passcode)
            );
        }

        return new PFSPropertiesModel()
        {
            Root = props.RootDirectory,
            BlockSize = Constants.HEX_10000,

            // Hack: allocate a minimum of 5.5MiB of blocks for GP
            MinimumBlocks = props.VolumeType == VOLUME_TYPE.PKGPS4App
                ? 0x55u
                : 0,

            Encrypt = false,
            Sign = false,
            FileTime = GetTimeStamp(props),
        };
    }

    /// <summary>
    /// Generates a <see cref="PFSPropertiesModel"/> Object for the Outer PlayStation File System Image of a PKG
    /// with the Given Properties
    /// </summary>
    /// <param name="props">PKG Properties</param>
    /// <param name="innerPFSImage">Inner PlayStation File System Image</param>
    /// <param name="ekpfs">PlayStation File System Encryption Key</param>
    /// <param name="encrypt">Encrypt PlayStation File System Flag</param>
    /// <returns>Outer PlayStation File System Properties</returns>
    public static PFSPropertiesModel MakeOuterPFSProps(
        PKG.Models.PKGPropertiesModel props,
        PFSBuilder innerPFSImage,
        byte[] ekpfs,
        bool encrypt = true
    )
    {
        PFSDirectory pfsRoot = new();

        pfsRoot.Files.Add(
            new PFSFile(innerPFSImage)
            {
                Parent = pfsRoot
            }
        );

        return new()
        {
            Root = pfsRoot,
            BlockSize = Constants.HEX_10000,
            Encrypt = encrypt,
            Sign = true,
            EKPFS = ekpfs,

            // Note: The seed is not used for outer PFS images, but we still need to set it to a non-null value to
            // avoid null reference exceptions in the PFSBuilder.
            Seed = new byte[16],
            FileTime = GetTimeStamp(props),
        };
    }

    /// <summary>
    /// Builds a PlayStation File System Tree From a GP4 Project
    /// </summary>
    /// <param name="proj">GP4 Project</param>
    /// <param name="projDir">GP4 Project Directory</param>
    /// <returns>The root <see cref="PFSDirectory"/> containing the project directories and files.</returns>
    public static PFSDirectory BuildPFSTree(GP4.GP4Project proj, string projDir)
    {
        PFSDirectory retVal = new();

        AddDirectories(retVal, proj.RootDirectory);

        foreach (GP4FileModel f in proj.Files.Files)
        {
            int lastSlash = f.TargetPath.LastIndexOf('/') + 1;
            string name = f.TargetPath[lastSlash..];
            string source = Path.Combine(projDir, f.SourcePath);

            PFSDirectory parent = lastSlash == 0
                ? retVal
                : ResolveDirectory(f.TargetPath[..(lastSlash - 1)], retVal);

            parent.Files.Add(
                new PFSFile(source)
                {
                    Parent = parent,
                    Name = name,
                }
            );
        }

        return retVal;
    }

    #endregion Public Static Methods

    #region Private Static Methods

    /// <summary>
    /// Gets the Unix Timestamp From the Specified Package Properties
    /// </summary>
    /// <param name="props">PKG Properties</param>
    /// <returns>The timestamp represented as the number of seconds since the Unix epoch.</returns>
    private static long GetTimeStamp(PKG.Models.PKGPropertiesModel props)
    {
        return new DateTimeOffset(props.TimeStamp).ToUnixTimeSeconds();
    }

    /// <summary>
    /// Adds a File with the Specified Name and Data to the Directory Resolved From the Supplied Path
    /// </summary>
    /// <param name="pfsRoot">PlayStation File System Root Directory</param>
    /// <param name="path">Target Directory Path</param>
    /// <param name="name">File Name</param>
    /// <param name="data">File Contents</param>
    private static void AddFile(
        PFSDirectory pfsRoot,
        string path,
        string name,
        byte[] data
    )
    {
        PFSDirectory dir = ResolveDirectory(path, pfsRoot);

        dir.Files.Add(
            new PFSFile(s =>
                s.Write(data, 0, data.Length),
                name,
                data.Length
            )
            {
                Parent = dir
            }
        );
    }

    /// <summary>
    /// Resolves a Slash-Separated Directory Path to a <see cref="PFSDirectory"/> Object Starting From the
    /// Specified Root Directory
    /// </summary>
    /// <param name="name">Slash-Separated Directory Path</param>
    /// <param name="pfsRoot">PlayStation File System Root Directory</param>
    /// <returns>The <see cref="PFSDirectory"/> identified by the specified path.</returns>
    private static PFSDirectory ResolveDirectory(string name, PFSDirectory pfsRoot)
    {
        PFSDirectory retVal = pfsRoot;

        foreach (string crumb in name.Split('/'))
        {
            retVal = retVal.Dirs.First(directory => directory.Name == crumb);
        }

        return retVal;
    }

    /// <summary>
    /// Recursively Adds GP4 Directories and Their Descendants to the Specified PlayStation File System Parent Directory
    /// </summary>
    /// <param name="pfsParentDirectory">PlayStation File System Parent Directory</param>
    /// <param name="gp4Directories">GP4 Directory Models</param>
    private static void AddDirectories(PFSDirectory pfsParentDirectory, List<DirectoryModel> gp4Directories)
    {
        foreach (DirectoryModel dirModel in gp4Directories)
        {
            PFSDirectory dir = new()
            {
                Name = dirModel.TargetName,
                Parent = pfsParentDirectory
            };

            pfsParentDirectory.Dirs.Add(dir);
            AddDirectories(dir, dirModel.Children);
        }
    }

    #endregion Private Static Methods

}
