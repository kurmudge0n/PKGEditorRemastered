using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// Represents a System File Object (param.sfo) Entry
/// </summary>
/// <param name="paramSFO">Parameter SFO Data</param>
public class SFOEntry(SFO.ParamSFO paramSFO) : Entry
{

    #region Fields

    /// <summary>
    /// System File Object (param.sfo) Parameter Data
    /// </summary>
    public readonly SFO.ParamSFO ParamSFO = paramSFO;

    #endregion Fields

    #region Properties

    /// <summary>
    /// The Identifier for the System File Object Entry
    /// </summary>
    public override ENTRY_ID ID => ENTRY_ID.ParamSFO;

    /// <summary>
    /// The Name of the System File Object Entry
    /// </summary>
    public override string Name => ENTRY_ID.ParamSFO.GetDescription();

    /// <summary>
    /// The Length of the System File Object Entry in Bytes
    /// </summary>
    public override uint Length => (uint)ParamSFO.FileSize;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Writes the Serialized System File Object (param.sfo) To a Stream
    /// </summary>
    /// <param name="stream">Destination Stream</param>
    public override void Write(Stream stream)
    {
        byte[] sfoBytes = ParamSFO.Serialize();

        stream.Write(sfoBytes, 0, sfoBytes.Length);
    }

    #endregion Public Methods

}
