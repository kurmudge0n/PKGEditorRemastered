using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using System.IO;

namespace PKGEditorRemastered.PKG.Entries;

/// <summary>
/// param.sfo File Entry
/// </summary>
public class SFOEntry(SFO.ParamSFO paramSfo) : Entry
{

    #region Fields

    /// <summary>
    /// Parameter SFO Data
    /// </summary>
    public readonly SFO.ParamSFO ParamSFO = paramSfo;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Gets the Entry Identifier
    /// </summary>
    /// <value>The parameter SFO entry identifier.</value>
    public override ENTRY_ID ID => ENTRY_ID.ParamSFO;

    /// <summary>
    /// Gets the Entry Name
    /// </summary>
    /// <value>The parameter SFO file name.</value>
    public override string Name => ENTRY_ID.ParamSFO.GetDescription();

    /// <summary>
    /// Gets the Serialized Entry Length
    /// </summary>
    /// <value>The length in bytes.</value>
    public override uint Length => (uint)ParamSFO.FileSize;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Write
    /// </summary>
    /// <param name="s">S</param>
    public override void Write(Stream s)
    {
        byte[] sfoBytes = ParamSFO.Serialize();

        s.Write(sfoBytes, 0, sfoBytes.Length);
    }

    #endregion Public Methods

}
