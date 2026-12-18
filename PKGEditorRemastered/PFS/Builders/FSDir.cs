using PKGEditorRemastered.PFS.Models;

namespace PKGEditorRemastered.PFS.Builders;

/// <summary>
/// Represents a directory in a PFS image builder.
/// </summary>
public class FSDir : FSNode
{

    #region Fields

    /// <summary>
    /// The directories in this directory.
    /// </summary>
    public List<FSDir> Dirs = [];

    /// <summary>
    /// The files in this directory.
    /// </summary>
    public List<FSFile> Files = [];

    /// <summary>
    /// The dirents describing the nodes in this directory.
    /// </summary>
    public List<PFSDirentModel> Dirents = [];

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the total size of the directory entries.
    /// </summary>
    /// <value>The serialized directory size in bytes.</value>
    public override long Size
    {
        get { return Dirents.Sum(d => d.EntSize); }
    }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Gets all the dirs and files in this directory and subdirectories.
    /// </summary>
    /// <returns>all the dirs and files in this directory and subdirectories</returns>
    public List<FSNode> GetAllChildren()
    {
        List<FSNode> retVal = [.. GetAllChildrenDirs()];

        retVal.AddRange(GetAllChildrenFiles());

        return retVal;
    }

    /// <summary>
    /// Gets all the dirs in this directory and subdirectories.
    /// </summary>
    /// <returns>all the dirs in this directory and subdirectories</returns>
    public List<FSDir> GetAllChildrenDirs()
    {
        List<FSDir> retVal = [.. Dirs];

        foreach (FSDir directory in Dirs)
        {
            foreach (FSDir child in directory.GetAllChildrenDirs())
            {
                retVal.Add(child);
            }
        }

        return retVal;
    }

    /// <summary>
    /// Gets all the files in this directory and subdirectories.
    /// </summary>
    /// <returns>all the files in this directory and subdirectories</returns>
    public List<FSFile> GetAllChildrenFiles()
    {
        List<FSFile> retVal = [.. Files];

        foreach (FSDir directory in GetAllChildrenDirs())
        {
            foreach (FSFile file in directory.Files)
            {
                retVal.Add(file);
            }
        }

        return retVal;
    }

    /// <summary>
    /// Gets the file at the given path relative to this directory.
    ///
    /// For example, to get a file named "b" in a directory called "a" in this directory,
    /// you'd pass in "a/b".
    /// </summary>
    /// <param name="path">Relative path to the desired file</param>
    /// <returns>The file, or <see langword="null"/> if it cannot be found</returns>
    public FSFile? GetFile(
        string path
    )
    {
        string[] breadcrumbs = path.Split('/');

        if (breadcrumbs.Length == 1)
        {
            return Files.Find(file => file.Name == path);
        }

        FSDir? directory = Dirs.Find(child => child.Name == breadcrumbs[0]);

        return directory?.GetFile(path[(path.IndexOf('/') + 1)..]);
    }

    #endregion Public Methods

}
