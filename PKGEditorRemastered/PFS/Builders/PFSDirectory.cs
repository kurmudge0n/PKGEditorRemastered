using PKGEditorRemastered.PFS.Models;
using System.Collections.Generic;
using System.Linq;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a Directory in a PlayStation File System Image Builder
/// </summary>
public class PFSDirectory : PFSNode
{

    #region Properties

    /// <summary>
    /// The Total Size in Bytes of the Directory Entries
    /// </summary>
    public override long Size
    {
        get => DirectoryEntries.Sum(d => d.Size);
    }

    /// <summary>
    /// All the Directories in This Directory and Subdirectories
    /// </summary>
    public List<PFSDirectory> AllChildrenDirs
    {
        get => [.. Dirs, .. Dirs.SelectMany(directory => directory.AllChildrenDirs)];
    }

    /// <summary>
    /// All the Files in This Directory and Subdirectories
    /// </summary>
    public List<PFSFile> AllChildrenFiles
    {
        get => [.. Files, .. AllChildrenDirs.SelectMany(directory => directory.Files)];
    }

    /// <summary>
    /// All the Directories and Files in This <see cref="PFSDirectory"/> and Its Subdirectories
    /// </summary>
    public List<PFSNode> AllChildren
    {
        get => [.. AllChildrenDirs, .. AllChildrenFiles];
    }

    /// <summary>
    /// The Directory Entries Describing the Nodes in This <see cref = "PFSDirectory" />
    /// </summary>
    public List<PFSDirectoryEntryModel> DirectoryEntries { get; set; } = [];

    /// <summary>
    /// The Files in This <see cref="PFSDirectory"/>
    /// </summary>
    public List<PFSFile> Files { get; set; } = [];

    /// <summary>
    /// The Directories in This <see cref="PFSDirectory"/>
    /// </summary>
    public List<PFSDirectory> Dirs { get; set; } = [];

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the File at the Given Path Relative to This Directory
    /// </summary>
    /// <remarks>
    /// For example, to get a file named "b" in a directory called "a" in this directory,
    /// you'd pass in "a/b".
    /// </remarks>
    /// <param name="path">Relative File Path</param>
    /// <returns>The <see cref="PFSFile"/>, or <see langword="null"/> if it cannot be found.</returns>
    public PFSFile? GetPFSFile(string path)
    {
        string[] breadcrumbs = path.Split('/');

        if (breadcrumbs.Length == 1)
        {
            return Files.Find(file => file.Name == path);
        }

        PFSDirectory? directory = Dirs.Find(child => child.Name == breadcrumbs[0]);

        return directory?.GetPFSFile(path[(path.IndexOf('/') + 1)..]);
    }

    #endregion Public Methods

}
