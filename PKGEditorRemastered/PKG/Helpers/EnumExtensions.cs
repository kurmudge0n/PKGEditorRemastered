using System.ComponentModel;
using System.Reflection;

namespace PKGEditorRemastered.PKG.Helpers;

/// <summary>
/// Provides extension methods for working with enum values.
/// </summary>
public static class EnumExtensions
{

    #region Public Methods

    /// <summary>
    /// Gets the description associated with an enum value.
    /// </summary>
    /// <typeparam name="T">Enum Type</typeparam>
    /// <param name="enumValue">Enum Value</param>
    /// <returns>The value's description, or its name if no description is associated with it.</returns>
    public static string GetDescription<T>(this T enumValue) where T : struct, Enum
    {
        string fieldName = enumValue.ToString();
        FieldInfo? fieldInfo = typeof(T).GetField(fieldName);

        if (fieldInfo?.GetCustomAttribute<DescriptionAttribute>() is { } attribute)
        {
            return attribute.Description;
        }

        return fieldName;
    }

    #endregion Public Methods

}