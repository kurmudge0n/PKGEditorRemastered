using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Windows Shell Item Interface
/// </summary>
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16)]
[Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
internal partial interface INativeShellItem
{
    public void BindToHandler(nint bindContext, in Guid handler, in Guid interfaceID, out nint result);
    public void GetParent(out nint parent);
    public void GetDisplayName(uint nameType, out nint name);
    public void GetAttributes(uint mask, out uint attributes);
    public void Compare(INativeShellItem other, uint hint, out int order);
}
