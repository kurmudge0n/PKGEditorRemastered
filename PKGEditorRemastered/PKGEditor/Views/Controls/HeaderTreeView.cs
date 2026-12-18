using Microsoft.UI.Xaml.Controls;
using System.Collections;
using System.Reflection;

namespace PKGEditorRemastered.PKGEditor.Views.Controls;

/// <summary>
/// Displays A Header Hierarchy With Copyable Key-Value Leaves
/// </summary>
public sealed partial class HeaderTreeView : View
{

    #region Fields

    /// <summary>
    /// Detached Header To Display
    /// </summary>
    private object? _header;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Replaces The Header Without Combining Package And Filesystem Fields
    /// </summary>
    /// <param name="header">Header Or Null To Clear</param>
    public void SetHeader(
        object? header
    )
    {
        _header = header;

        Populate();
    }

    #endregion Public Methods

    #region Protected Methods

    /// <summary>
    /// Populates The Native Tree After Handler Creation
    /// </summary>
    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        Populate();
    }

    #endregion Protected Methods

    #region Private Methods

    /// <summary>
    /// Builds The Requested Header's Top-Level Fields
    /// </summary>
    private void Populate()
    {
        if (Handler?.PlatformView is not TreeView tree)
        {
            return;
        }

        tree.RootNodes.Clear();

        if (_header is null)
        {
            return;
        }

        foreach (FieldInfo field in _header.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
        {
            tree.RootNodes.Add(CreateNode(field.Name, field.GetValue(_header)));
        }
    }

    /// <summary>
    /// Preserves Nested Objects And Arrays As Expandable Branches
    /// </summary>
    /// <param name="name">Field Name Or Array Index</param>
    /// <param name="value">Field Value</param>
    /// <returns>Branch Or Key-Value Leaf</returns>
    private static TreeViewNode CreateNode(
        string name,
        object? value
    )
    {
        if (
            value is null
            || value is string or byte[]
            || value.GetType().IsPrimitive
            || value.GetType().IsEnum
            || value is decimal
        )
        {
            return CreateLeaf(name, value);
        }

        TreeViewNode node = new() { Content = name };

        if (value is IEnumerable items)
        {
            int index = 0;

            foreach (object? item in items)
            {
                node.Children.Add(CreateNode($"[{index}]", item));

                index++;
            }
        }
        else
        {
            foreach (FieldInfo field in value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
            {
                node.Children.Add(CreateNode(field.Name, field.GetValue(value)));
            }
        }

        return node.Children.Count == 0 ? CreateLeaf(name, value) : node;
    }

    /// <summary>
    /// Creates A Read-Only Copyable Key-Value Leaf
    /// </summary>
    /// <param name="name">Field Name</param>
    /// <param name="value">Field Value</param>
    /// <returns>Leaf Node</returns>
    private static TreeViewNode CreateLeaf(
        string name,
        object? value
    )
    {
        string description = value is byte[] bytes
            ? Convert.ToHexString(bytes)
            : value is byte or short or ushort or int or uint or long or ulong
                ? $"0x{value:X}"
                : value?.ToString() ?? "(none)";

        return new TreeViewNode { Content = $"{name} = {description}" };
    }

    #endregion Private Methods

}
