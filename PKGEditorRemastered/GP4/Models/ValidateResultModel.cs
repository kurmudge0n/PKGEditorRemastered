using PKGEditorRemastered.GP4.Enums;

namespace PKGEditorRemastered.GP4.Models;

/// <summary>
/// A model representing the result of a validation operation, including its type and associated message.
/// </summary>
public class ValidateResultModel
{

    #region Properties

    /// <summary>
    /// The type of the validation result.
    /// </summary>
    public readonly VALIDATION_RESULT_TYPE Type;

    /// <summary>
    /// The message associated with the validation result, providing additional context or information.
    /// </summary>
    public readonly string Message;

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidateResultModel"/> class with the specified
    /// <see cref="VALIDATION_RESULT_TYPE"/> and message.
    /// </summary>
    /// <param name="t">Validation Result Type</param>
    /// <param name="m">Message</param>
    internal ValidateResultModel(
        VALIDATION_RESULT_TYPE t,
        string m
    )
    {
        Type = t;
        Message = m;
    }

    #endregion Constructors

    #region Static Methods

    /// <summary>
    /// Provides a fatal validation result with the specified message.
    /// </summary>
    /// <param name="message">Message</param>
    /// <returns>A <see cref="ValidateResultModel"/> representing a fatal validation result.</returns>
    public static ValidateResultModel Fatal(string message)
    {
        return new ValidateResultModel(VALIDATION_RESULT_TYPE.Fatal, message);
    }

    /// <summary>
    /// Provides a warning validation result with the specified message.
    /// </summary>
    /// <param name="messsage">Messsage</param>
    /// <returns>A <see cref="ValidateResultModel"/> representing a warning validation result.</returns>
    public static ValidateResultModel Warning(string messsage)
    {
        return new ValidateResultModel(VALIDATION_RESULT_TYPE.Warning, messsage);
    }

    #endregion Static Methods

}
