using PKGEditorRemastered.Helpers.Cryptography;
using PKGEditorRemastered.PKG.Enums;
using System;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Represents a Single Validation Check Against a Package
/// </summary>
/// <remarks>
/// The check is identified by its type, name, and location, and is performed by the <see cref="Validate"/> callback.
/// </remarks>
/// <param name="type">Validation Type</param>
/// <param name="name">Validation Name</param>
/// <param name="description">Validation Description</param>
/// <param name="location">Location in the Package</param>
public class Validation(VALIDATION_TYPE type, string name, string description, long location)
{

    #region Properties

    /// <summary>
    /// The Type of Validation Being Checked
    /// </summary>
    public VALIDATION_TYPE Type { get; } = type;

    /// <summary>
    /// Short Name of the Validation
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Human-Readable Description of This Validation Step
    /// </summary>
    public string Description { get; } = description;

    /// <summary>
    /// The Offset of the Final Hash or Digest in the Package File
    /// </summary>
    public long Location { get; } = location;

    /// <summary>
    /// Callback That Performs the Validation Check
    /// </summary>
    public Func<VALIDATION_RESULT>? Validate { get; set; }

    /// <summary>
    /// Bytes Read From the Package Stream by This Check, Including Repeated Ranges
    /// </summary>
    public long ReadBytes { get; init; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Determines Whether the Specified Object Equals This Validation
    /// </summary>
    /// <param name="obj">Object to Compare</param>
    /// <returns><see langword="true"/> if the objects are equal; otherwise, <see langword="false"/></returns>
    public override bool Equals(object? obj)
    {
        return obj is Validation validation
            && validation.Type == Type
            && validation.Name == Name
            && validation.Location == Location;
    }

    /// <summary>
    /// Gets the Hash Code for This Validation
    /// </summary>
    /// <returns>The hash code</returns>
    public override int GetHashCode()
    {
        return Utilities.CombineHashCodes(
            Type.GetHashCode(),
            Name.GetHashCode(),
            Description.GetHashCode(),
            Location.GetHashCode()
        );
    }

    #endregion Public Methods

}
