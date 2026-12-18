using Microsoft.UI.Xaml.Controls;
using PKGEditorRemastered.PKGEditor.Models;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Native Windows folder tree with expandable image roots and directories.
/// </summary>
public sealed partial class DirectoryTreeView : View
{

    #region Fields

    /// <summary>
    /// Detached image roots.
    /// </summary>
    private IReadOnlyList<PFSBrowserDirectoryModel> _roots = [];

    /// <summary>
    /// Native nodes mapped to detached directories.
    /// </summary>
    private readonly Dictionary<TreeViewNode, PFSBrowserDirectoryModel> _nodes = [];

    /// <summary>
    /// Directory nodes used for programmatic selection.
    /// </summary>
    private readonly Dictionary<PFSBrowserDirectoryModel, TreeViewNode> _directoryNodes = [];

    /// <summary>
    /// Whether Image Roots Represent Package Images
    /// </summary>
    private bool _isPackage;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Selected directory.
    /// </summary>
    internal PFSBrowserDirectoryModel? SelectedDirectory { get; private set; }

    /// <summary>
    /// Tree selection notification.
    /// </summary>
    public event EventHandler? SelectionChanged;

    #endregion Properties

    #region Internal Methods

    /// <summary>
    /// Rebuilds the tree for a new snapshot.
    /// </summary>
    /// <param name="roots">Image Roots</param>
    /// <param name="isPackage">Whether Roots Are Package Images</param>
    internal void SetRoots(
        IReadOnlyList<PFSBrowserDirectoryModel> roots,
        bool isPackage = false
    )
    {
        _roots = roots;

        _isPackage = isPackage;

        Populate();
    }

    /// <summary>
    /// Selects a directory and expands its ancestors.
    /// </summary>
    /// <param name="directory">Directory To Select</param>
    internal void SelectDirectory(
        PFSBrowserDirectoryModel directory
    )
    {
        if (Handler?.PlatformView is TreeView tree)
        {
            if (_directoryNodes.TryGetValue(directory, out TreeViewNode? node))
            {
                TreeViewNode? ancestor = node.Parent;

                while (ancestor is not null)
                {
                    ancestor.IsExpanded = true;

                    ancestor = ancestor.Parent;
                }

                tree.SelectedNode = node;
            }
        }
    }

    #endregion Internal Methods

    #region Protected Methods

    /// <summary>
    /// Populates the native control after handler creation.
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        Populate();
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Builds native image and directory tree nodes.
    /// </summary>
    private void Populate()
    {
        if (Handler?.PlatformView is not TreeView tree)
        {
            return;
        }

        tree.SelectionChanged -= OnSelectionChanged;

        tree.RootNodes.Clear();
        _nodes.Clear();
        _directoryNodes.Clear();

        SelectedDirectory = null;

        foreach (PFSBrowserDirectoryModel root in _roots)
        {
            TreeViewNode node;

            if (_isPackage)
            {
                node = new TreeViewNode { Content = root.DisplayName, IsExpanded = true };

                _nodes.Add(node, root);
                node.Children.Add(CreateNode(root, "uroot"));
            }
            else
            {
                node = CreateNode(root);

                node.IsExpanded = true;
            }

            tree.RootNodes.Add(node);
        }

        tree.SelectionChanged += OnSelectionChanged;
    }

    /// <summary>
    /// Builds one directory subtree.
    /// </summary>
    /// <param name="directory">Directory Snapshot</param>
    /// <param name="displayName">Optional Display Name</param>
    /// <returns>Native Tree Node</returns>
    private TreeViewNode CreateNode(
        PFSBrowserDirectoryModel directory,
        string? displayName = null
    )
    {
        TreeViewNode node = new() { Content = displayName ?? directory.DisplayName };

        _nodes.Add(node, directory);
        _directoryNodes.Add(directory, node);

        foreach (PFSBrowserDirectoryModel child in directory.Children)
        {
            node.Children.Add(CreateNode(child));
        }

        return node;
    }

    /// <summary>
    /// Updates the detached selection and notifies the browser.
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="e">Selection Arguments</param>
    private void OnSelectionChanged(
        TreeView sender,
        TreeViewSelectionChangedEventArgs e
    )
    {
        if (
            sender.SelectedNode is TreeViewNode node
            && _nodes.TryGetValue(node, out PFSBrowserDirectoryModel? directory)
        )
        {
            SelectedDirectory = directory;

            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    #endregion Private Methods

}
