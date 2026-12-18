using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PKG.Enums;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Validation
/// </summary>
/// <param name="t">T</param>
/// <param name="name">Name</param>
/// <param name="desc">Desc</param>
/// <param name="location">Location</param>
public class Validation(VALIDATION_TYPE t, string name, string desc, long location)
{

    #region Fields

    /// <summary>
    /// The type of validation being checked.
    /// </summary>
    public readonly VALIDATION_TYPE Type = t;

    /// <summary>
    /// Short name of the digest
    /// </summary>
    public readonly string Name = name;

    /// <summary>
    /// Human-readable description of this validation step.
    /// </summary>
    public readonly string Description = desc;

    /// <summary>
    /// The offset of the final hash or digest in the PKG file;
    /// </summary>
    public readonly long Location = location;

    /// <summary>
    /// Validate
    /// </summary>
    public Func<VALIDATION_RESULT>? Validate;

    #endregion Fields

    #region Properties

    /// <summary>Bytes Read From The Package Stream By This Check, Including Repeated Ranges</summary>
    public long ReadBytes { get; init; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Equals
    /// </summary>
    /// <param name="obj">Obj</param>
    /// <returns>Boolean Result</returns>
    public override bool Equals(
        object? obj
    )
    {
        return obj is Validation validation
            && validation.Type == Type
            && validation.Name == Name
            && validation.Location == Location;
    }

    /// <summary>
    /// Get Hash Code
    /// </summary>
    /// <returns>Integer Result</returns>
    public override int GetHashCode()
    => Crypto.CombineHashCodes(
        Type.GetHashCode(),
        Name.GetHashCode(),
        Description.GetHashCode(),
        Location.GetHashCode());

    #endregion Public Methods

}
