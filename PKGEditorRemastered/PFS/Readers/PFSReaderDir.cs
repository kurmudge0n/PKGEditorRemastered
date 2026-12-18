namespace PKGEditorRemastered.PFS.Readers;

/// <summary>
/// Represents a directory in a PFS image.
/// </summary>
public class PFSReaderDir : PFSReaderNode
{

    #region Fields

    /// <summary>
    /// Children
    /// </summary>
    public List<PFSReaderNode> Children = [];

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Get
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>PFS Reader Node, or <see langword="null"/> if the name is not present</returns>
    public PFSReaderNode? Get(
        string name
    )
    {
        return Children.FirstOrDefault(child => child.Name == name);
    }

    /// <summary>
    /// Get Path
    /// </summary>
    /// <param name="name">Name</param>
    /// <returns>PFS Reader Node, or <see langword="null"/> if the path is not present</returns>
    public PFSReaderNode? GetPath(
        string name
    )
    {
        string[] breadcrumbs = name.Split('/');
        PFSReaderNode? node = this;
        int breadcrumbIndex = 0;

        while (node is not null && breadcrumbIndex < breadcrumbs.Length)
        {
            node = (node as PFSReaderDir)?.Get(breadcrumbs[breadcrumbIndex]);

            breadcrumbIndex++;
        }

        if (breadcrumbIndex < breadcrumbs.Length)
        {
            return null;
        }

        return node;
    }

    /// <summary>
    /// Get All Files
    /// </summary>
    /// <returns>I Enumerable&lt;PFS Reader File&gt; Result</returns>
    public IEnumerable<PFSReaderFile> GetAllFiles()
    {
        foreach (PFSReaderNode n in Children)
        {
            if (n is PFSReaderFile f)
            {
                yield return f;
            }

            if (n is PFSReaderDir d)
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
