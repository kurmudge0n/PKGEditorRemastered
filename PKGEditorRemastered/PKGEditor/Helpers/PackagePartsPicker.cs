using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Windows Multi-File Picker and Package-Part Selection Helpers
/// </summary>
internal static partial class PackagePartsPicker
{

    #region Constants

    private const uint FILE_SYSTEM_PATH = 0x80058000;
    private const int ERROR_CANCELLED = unchecked((int)0x800704C7);

    #endregion Constants

    #region Public Methods

    /// <summary>
    /// Chooses Numbered Parts on an STA Thread Without Blocking the XAML Dispatcher
    /// </summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <returns>Selected Numbered-Part Paths Or An Empty List When Cancelled</returns>
    public static Task<List<string>> PickAsync(nint owner)
    {
        return PickFilesAsync(
            owner,
            "Numbered PKG parts (*_*.pkg)\0*_*.pkg\0\0",
            "Select numbered PKG parts (<package>_<NUMBER>.pkg)",
            LastUsedPathKeys.MERGE_INPUT
        );
    }

    /// <summary>
    /// Chooses Multiple Files with a Native Windows File Filter
    /// </summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <param name="filter">Null-Terminated Filter Specification</param>
    /// <param name="title">Dialog Title</param>
    /// <param name="preferenceKey">Workflow Preference Key</param>
    /// <param name="allowMultiple">Whether Multiple Files Can Be Selected</param>
    /// <returns>Selected Paths Or An Empty List When Cancelled</returns>
    public static Task<List<string>> PickFilesAsync(
        nint owner,
        string filter,
        string title,
        string preferenceKey,
        bool allowMultiple = true
    )
    {
        TaskCompletionSource<List<string>> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Thread pickerThread = new(
            () =>
            {
                try
                {
                    completion.SetResult(Pick(owner, filter, title, preferenceKey, allowMultiple));
                }
                catch (Exception ex)
                {
                    completion.SetException(ex);
                }
            }
        );

        pickerThread.SetApartmentState(ApartmentState.STA);

        pickerThread.IsBackground = true;

        pickerThread.Start();

        return completion.Task;
    }

    /// <summary>
    /// Groups Selected Numbered Parts Into Distinct Packages Beginning with Part Zero
    /// </summary>
    /// <param name="paths">Selected Part Paths</param>
    /// <returns>Distinct First Parts In Selection Order</returns>
    public static List<string> GetFirstParts(IEnumerable<string> paths)
    {
        List<string> retVal = [];

        HashSet<string> packages = new(StringComparer.OrdinalIgnoreCase);

        foreach (string path in paths)
        {
            string fullPath = Path.GetFullPath(path);
            string name = Path.GetFileNameWithoutExtension(fullPath);
            int separator = name.LastIndexOf('_');

            string number = separator >= 0
                ? name[(separator + 1)..]
                : string.Empty;

            if (
                !Path.GetExtension(fullPath).Equals(".pkg", StringComparison.OrdinalIgnoreCase)
                || separator <= 0
                || number.Length == 0
                || !number.All(char.IsAsciiDigit)
                || !int.TryParse(number, out int index)
                || number != index.ToString(System.Globalization.CultureInfo.InvariantCulture)
            )
            {
                throw new InvalidDataException($"Select numbered PKG parts named <package>_<NUMBER>.pkg: {path}");
            }

            string directory = Path.GetDirectoryName(fullPath)
                ?? throw new InvalidDataException("Missing input directory.");

            string firstPart = Path.Combine(directory, $"{name[..separator]}_0.pkg");

            if (!File.Exists(fullPath) || !File.Exists(firstPart))
            {
                throw new FileNotFoundException("The selected part and its package's part 0 must exist.", firstPart);
            }

            if (packages.Add(firstPart))
            {
                retVal.Add(firstPart);
            }
        }

        return retVal;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Shows the Native Wildcard Picker Without Changing the Working Directory
    /// </summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <param name="filterSpecification">Null-Terminated Filter Specification</param>
    /// <param name="dialogTitle">Dialog Title</param>
    /// <param name="preferenceKey">Workflow Preference Key</param>
    /// <param name="allowMultiple">Whether Multiple Files Can Be Selected</param>
    /// <returns>Selected Paths Or An Empty List When Cancelled</returns>
    private static List<string> Pick(
        nint owner,
        string filterSpecification,
        string dialogTitle,
        string preferenceKey,
        bool allowMultiple
    )
    {
        string[] filterParts = filterSpecification.Split('\0');

        if (filterParts.Length < 2 || string.IsNullOrEmpty(filterParts[0]) || string.IsNullOrEmpty(filterParts[1]))
        {
            throw new ArgumentException("The file filter is invalid.", nameof(filterSpecification));
        }

        INativeFileOpenDialog dialog = NativePathPicker.CreateDialog<INativeFileOpenDialog>(
            new Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7"));
        INativeShellItem? initial = null;
        INativeShellItemArray? items = null;
        nint description = 0;
        nint pattern = 0;
        nint filter = 0;

        try
        {
            initial = NativePathPicker.CreateShellItem(LastUsedPathPreference.GetFolder(preferenceKey));

            dialog.SetFolder(initial);
            dialog.SetTitle(dialogTitle);
            dialog.GetOptions(out uint options);
            options |= 0x00000008 | 0x00000040 | 0x00000800 | 0x00001000;

            if (allowMultiple)
            {
                options |= 0x00000200;
            }

            dialog.SetOptions(options);

            description = Marshal.StringToCoTaskMemUni(filterParts[0]);
            pattern = Marshal.StringToCoTaskMemUni(filterParts[1]);
            filter = Marshal.AllocCoTaskMem(IntPtr.Size * 2);
            Marshal.WriteIntPtr(filter, description);
            Marshal.WriteIntPtr(filter, IntPtr.Size, pattern);
            dialog.SetFileTypes(1, filter);

            int result = dialog.Show(owner);

            if (result == ERROR_CANCELLED)
            {
                return [];
            }

            Marshal.ThrowExceptionForHR(result);

            dialog.GetResults(out nint itemsPointer);
            items = NativePathPicker.WrapObject<INativeShellItemArray>(itemsPointer);
            items.GetCount(out uint count);

            List<string> selectedPaths = [];

            for (uint index = 0; index < count; index++)
            {
                items.GetItemAt(index, out nint itemPointer);
                INativeShellItem item = NativePathPicker.WrapObject<INativeShellItem>(itemPointer);
                nint name = 0;

                try
                {
                    item.GetDisplayName(FILE_SYSTEM_PATH, out name);

                    string path = Marshal.PtrToStringUni(name)
                        ?? throw new InvalidOperationException("The file picker returned an invalid filename.");

                    selectedPaths.Add(path);
                    LastUsedPathPreference.Remember(preferenceKey, path);
                }
                finally
                {
                    Marshal.FreeCoTaskMem(name);
                    NativePathPicker.ReleaseObject(item);
                }
            }

            return selectedPaths;
        }
        finally
        {
            Marshal.FreeCoTaskMem(filter);
            Marshal.FreeCoTaskMem(pattern);
            Marshal.FreeCoTaskMem(description);

            NativePathPicker.ReleaseObject(items);
            NativePathPicker.ReleaseObject(initial);
            NativePathPicker.ReleaseObject(dialog);
        }
    }

    #endregion Private Methods

}
