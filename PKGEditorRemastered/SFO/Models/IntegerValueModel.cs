using PKGEditorRemastered.SFO.Enums;

namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// Integer Value Model
/// </summary>
public class IntegerValueModel : ValueModel
{
    /// <summary>
    /// Integer Value Model
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="value">Value</param>
    public IntegerValueModel(
        string name,
        int value
    ) : base(name, SFO_ENTRY_TYPE.Integer)
    {
        Type = SFO_ENTRY_TYPE.Integer;

        Value = value;
    }

    #region Properties

    /// <summary>
    /// Gets the serialized integer length.
    /// </summary>
    /// <value>Four bytes.</value>
    public override int Length => 4;

    /// <summary>
    /// Gets the maximum integer length.
    /// </summary>
    /// <value>Four bytes.</value>
    public override int MaxLength => 4;

    /// <summary>
    /// Value
    /// </summary>
    public int Value;

    #endregion Properties

    /// <summary>
    /// To Byte Array
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public override byte[] ToByteArray() => BitConverter.GetBytes(Value);

    /// <summary>
    /// To String
    /// </summary>
    /// <returns>String Result</returns>
    public override string ToString()
    {
        return $"0x{Value:x8}";
    }
}
