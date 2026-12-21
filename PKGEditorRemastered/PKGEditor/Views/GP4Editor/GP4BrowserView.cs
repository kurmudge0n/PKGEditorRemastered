using Microsoft.Maui.Controls;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PKGEditor.Enums;
using PKGEditorRemastered.PKGEditor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.GP4Editor;

/// <summary>
/// Caller-Owned GP4 Browser. All Methods and Events Run on the UI Thread. Register
/// <see cref="GP4BrowserViewHandler"/> for This View Before Using It
/// </summary>
/// <remarks>
/// SetRoots refreshes the directory tree; SetItems supplies only files directly in the current
/// directory. A directory change clears those files before raising DirectoryChanged; the caller
/// must then supply the new directory's files. Mutations are performed by the caller, which must
/// refresh roots/items after changes. Null identifies the synthetic Image0 root. Explicit SetRoots
/// and SetItems refreshes may prune selection without a veto; validate drafts before refreshing.
/// DirectoryChanging guards navigation including its automatic list-selection clear; SelectionChanging
/// guards direct list selection. SelectionChanged for the clear precedes DirectoryChanged. Do not start
/// another selection change in a changing callback. Items and selections contain files only.
/// Directory actions identify the tree directory through the action event, not the list.
/// </remarks>
public sealed class GP4BrowserView : View
{

    #region Fields

    private List<DirectoryModel> _roots = [];
    private HashSet<DirectoryModel> _directories = new(ReferenceEqualityComparer.Instance);
    private List<GP4FileModel> _files = [];
    private List<GP4BrowserItem> _items = [];
    private List<GP4BrowserItem> _selection = [];

    #endregion Fields

    #region Properties

    /// <summary>
    /// Selected Directory, or Null for Image0
    /// </summary>
    public DirectoryModel? CurrentDirectory { get; private set; }

    /// <summary>
    /// Immediate Files in the Current Directory
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Current List Selection
    /// </summary>
    public IReadOnlyList<GP4BrowserItem> SelectedItems => _selection.AsReadOnly();

    #endregion Properties

    #region Events

    /// <summary>
    /// Cancelable Directory Navigation, Including the List Selection Clear
    /// </summary>
    public event EventHandler<GP4BrowserDirectoryChangingEventArgs>? DirectoryChanging;

    /// <summary>
    /// Cancelable Direct List Selection Transition
    /// </summary>
    public event EventHandler<GP4BrowserSelectionChangingEventArgs>? SelectionChanging;

    /// <summary>
    /// Reports a Completed Directory Transition
    /// </summary>
    public event EventHandler<GP4BrowserDirectoryChangedEventArgs>? DirectoryChanged;

    /// <summary>
    /// Reports a Completed List Selection Transition
    /// </summary>
    public event EventHandler<GP4BrowserSelectionChangedEventArgs>? SelectionChanged;

    /// <summary>
    /// Requests an Action From the Caller
    /// </summary>
    public event EventHandler<GP4BrowserActionEventArgs>? ActionRequested;

    /// <summary>
    /// Requests Synchronous Validation and Application of a Rename
    /// </summary>
    public event EventHandler<GP4BrowserRenameEventArgs>? RenameRequested;

    /// <summary>
    /// Each Subscribed Callback Is Awaited in Order
    /// </summary>
    /// <remarks>
    /// Exceptions are reported in the control.
    /// </remarks>
    public event Func<GP4BrowserDropEventArgs, Task>? PathsDroppedAsync;

    #endregion Events

    #region Internal Properties

    /// <summary>
    /// Top-Level Directory Models
    /// </summary>
    internal IReadOnlyList<DirectoryModel> Roots => _roots;

    /// <summary>
    /// Width of the Directory Tree
    /// </summary>
    internal double TreeWidth { get; private set; } = 220;

    private GP4BrowserPlatformView? Native => Handler?.PlatformView as GP4BrowserPlatformView;

    #endregion Internal Properties

    #region Public Methods

    /// <summary>
    /// Updates the Width of the Directory Tree
    /// </summary>
    /// <param name="width">Tree Width</param>
    internal void SetTreeWidth(double width)
    {
        TreeWidth = width;

        Native?.UpdateTreeWidth();
    }

