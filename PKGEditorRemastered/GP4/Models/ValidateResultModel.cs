using PKGEditorRemastered.GP4.Enums;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A Model Representing the Result of a Validation Operation, Including Its Type and Associated Message
/// </summary>
public class ValidateResultModel
{

    #region Properties

    /// <summary>
    /// The Type of the Validation Result
    /// </summary>
    public readonly VALIDATION_RESULT_TYPE Type;

    /// <summary>
    /// The Message Associated with the Validation Result, Providing Additional Context or Information
    /// </summary>
    public readonly string Message;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes a New Instance of the <see cref="ValidateResultModel"/> Class with the Specified
    /// <see cref="VALIDATION_RESULT_TYPE"/> and Message
    /// </summary>
    /// <param name="t">Validation Result Type</param>
    /// <param name="m">Message</param>
    internal ValidateResultModel(VALIDATION_RESULT_TYPE t, string m)
    {
        Type = t;
        Message = m;
    }

    #endregion Constructors

    #region Static Methods

    /// <summary>
    /// Provides a Fatal Validation Result with the Specified Message
    /// </summary>
    /// <param name="message">Message</param>
    /// <returns>A <see cref="ValidateResultModel"/> representing a fatal validation result.</returns>
    public static ValidateResultModel Fatal(string message)
    {
        return new ValidateResultModel(VALIDATION_RESULT_TYPE.Fatal, message);
    }

    /// <summary>
    /// Provides a Warning Validation Result with the Specified Message
    /// </summary>
    /// <param name="messsage">Messsage</param>
    /// <returns>A <see cref="ValidateResultModel"/> representing a warning validation result.</returns>
    public static ValidateResultModel Warning(string messsage)
    {
        return new ValidateResultModel(VALIDATION_RESULT_TYPE.Warning, messsage);
    }

    #endregion Static Methods

}
