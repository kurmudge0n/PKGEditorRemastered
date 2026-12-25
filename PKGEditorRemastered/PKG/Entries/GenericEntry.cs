using PKGEditorRemastered.PKG.Enums;
using System;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a Generic PKG Entry That Stores a Block of Bytes
/// </summary>
/// <param name="id">Entry Identifier</param>
/// <param name="name">Entry Name</param>
public class GenericEntry(ENTRY_ID id, string? name = null) : Entry
{

    #region Fields

    /// <summary>
    /// The Raw File Data for this Entry
    /// </summary>
    public byte[]? FileData;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Identifier for the Generic Entry
    /// </summary>
    public override ENTRY_ID ID { get; } = id;

    /// <summary>
    /// The Name of the Generic Entry
    /// </summary>
    public override string? Name { get; } = name;

    /// <summary>
    /// The Length of the Generic Entry in Bytes
    /// </summary>
    public override uint Length => (uint)(FileData?.Length ?? 0);

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Writes the Entry Data To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        byte[] fileData = FileData
            ?? throw new InvalidOperationException($"Entry '{ID}' has no file data.");

        stream.Write(fileData, 0, fileData.Length);
    }

    #endregion Public Methods

}
