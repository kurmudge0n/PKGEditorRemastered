namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// SFO Type Model
/// </summary>
/// <param name="formatCode">Format Code</param>
/// <param name="description">Description</param>
public class SFOTypeModel(string formatCode, string description)
{

    #region Properties

    /// <summary>
    /// Category
    /// </summary>
    public string Category = formatCode;

    /// <summary>
    /// Description
    /// </summary>
    public string Description = description;

    #endregion Properties

    /// <summary>
    /// To String
    /// </summary>
    /// <returns>String Result</returns>
    public override string ToString()
    {
        return $"{Category} - {Description}";
    }
}
