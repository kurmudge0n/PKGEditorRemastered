using PKGEditorRemastered.GP4.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Wraps a caller-owned GP4 file or directory.</summary>
public sealed class GP4BrowserItem
{

    #region Constructors

    /// <summary>Creates a file or directory wrapper.</summary>
    /// <param name="model">Underlying Model</param>
    private GP4BrowserItem(object model)
    {
        Model = model;
    }

    #endregion Constructors

    #region Properties

    /// <summary>Underlying file or directory.</summary>
    public object Model { get; }

    /// <summary>Directory, if this is a directory item.</summary>
    public DirectoryModel? Directory => Model as DirectoryModel;

    /// <summary>File, if this is a file item.</summary>
    public GP4FileModel? File => Model as GP4FileModel;

    /// <summary>Target basename.</summary>
    public string Name => Model switch
    {
        DirectoryModel directory => directory.TargetName,

        GP4FileModel file => file.FileName,

        _ => throw new InvalidOperationException("Unsupported GP4 item.")
    };

    /// <summary>Source path for a file; otherwise empty.</summary>
    public string Source => File?.SourcePath ?? string.Empty;

    #endregion Properties

    #region Public Methods

    /// <summary>Creates a directory item.</summary>
    /// <param name="directory">Directory Model</param>
    /// <returns>Directory Item</returns>
    public static GP4BrowserItem ForDirectory(DirectoryModel directory)
    {
        ArgumentNullException.ThrowIfNull(directory);

        return new(directory);
    }

    /// <summary>Creates a file item.</summary>
    /// <param name="file">File Model</param>
    /// <returns>File Item</returns>
    public static GP4BrowserItem ForFile(GP4FileModel file)
    {
        ArgumentNullException.ThrowIfNull(file);

        return new(file);
    }

    #endregion Public Methods

}
