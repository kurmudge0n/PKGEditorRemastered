using PKGEditorRemastered.GP4.Models;
using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Wraps a Caller-Owned GP4 File or Directory
/// </summary>
public sealed class GP4BrowserItem
{

    #region Constructors

    /// <summary>
    /// Creates a File or Directory Wrapper
    /// </summary>
    /// <param name="model">Underlying Model</param>
    private GP4BrowserItem(object model)
    {
        Model = model;
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Underlying File or Directory
    /// </summary>
    public object Model { get; }

    /// <summary>
    /// Directory, If This Is a Directory Item
    /// </summary>
    public DirectoryModel? Directory => Model as DirectoryModel;

    /// <summary>
    /// File, If This Is a File Item
    /// </summary>
    public GP4FileModel? File => Model as GP4FileModel;

    /// <summary>
    /// Target Basename
    /// </summary>
    public string Name => Model switch
    {
        DirectoryModel directory => directory.TargetName,

        GP4FileModel file => file.FileName,

        _ => throw new InvalidOperationException("Unsupported GP4 item.")
    };

    /// <summary>
    /// Source Path for a File; Otherwise Empty
    /// </summary>
    public string Source => File?.SourcePath ?? string.Empty;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Creates a Directory Item
    /// </summary>
    /// <param name="directory">Directory Model</param>
    /// <returns>Directory Item</returns>
    public static GP4BrowserItem ForDirectory(DirectoryModel directory)
    {
        ArgumentNullException.ThrowIfNull(directory);

        return new(directory);
    }

    /// <summary>
    /// Creates a File Item
    /// </summary>
    /// <param name="file">File Model</param>
    /// <returns>File Item</returns>
    public static GP4BrowserItem ForFile(GP4FileModel file)
    {
        ArgumentNullException.ThrowIfNull(file);

        return new(file);
    }

    #endregion Public Methods

}
