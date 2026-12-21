using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Windows Common File Dialog Interface
/// </summary>
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("42F85136-DB7E-439C-85F1-E4075D135FC8")]
internal partial interface INativeFileDialog
{
    [PreserveSig] public int Show(nint owner);
    public void SetFileTypes(uint count, nint filters);
    public void SetFileTypeIndex(uint index);
    public void GetFileTypeIndex(out uint index);
    public void Advise(nint events, out uint cookie);
    public void Unadvise(uint cookie);
    public void SetOptions(uint options);
    public void GetOptions(out uint options);
    public void SetDefaultFolder(INativeShellItem folder);
    public void SetFolder(INativeShellItem folder);
    public void GetFolder(out nint folder);
    public void GetCurrentSelection(out nint item);
    public void SetFileName(string name);
    public void GetFileName(out nint name);
    public void SetTitle(string title);
    public void SetOkButtonLabel(string text);
    public void SetFileNameLabel(string text);
    public void GetResult(out nint item);
    public void AddPlace(INativeShellItem item, uint location);
    public void SetDefaultExtension(string extension);
}
