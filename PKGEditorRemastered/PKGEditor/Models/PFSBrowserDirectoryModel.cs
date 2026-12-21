using System.Collections.Generic;
using System.ComponentModel;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// A Directory in a Detached Browser Snapshot
/// </summary>
/// <param name="name">Directory name.</param>
/// <param name="path">Display path, including the image name.</param>
/// <param name="depth">Depth in the directory list.</param>
/// <param name="isInnerImage">Whether the directory belongs to the inner image.</param>
/// <param name="relativePath">Path relative to the image root.</param>
/// <param name="parent">Parent directory, if any.</param>
internal sealed partial class PFSBrowserDirectoryModel(
    string name,
    string path,
    int depth,
    bool isInnerImage,
    string relativePath,
    PFSBrowserDirectoryModel? parent = null
) : INotifyPropertyChanged
{

    #region Fields

    /// <summary>
    /// Whether the Directory Is Expanded
    /// </summary>
    private bool _isExpanded;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Directory Name
    /// </summary>
    public string DisplayName { get; } = name;

    /// <summary>
    /// Hierarchy Indentation
    /// </summary>
    public string Indentation { get; } = new string('\u00a0', depth * 4);

    /// <summary>
    /// Parent Directory, If Any
    /// </summary>
    public PFSBrowserDirectoryModel? Parent { get; } = parent;

    /// <summary>
    /// Path Relative to the Image Root
    /// </summary>
    public string RelativePath { get; } = relativePath;

    /// <summary>
    /// Whether This Directory Belongs to the Inner Image
    /// </summary>
    public bool IsInnerImage { get; } = isInnerImage;

    /// <summary>
    /// Child Directories
    /// </summary>
    public List<PFSBrowserDirectoryModel> Children { get; } = [];

    /// <summary>
    /// Whether the Directory Contains Subdirectories
    /// </summary>
    public bool HasChildren => Children.Count > 0;

    /// <summary>
    /// Expansion Button Text
    /// </summary>
    public string ExpansionSymbol => IsExpanded ? "−" : "+";

    /// <summary>
    /// Whether Child Directories Are Visible
    /// </summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded != value)
            {
                _isExpanded = value;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ExpansionSymbol)));
            }
        }
    }

    /// <summary>
    /// Property Change Notification
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Display Path
    /// </summary>
    /// <value>The display path.</value>
    public string Path { get; } = path;

    /// <summary>
    /// Files and Immediate Subdirectories
    /// </summary>
    /// <value>The immediate child rows.</value>
    public List<PFSBrowserEntryModel> Entries { get; } = [];

    #endregion Properties

}
