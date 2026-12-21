using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PKG.Enums;
using System;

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
    /// The Type of Validation Being Checked
    /// </summary>
    public readonly VALIDATION_TYPE Type = t;

    /// <summary>
    /// Short Name of the Digest
    /// </summary>
    public readonly string Name = name;

    /// <summary>
    /// Human-Readable Description of This Validation Step
    /// </summary>
    public readonly string Description = desc;

    /// <summary>
    /// The Offset of the Final Hash or Digest in the PKG File;
    /// </summary>
    public readonly long Location = location;

    /// <summary>
    /// Validate
    /// </summary>
    public Func<VALIDATION_RESULT>? Validate;

    #endregion Fields

    #region Properties

    /// <summary>
    /// Bytes Read From the Package Stream by This Check, Including Repeated Ranges
    /// </summary>
    public long ReadBytes { get; init; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Equals
    /// </summary>
    /// <param name="obj">Obj</param>
    /// <returns>Boolean Result</returns>
    public override bool Equals(object? obj)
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
    {
        return Utilities.CombineHashCodes(
            Type.GetHashCode(),
            Name.GetHashCode(),
            Description.GetHashCode(),
            Location.GetHashCode());
    }

    #endregion Public Methods

}
