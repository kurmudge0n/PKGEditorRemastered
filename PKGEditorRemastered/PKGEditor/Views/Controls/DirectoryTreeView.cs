using Microsoft.Maui.Controls;
using Microsoft.UI.Xaml.Controls;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Generic;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Native Windows Folder Tree with Expandable Image Roots and Directories
/// </summary>
public sealed partial class DirectoryTreeView : View
{

    #region Fields

    /// <summary>
    /// Detached Image Roots
    /// </summary>
    private IReadOnlyList<PFSBrowserDirectoryModel> _roots = [];

    /// <summary>
    /// Native Nodes Mapped to Detached Directories
    /// </summary>
    private readonly Dictionary<TreeViewNode, PFSBrowserDirectoryModel> _nodes = [];

    /// <summary>
    /// Directory Nodes Used for Programmatic Selection
    /// </summary>
    private readonly Dictionary<PFSBrowserDirectoryModel, TreeViewNode> _directoryNodes = [];

    /// <summary>
    /// Whether Image Roots Represent Package Images
    /// </summary>
    private bool _isPackage;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Selected Directory
    /// </summary>
    internal PFSBrowserDirectoryModel? SelectedDirectory { get; private set; }

    /// <summary>
    /// Tree Selection Notification
    /// </summary>
    public event EventHandler? SelectionChanged;

    #endregion Properties

    #region Internal Methods

    /// <summary>
    /// Rebuilds the Tree for a New Snapshot
    /// </summary>
    /// <param name="roots">Image Roots</param>
    /// <param name="isPackage">Whether Roots Are Package Images</param>
    internal void SetRoots(IReadOnlyList<PFSBrowserDirectoryModel> roots, bool isPackage = false)
    {
        _roots = roots;

        _isPackage = isPackage;

        Populate();
    }

    /// <summary>
    /// Selects a Directory and Expands Its Ancestors
    /// </summary>
    /// <param name="directory">Directory To Select</param>
    internal void SelectDirectory(PFSBrowserDirectoryModel directory)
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
    /// Populates the Native Control After Handler Creation
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        Populate();
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Builds Native Image and Directory Tree Nodes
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
                node.Children.Add(CreateNode(root, Constants.DIRECTORY_UROOT));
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
    /// Builds One Directory Subtree
    /// </summary>
    /// <param name="directory">Directory Snapshot</param>
    /// <param name="displayName">Optional Display Name</param>
    /// <returns>Native Tree Node</returns>
    private TreeViewNode CreateNode(PFSBrowserDirectoryModel directory, string? displayName = null)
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
    /// Updates the Detached Selection and Notifies the Browser
    /// </summary>
    /// <param name="sender">Native Tree</param>
    /// <param name="e">Selection Arguments</param>
    private void OnSelectionChanged(TreeView sender, TreeViewSelectionChangedEventArgs e)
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
