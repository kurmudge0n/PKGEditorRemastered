using PKGEditorRemastered.SFO.Enums;
using System.Globalization;

namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// Value Model
/// </summary>
/// <param name="name">Name</param>
/// <param name="type">Type</param>
public abstract class ValueModel(string name, SFO_ENTRY_TYPE type)
{

    #region Properties

    /// <summary>
    /// Type
    /// </summary>
    public SFO_ENTRY_TYPE Type = type;

    /// <summary>
    /// Name
    /// </summary>
    public string Name = name;

    /// <summary>
    /// Gets the value length.
    /// </summary>
    /// <value>The length reported by the value implementation.</value>
    public abstract int Length { get; }

    /// <summary>
    /// Gets the maximum value length.
    /// </summary>
    /// <value>The maximum length recorded for the value.</value>
    public abstract int MaxLength { get; }

    #endregion Properties

    /// <summary>
    /// To Byte Array
    /// </summary>
    /// <returns>Byte[] Result</returns>
    public abstract byte[] ToByteArray();

    /// <summary>
    /// Create
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="type">Type</param>
    /// <param name="value">Value</param>
    /// <param name="maxLength">Max Length</param>
    /// <returns>Value Model Result</returns>
    public static ValueModel? Create(
        string name,
        SFO_ENTRY_TYPE type,
        string value,
        int maxLength = 4
    )
    {
        switch (type)
        {
            case SFO_ENTRY_TYPE.UTF8Special:
                return new UTF8SpecialValueModel(name, value, maxLength);
            case SFO_ENTRY_TYPE.UTF8:
                return new UTF8ValueModel(name, value, maxLength);
            case SFO_ENTRY_TYPE.Integer:
                int newNumber;

                if (value.Contains("0x"))
                {
                    _ = int.TryParse(
                        value.Replace("0x", string.Empty),
                        NumberStyles.HexNumber,
                        CultureInfo.InvariantCulture,
                        out newNumber
                    );
                }
                else
                {
                    _ = int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out newNumber);
                }

                return new IntegerValueModel(name, newNumber);
            default:
                return null;
        }

    }
}
