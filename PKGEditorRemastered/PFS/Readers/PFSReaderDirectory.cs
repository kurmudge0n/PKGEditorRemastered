using System.Collections.Generic;
using System.Linq;

namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a Directory in a PFS Image
/// </summary>
public class PFSReaderDirectory : PFSReaderNode
{

    #region Fields

    /// <summary>
    /// Children of this Directory
    /// </summary>
    public List<PFSReaderNode> Children = [];

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Retrieves a Child Node by Name
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>PFS Reader Node, or <see langword="null"/> if the name is not present</returns>
    public PFSReaderNode? GetChildNodeByName(string name)
    {
        return Children.FirstOrDefault(child => child.Name == name);
    }

    /// <summary>
    /// Retrieves a Node from Path
    /// </summary>
    /// <param name="path">Path</param>
    /// <returns>A node; or <see langword="null"/> if the node is not present in the path</returns>
    public PFSReaderNode? GetChildNodeFromPath(string path)
    {
        PFSReaderNode? retVal = this;

        string[] breadcrumbs = path.Split('/');
        int breadcrumbIndex = 0;

        // Traverse the breadcrumbs to find the node
        while (retVal is not null && breadcrumbIndex < breadcrumbs.Length)
        {
            retVal = (retVal as PFSReaderDirectory)?.GetChildNodeByName(breadcrumbs[breadcrumbIndex]);

            breadcrumbIndex++;
        }

        if (breadcrumbIndex < breadcrumbs.Length)
        {
            return null;
        }

        return retVal;
    }

    /// <summary>
    /// Retrieves All Files in This Directory and its Subdirectories
    /// </summary>
    /// <returns>A collection of files.</returns>
    public IEnumerable<PFSReaderFile> GetAllFiles()
    {
        foreach (PFSReaderNode n in Children)
        {
            if (n is PFSReaderFile f)
            {
                yield return f;
            }

            if (n is PFSReaderDirectory d)
            {
                foreach (PFSReaderFile x in d.GetAllFiles())
                {
                    yield return x;
                }
            }
        }
    }

    #endregion Public Methods

}
