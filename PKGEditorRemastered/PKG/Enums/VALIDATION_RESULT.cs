namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Validation Result
/// </summary>
public enum VALIDATION_RESULT
{

    /// <summary>
    /// The Hash or Signature Was Successfully Validated
    /// </summary>
    Ok,

    /// <summary>
    /// The Hash or Signature Was Invalid
    /// </summary>
    Fail,

    /// <summary>
    /// The Hash or Signature Could Not Be Verified Due to Lack of Keys
    /// </summary>
    NoKey

}
