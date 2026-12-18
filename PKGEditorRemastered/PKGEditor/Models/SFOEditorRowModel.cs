using PKGEditorRemastered.SFO.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Represents an SFO entry in the editor's list.
/// </summary>
/// <remarks>
/// Creates a row for an SFO value.
/// </remarks>
/// <param name="value">Value Represented By The Row</param>
public sealed class SFOEditorRowModel(
    ValueModel value
    )
{

    #region Constructors

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the represented value.
    /// </summary>
    /// <value>The SFO value.</value>
    public ValueModel Value { get; } = value;

    /// <summary>
    /// Gets the entry key.
    /// </summary>
    /// <value>The entry key.</value>
    public string Name
    {
        get
        {
            return Value.Name;
        }
    }

    /// <summary>
    /// Gets the entry's display details.
    /// </summary>
    /// <value>The type, lengths, and value.</value>
    public string Details
    {
        get
        {
            return $"{Value.Type} | Length: {Value.Length} | Max: {Value.MaxLength} | Value: {Value}";
        }
    }

    #endregion Properties

}