    /// <summary>
    /// Rebuilds the Directory Tree From Root Children
    /// </summary>
    /// <remarks>
    /// Duplicate or cyclic nodes are rejected.
    /// </remarks>
    /// <param name="roots">Root Directories</param>
    public void SetRoots(IEnumerable<DirectoryModel> roots)
    {
        ArgumentNullException.ThrowIfNull(roots);
        List<DirectoryModel> snapshot = [.. roots];
        HashSet<DirectoryModel> found = new(ReferenceEqualityComparer.Instance);

        foreach (DirectoryModel root in snapshot)
        {
            ValidateDirectory(root, found);
        }

        _roots = snapshot;
        _directories = found;
        bool changed = CurrentDirectory is not null && !found.Contains(CurrentDirectory);

        if (changed)
        {
            CurrentDirectory = null;
            _files.Clear();
        }

        RebuildItems();
        Native?.RefreshTree();

        if (changed)
        {
            DirectoryChanged?.Invoke(this, new(CurrentDirectory));
        }
    }

    /// <summary>
    /// Selects a Tree Directory, or Null for Image0
    /// </summary>
    /// <remarks>
    /// Returns false if vetoed.
    /// </remarks>
    /// <param name="directory">Directory Or Root</param>
    /// <returns>Whether The Transition Was Accepted</returns>
    public bool SetCurrentDirectory(DirectoryModel? directory)
    {
        if (directory is not null && !_directories.Contains(directory))
        {
            throw new ArgumentException("The directory is not in the current tree.", nameof(directory));
        }

        if (ReferenceEquals(CurrentDirectory, directory))
        {
            Native?.SelectTreeDirectory();
            return true;
        }
        GP4BrowserDirectoryChangingEventArgs changing = new(CurrentDirectory, directory);
        DirectoryChanging?.Invoke(this, changing);

        if (changing.Cancel)
        {
            Native?.SelectTreeDirectory();
            return false;
        }

        CurrentDirectory = directory;
        _files.Clear();
        RebuildItems();
        Native?.SelectTreeDirectory();
        DirectoryChanged?.Invoke(this, new(directory));
        return true;
    }

    /// <summary>
    /// Queues Inline Rename on the Single Selected Item
    /// </summary>
    /// <remarks>A later focus failure is displayed in the browser status area.</remarks>
    /// <returns>False When No Connected Native Control Or Editable Single Selection Exists</returns>
    public bool BeginRename()
    {
        return Native?.BeginRename() ?? false;
    }

    /// <summary>
    /// Replaces Immediate Files for the Current Directory; Folders Appear Only in the Tree
    /// </summary>
    /// <param name="files">Immediate Files</param>
    public void SetItems(IEnumerable<GP4FileModel> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        List<GP4FileModel> snapshot = [.. files];
        string path = CurrentDirectory?.Path ?? string.Empty;
        HashSet<GP4FileModel> seen = new(ReferenceEqualityComparer.Instance);

        foreach (GP4FileModel file in snapshot)
        {
            if (file is null || !seen.Add(file) || !string.Equals(file.DirName, path, StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    "Files must be unique immediate children of the current directory.",
                    nameof(files)
                );
            }
        }

        _files = snapshot;
        RebuildItems();
    }

    /// <summary>
    /// Selects by Model Reference; Returns False If Vetoed and Rejects Items Outside the List
    /// </summary>
    /// <param name="items">Proposed Selection</param>
    /// <returns>Whether The Transition Was Accepted</returns>
    public bool SetSelection(IEnumerable<GP4BrowserItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        HashSet<object> requested = new(ReferenceEqualityComparer.Instance);

        foreach (GP4BrowserItem item in items)
        {
            ArgumentNullException.ThrowIfNull(item);
            _ = requested.Add(item.Model);
        }
        List<GP4BrowserItem> selected = [.. _items.Where(item => requested.Remove(item.Model))];

        if (requested.Count != 0)
        {
            throw new ArgumentException("Selection contains an item outside the current directory.", nameof(items));
        }
        bool accepted = TrySelection(selected);
        Native?.RefreshSelection();
        return accepted;
    }

    #endregion Public Methods

    #region Internal Methods

