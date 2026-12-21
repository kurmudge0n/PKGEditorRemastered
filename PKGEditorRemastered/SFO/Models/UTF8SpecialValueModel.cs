using PKGEditorRemastered.SFO.Enums;
using System.Text;

namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// UTF8 Special Value Model
/// </summary>
public class UTF8SpecialValueModel : ValueModel
{

    #region Properties

    /// <summary>
    /// UTF8 Special Value Model
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="value">Value</param>
    /// <param name="maxLength">Max Length</param>
    public UTF8SpecialValueModel(
        string name,
        string value,
        int maxLength
    ) : base(name, SFO_ENTRY_TYPE.UTF8Special)
    {
        Type = SFO_ENTRY_TYPE.UTF8Special;

        MaxLength = maxLength;

        Value = value;
    }

    /// <summary>
    /// Value
    /// </summary>
    public string Value;

    /// <summary>
    /// Gets the UTF-8 Byte Length of the Value
    /// </summary>
    /// <value>The serialized length in bytes.</value>
    public override int Length => Encoding.UTF8.GetByteCount(Value);

    /// <summary>
    /// Gets the Maximum Value Length
    /// </summary>
    /// <value>The maximum length recorded for the value.</value>
    public override int MaxLength { get; }

    #endregion Properties

    /// <summary>
    /// To Byte Array
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public override byte[] ToByteArray()
    {
        return Encoding.UTF8.GetBytes(Value);
    }

    /// <summary>
    /// To String
    /// </summary>
    /// <returns>String Result</returns>
    public override string ToString()
    {
        return Value;
    }
}
