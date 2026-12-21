using PKGEditorRemastered.PKG.Enums;
using PKGEditorRemastered.PKG.Helpers;
using System;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>
/// Completed Digest Check with Copyable Details and Original Result Colors
/// </summary>
/// <param name="validation">Validation Metadata</param>
/// <param name="result">Completed Result</param>
public sealed class ValidationResultModel(
    Validation validation,
    VALIDATION_RESULT result
)
{

    #region Properties

    /// <summary>
    /// Check Name
    /// </summary>
    public string Name { get; } = validation.Name;

    /// <summary>
    /// Whether the Check Passed
    /// </summary>
    public bool IsValid { get; } = result == VALIDATION_RESULT.Ok;

    /// <summary>
    /// Whether the Check Failed
    /// </summary>
    public bool IsInvalid { get; } = result == VALIDATION_RESULT.Fail;

    /// <summary>
    /// Key-Value Details with the Validation Message on the Final Line
    /// </summary>
    public string Details { get; } = $"Type: {validation.Type}{Environment.NewLine}"
        + $"Name: {validation.Name}{Environment.NewLine}"
        + $"Description: {validation.Description}{Environment.NewLine}"
        + $"Offset: 0x{validation.Location:X}{Environment.NewLine}"
        + $"Result: {GetResultMessage(result)}";

    #endregion Properties

    #region Private Methods

    /// <summary>
    /// Explains Whether a Check Succeeded, Failed or Could Not Be Verified
    /// </summary>
    /// <param name="result">Completed Check Result</param>
    /// <returns>Final Result Message</returns>
    private static string GetResultMessage(VALIDATION_RESULT result)
    {
        return result switch
        {
            VALIDATION_RESULT.Ok => "This was validated successfully",

            VALIDATION_RESULT.Fail => "This was found to be invalid",

            VALIDATION_RESULT.NoKey => "This may be valid but could not be checked due to lack of necessary key(s)",

            _ => throw new ArgumentOutOfRangeException(nameof(result), result, "Unknown validation result.")
        };
    }

    #endregion Private Methods

}
