using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Windows Shell Item Array Interface
/// </summary>
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("B63EA76D-1F85-456F-A19C-48159EFA858B")]
internal partial interface INativeShellItemArray
{
    public void BindToHandler(nint bindContext, in Guid handler, in Guid interfaceID, out nint result);
    public void GetPropertyStore(int flags, in Guid interfaceID, out nint result);
    public void GetPropertyDescriptionList(nint key, in Guid interfaceID, out nint result);
    public void GetAttributes(uint flags, uint mask, out uint attributes);
    public void GetCount(out uint count);
    public void GetItemAt(uint index, out nint item);
}
