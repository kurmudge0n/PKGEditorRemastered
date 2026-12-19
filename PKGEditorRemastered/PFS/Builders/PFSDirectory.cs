using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a directory in a PlayStation file system image builder.
/// </summary>
public class PFSDirectory : PFSNode
{

    #region Properties

    /// <summary>
    /// The total size in bytes of the directory entries.
    /// </summary>
    public override long Size
    {
        get => DirectoryEntries.Sum(d => d.EntSize);
    }

    /// <summary>
    /// All the directories in this directory and subdirectories.
    /// </summary>
    public List<PFSDirectory> AllChildrenDirs
    {
        get => [.. Dirs, .. Dirs.SelectMany(directory => directory.AllChildrenDirs)];
    }

    /// <summary>
    /// All the files in this directory and subdirectories.
    /// </summary>
    public List<PFSFile> AllChildrenFiles
    {
        get => [.. Files, .. AllChildrenDirs.SelectMany(directory => directory.Files)];
    }

    /// <summary>
    /// All the directories and files in this <see cref="PFSDirectory"/> and its subdirectories.
    /// </summary>
    public List<PFSNode> AllChildren
    {
        get => [.. AllChildrenDirs, .. AllChildrenFiles];
    }

    /// <summary>
    /// The directory entries describing the nodes in this <see cref = "PFSDirectory" />.
    /// </summary>
    public List<PFSDirectoryEntryModel> DirectoryEntries{ get; set; } = [];

    /// <summary>
    /// The files in this <see cref="PFSDirectory"/>.
    /// </summary>
    public List<PFSFile> Files { get; set; } = [];

    /// <summary>
    /// The directories in this <see cref="PFSDirectory"/>.
    /// </summary>
    public List<PFSDirectory> Dirs { get; set; } = [];

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets the file at the given path relative to this directory.
    /// For example, to get a file named "b" in a directory called "a" in this directory,
    /// you'd pass in "a/b".
    /// </summary>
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
