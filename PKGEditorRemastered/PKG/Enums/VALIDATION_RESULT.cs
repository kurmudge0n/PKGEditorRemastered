namespace PKGEditorRemastered.PKG.Enums;

/// <summary>
/// Defines the Possible Results of a PKG Validation Check
/// </summary>
public enum VALIDATION_RESULT
{

    /// <summary>
    /// The Hash or Signature Was Successfully Validated
    /// </summary>
    OK,

    /// <summary>
    /// The Hash or Signature Was Invalid
    /// </summary>
    Fail,

    /// <summary>
    /// The Hash or Signature Could Not Be Verified Due to Lack of Keys
    /// </summary>
    NoKey

}
