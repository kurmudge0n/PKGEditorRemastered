using PKGEditorRemastered.PKG.Enums;
using System;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Generic Entry, for When All You Need Is a Bunch O' Bytes
/// </summary>
public class GenericEntry(ENTRY_ID id, string? name = null) : Entry
{

    #region Fields

    /// <summary>
    /// File Data
    /// </summary>
    public byte[]? FileData;

    #endregion Fields

    #region Properties

    /// <summary>
    /// ID
    /// </summary>
    /// <value>Entry ID</value>
    public override ENTRY_ID ID { get; } = id;

    /// <summary>
    /// Name
    /// </summary>
    /// <value>Entry name, if present.</value>
    public override string? Name { get; } = name;

    /// <summary>
    /// Length
    /// </summary>
    /// <value>Entry length in bytes</value>
    public override uint Length => (uint)(FileData?.Length ?? 0);

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        byte[] fileData = FileData
            ?? throw new InvalidOperationException($"Entry '{ID}' has no file data.");

        s.Write(fileData, 0, fileData.Length);
    }

    #endregion Public Methods

}
