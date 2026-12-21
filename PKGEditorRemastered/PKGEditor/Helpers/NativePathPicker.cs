using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Shows Windows File and Folder Dialogs with an Explicit Starting Folder
/// </summary>
internal static partial class NativePathPicker
{

    #region Constants

    private const uint CLSCTX_INPROC_SERVER = 1;
    private const uint FOS_OVERWRITE_PROMPT = 0x00000002;
    private const uint FOS_NO_CHANGE_DIRECTORY = 0x00000008;
    private const uint FOS_PICK_FOLDERS = 0x00000020;
    private const uint FOS_FORCE_FILESYSTEM = 0x00000040;
    private const uint FOS_PATH_MUST_EXIST = 0x00000800;
    private const uint SIGDN_FILESYSPATH = 0x80058000;
    private const int ERROR_CANCELLED = unchecked((int)0x800704C7);

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Shows a Folder Picker Starting at the Specified Folder
    /// </summary>
    /// <param name="owner">Owner Window</param>
    /// <param name="folder">Starting Folder</param>
    /// <returns>Selected Folder Or Null When Cancelled</returns>
    public static Task<string?> PickFolderAsync(nint owner, string folder)
    {
        return ShowAsync(owner, folder, null, null, null);
    }

    /// <summary>
    /// Shows a Save Picker Starting at the Specified Folder
    /// </summary>
    /// <param name="owner">Owner Window</param>
    /// <param name="folder">Starting Folder</param>
    /// <param name="name">Suggested Filename</param>
    /// <param name="filterName">Filter Description</param>
    /// <param name="pattern">File Pattern</param>
    /// <returns>Selected File Or Null When Cancelled</returns>
    public static Task<string?> PickSaveFileAsync(
        nint owner,
        string folder,
        string name,
        string filterName,
        string pattern
    )
    {
        return ShowAsync(owner, folder, name, filterName, pattern);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Runs a Native Dialog on an STA Thread
    /// </summary>
    /// <param name="owner">Owner Window</param>
    /// <param name="folder">Starting Folder</param>
    /// <param name="name">Suggested Filename Or Null For Folder Selection</param>
    /// <param name="filterName">File Filter Description</param>
    /// <param name="pattern">File Pattern</param>
    /// <returns>Selected Path Or Null When Cancelled</returns>
    private static Task<string?> ShowAsync(nint owner, string folder, string? name, string? filterName, string? pattern)
    {
        TaskCompletionSource<string?> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Thread thread = new(
            () =>
            {
                try
                {
                    completion.SetResult(Show(owner, folder, name, filterName, pattern));
                }
                catch (Exception ex)
                {
                    completion.SetException(ex);
                }
            }
        );

        thread.SetApartmentState(ApartmentState.STA);

        thread.IsBackground = true;

        thread.Start();

        return completion.Task;
    }

    /// <summary>
    /// Displays the Common Dialog and Returns Its File System Result
    /// </summary>
    /// <param name="owner">Owner Window</param>
    /// <param name="folder">Starting Folder</param>
    /// <param name="name">Suggested Filename Or Null For Folder Selection</param>
    /// <param name="filterName">File Filter Description</param>
    /// <param name="pattern">File Pattern</param>
    /// <returns>Selected Path Or Null When Cancelled</returns>
    private static string? Show(nint owner, string folder, string? name, string? filterName, string? pattern)
    {
        Guid classID = name is null
            ? new("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")
            : new("C0B4E2F3-BA21-4773-8DBA-335EC946EB8B");

        INativeFileDialog dialog = CreateDialog<INativeFileDialog>(classID);
        INativeShellItem? initial = null;
        INativeShellItem? selected = null;
        nint description = 0;
        nint filePattern = 0;
        nint filter = 0;
        nint selectedName = 0;

        try
        {
            initial = CreateShellItem(folder);

            dialog.SetFolder(initial);
            dialog.GetOptions(out uint options);
            options |= FOS_NO_CHANGE_DIRECTORY | FOS_FORCE_FILESYSTEM | FOS_PATH_MUST_EXIST;

            if (name is null)
            {
                options |= FOS_PICK_FOLDERS;
            }
            else
            {
                options |= FOS_OVERWRITE_PROMPT;

                description = Marshal.StringToCoTaskMemUni(filterName);
                filePattern = Marshal.StringToCoTaskMemUni(pattern);
                filter = Marshal.AllocCoTaskMem(IntPtr.Size * 2);
                Marshal.WriteIntPtr(filter, description);
                Marshal.WriteIntPtr(filter, IntPtr.Size, filePattern);
                dialog.SetFileTypes(1, filter);
                dialog.SetFileName(name);

                if (pattern is not null && pattern.StartsWith("*.", StringComparison.Ordinal))
                {
                    dialog.SetDefaultExtension(pattern[2..]);
                }
            }

            dialog.SetOptions(options);

            int result = dialog.Show(owner);

            if (result == ERROR_CANCELLED)
            {
                return null;
            }

            Marshal.ThrowExceptionForHR(result);

            dialog.GetResult(out nint selectedPointer);
            selected = WrapObject<INativeShellItem>(selectedPointer);
            selected.GetDisplayName(SIGDN_FILESYSPATH, out selectedName);

            return Marshal.PtrToStringUni(selectedName)
                ?? throw new InvalidOperationException("The dialog returned an invalid path.");
        }
        finally
        {
            Marshal.FreeCoTaskMem(selectedName);
            Marshal.FreeCoTaskMem(filter);
            Marshal.FreeCoTaskMem(filePattern);
            Marshal.FreeCoTaskMem(description);

            ReleaseObject(selected);
            ReleaseObject(initial);
            ReleaseObject(dialog);
        }
    }

    internal static T CreateDialog<T>(Guid classID) where T : class
    {
        Guid interfaceID = typeof(T).GUID;
        Marshal.ThrowExceptionForHR(CoCreateInstance(in classID, 0, CLSCTX_INPROC_SERVER, in interfaceID, out nint pointer));
        return WrapObject<T>(pointer);
    }

    internal static INativeShellItem CreateShellItem(string path)
    {
        Guid interfaceID = typeof(INativeShellItem).GUID;
        Marshal.ThrowExceptionForHR(SHCreateItemFromParsingName(path, 0, in interfaceID, out nint pointer));
        return WrapObject<INativeShellItem>(pointer);
    }

    internal static T WrapObject<T>(nint pointer) where T : class
    {
        if (pointer == 0)
        {
            throw new InvalidOperationException("The Windows shell returned a null COM interface.");
        }

        ComObject? wrapper = null;

        try
        {
            // Unique wrappers allow deterministic release without invalidating another owner's wrapper.
            wrapper = (ComObject)new StrategyBasedComWrappers().GetOrCreateObjectForComInstance(
                pointer, CreateObjectFlags.UniqueInstance);
            return (T)(object)wrapper;
        }
        catch
        {
            wrapper?.FinalRelease();
            throw;
        }
        finally
        {
            Marshal.Release(pointer);
        }
    }

    internal static void ReleaseObject(object? value)
    {
        (value as ComObject)?.FinalRelease();
    }

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(
        in Guid classID, nint outer, uint context, in Guid interfaceID, out nint instance);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int SHCreateItemFromParsingName(
        string path, nint bindContext, in Guid interfaceID, out nint item);

    #endregion Private Methods

}
