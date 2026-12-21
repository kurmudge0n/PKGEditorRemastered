using PKGEditorRemastered.SFO.Models;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Represents an SFO Entry in the Editor's List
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
    /// Gets the Represented Value
    /// </summary>
    /// <value>The SFO value.</value>
    public ValueModel Value { get; } = value;

    /// <summary>
    /// Gets the Entry Key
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
    /// Gets the Entry's Display Details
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