    /// <summary>
    /// Proposes a List Selection to the Caller
    /// </summary>
    /// <param name="next">Proposed Selection</param>
    /// <returns>Whether Accepted</returns>
    internal bool TrySelection(List<GP4BrowserItem> next)
    {
        if (
            _selection.Count == next.Count
            && _selection.Select(item => item.Model).SequenceEqual(
                next.Select(item => item.Model),
                ReferenceEqualityComparer.Instance
            )
        )
        {
            return true;
        }
        GP4BrowserSelectionChangingEventArgs changing = new(_selection.AsReadOnly(), next.AsReadOnly());
        SelectionChanging?.Invoke(this, changing);

        if (changing.Cancel)
        {
            return false;
        }

        UpdateSelection(next);
        return true;
    }

    /// <summary>
    /// Commits a List Selection
    /// </summary>
    /// <param name="items">Selected Items</param>
    internal void UpdateSelection(IEnumerable<GP4BrowserItem> items)
    {
        List<GP4BrowserItem> next = [.. items];

        if (
            _selection.Count == next.Count
            && _selection.Select(item => item.Model).SequenceEqual(
                next.Select(item => item.Model),
                ReferenceEqualityComparer.Instance
            )
        )
        {
            _selection = next;
            return;
        }

        _selection = next;
        SelectionChanged?.Invoke(this, new(_selection.AsReadOnly()));
    }

    /// <summary>
    /// Requests a Caller Action
    /// </summary>
    /// <param name="action">Requested Action</param>
    /// <returns>Whether A Handler Was Registered</returns>
    internal bool RequestAction(GP4_BROWSER_ACTION action)
    {
        if (ActionRequested is null)
        {
            return false;
        }

        ActionRequested.Invoke(this, new(action, CurrentDirectory, [.. _selection]));
        return true;
    }

    /// <summary>
    /// Requests Validation and Application of a Rename
    /// </summary>
    /// <param name="item">Original Item</param>
    /// <param name="name">Proposed Basename</param>
    /// <returns>Rename Result</returns>
    internal GP4BrowserRenameEventArgs RequestRename(GP4BrowserItem item, string name)
    {
        GP4BrowserRenameEventArgs args = new(item, name);
        RenameRequested?.Invoke(this, args);
        return args;
    }

    /// <summary>
    /// Reports a Drop to Registered Asynchronous Handlers
    /// </summary>
    /// <param name="args">Drop Details</param>
    internal async Task ReportDropAsync(GP4BrowserDropEventArgs args)
    {
        Delegate[] handlers = PathsDroppedAsync?.GetInvocationList() ?? [];

        if (handlers.Length == 0)
        {
            throw new InvalidOperationException("No drop handler is registered.");
        }

        foreach (Func<GP4BrowserDropEventArgs, Task> handler in handlers.Cast<Func<GP4BrowserDropEventArgs, Task>>())
        {
            await handler(args);
        }
    }

    #endregion Internal Methods

    #region Protected Methods

    /// <summary>
    /// Refreshes the Native Browser After Its Handler Changes
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        Native?.RefreshTree();
        Native?.RefreshItems();
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Checks the Supplied Directory Graph for Duplicates and Cycles
    /// </summary>
    /// <param name="directory">Directory Model</param>
    /// <param name="found">Previously Visited Nodes</param>
    private static void ValidateDirectory(DirectoryModel directory, HashSet<DirectoryModel> found)
    {
        ArgumentNullException.ThrowIfNull(directory);

        if (!found.Add(directory))
        {
            throw new ArgumentException("Directory nodes must form a tree without duplicates or cycles.");
        }

        foreach (DirectoryModel child in directory.Children)
        {
            ValidateDirectory(child, found);
        }
    }

    /// <summary>
    /// Rebuilds Rows and Preserves Selection by Underlying Model Reference
    /// </summary>
    private void RebuildItems()
    {
        _items = [.. _files.Select(GP4BrowserItem.ForFile)];
        HashSet<object> selectedModels = new(
            _selection.Select(item => item.Model),
            ReferenceEqualityComparer.Instance
        );

        List<GP4BrowserItem> selected = [.. _items.Where(item => selectedModels.Contains(item.Model))];
        UpdateSelection(selected);
        Native?.RefreshItems();
    }

    #endregion Private Methods

}
