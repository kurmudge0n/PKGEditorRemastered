using System.Runtime.InteropServices;

namespace PKGEditorRemastered.PKGEditor.Models;

/// <summary>Unicode OPENFILENAME Layout Used By The Wildcard Package-Part Picker</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct NativeFileDialogModel
{

    #region Fields

    /// <summary>Structure Size</summary>
    public int Size;

    /// <summary>Owner Window</summary>
    public nint Owner;

    /// <summary>Instance Handle</summary>
    public nint Instance;

    /// <summary>Null-Delimited Display Names And Wildcards</summary>
    public nint Filter;

    /// <summary>Custom Filter Buffer</summary>
    public nint CustomFilter;

    /// <summary>Custom Filter Capacity</summary>
    public int MaximumCustomFilter;

    /// <summary>Selected One-Based Filter Index</summary>
    public int FilterIndex;

    /// <summary>Selected Filename Buffer</summary>
    public nint File;

    /// <summary>Filename Buffer Capacity In Characters</summary>
    public int MaximumFile;

    /// <summary>File Title Buffer</summary>
    public nint FileTitle;

    /// <summary>File Title Buffer Capacity</summary>
    public int MaximumFileTitle;

    /// <summary>Initial Directory</summary>
    public nint InitialDirectory;

    /// <summary>Dialog Title</summary>
    public nint Title;

    /// <summary>Dialog Behavior Flags</summary>
    public int Flags;

    /// <summary>Filename Offset</summary>
    public short FileOffset;

    /// <summary>Extension Offset</summary>
    public short ExtensionOffset;

    /// <summary>Default Extension</summary>
    public nint DefaultExtension;

    /// <summary>Application Data</summary>
    public nint CustomData;

    /// <summary>Dialog Hook</summary>
    public nint Hook;

    /// <summary>Dialog Template</summary>
    public nint TemplateName;

    /// <summary>Reserved Pointer</summary>
    public nint Reserved;

    /// <summary>Reserved Value</summary>
    public int ReservedValue;

    /// <summary>Extended Flags</summary>
    public int ExtendedFlags;

    #endregion Fields

}
