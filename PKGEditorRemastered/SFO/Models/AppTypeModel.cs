namespace PKGEditorRemastered.SFO.Models;

/// <summary>
/// App Type Model
/// </summary>
/// <param name="type">Type</param>
/// <param name="description">Description</param>
public class AppTypeModel(int type, string description)
{

    #region Properties

    /// <summary>
    /// Type
    /// </summary>
    public int Type = type;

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
        return $"{Type} - {Description}";
    }
}
