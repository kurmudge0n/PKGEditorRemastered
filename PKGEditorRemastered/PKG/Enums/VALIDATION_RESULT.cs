namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Validation Result
/// </summary>
public enum VALIDATION_RESULT
{

    /// <summary>
    /// The hash or signature was successfully validated
    /// </summary>
    Ok,

    /// <summary>
    /// The hash or signature was invalid
    /// </summary>
    Fail,

    /// <summary>
    /// The hash or signature could not be verified due to lack of keys
    /// </summary>
    NoKey,
}
