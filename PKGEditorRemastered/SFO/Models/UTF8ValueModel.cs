using PKGEditorRemastered.SFO.Enums;
using System.Text;

namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// UTF8 Value Model
/// </summary>
public class UTF8ValueModel : ValueModel
{

    #region Properties

    /// <summary>
    /// UTF8 Value Model
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="value">Value</param>
    /// <param name="maxLength">Max Length</param>
    public UTF8ValueModel(
        string name,
        string value,
        int maxLength
    ) : base(name, SFO_ENTRY_TYPE.UTF8)
    {
        Type = SFO_ENTRY_TYPE.UTF8;

        MaxLength = maxLength;

        Value = value;
    }

    /// <summary>
    /// Gets the UTF-8 byte length including the null terminator.
    /// </summary>
    /// <value>The serialized length in bytes.</value>
    public override int Length => Encoding.UTF8.GetByteCount(Value) + 1;

    /// <summary>
    /// Gets the maximum value length.
    /// </summary>
    /// <value>The maximum length recorded for the value.</value>
    public override int MaxLength { get; }

    /// <summary>
    /// Value
    /// </summary>
    public string Value;

    #endregion Properties

    /// <summary>
    /// To Byte Array
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public override byte[] ToByteArray()
    {
        return Encoding.UTF8.GetBytes(Value + "\0");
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
