using PKGEditorRemastered.PKGEditor.Models;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>Windows Multi-File Picker And Package-Part Selection Helpers</summary>
internal static partial class PackagePartsPicker
{

    #region Public Methods

    /// <summary>Chooses Numbered Parts On An STA Thread Without Blocking The XAML Dispatcher</summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <returns>Selected Numbered-Part Paths Or An Empty List When Cancelled</returns>
    public static Task<List<string>> PickAsync(
        nint owner
    )
    {
        return PickFilesAsync(
            owner,
            "Numbered PKG parts (*_*.pkg)\0*_*.pkg\0\0",
            "Select numbered PKG parts (<package>_<NUMBER>.pkg)"
        );
    }

    /// <summary>Chooses Multiple Files With A Native Windows File Filter</summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <param name="filter">Null-Terminated Filter Specification</param>
    /// <param name="title">Dialog Title</param>
    /// <returns>Selected Paths Or An Empty List When Cancelled</returns>
    public static Task<List<string>> PickFilesAsync(
        nint owner,
        string filter,
        string title
    )
    {
        TaskCompletionSource<List<string>> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Thread pickerThread = new(
            () =>
            {
                try
                {
                    completion.SetResult(Pick(owner, filter, title));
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

    /// <summary>Groups Selected Numbered Parts Into Distinct Packages Beginning With Part Zero</summary>
    /// <param name="paths">Selected Part Paths</param>
    /// <returns>Distinct First Parts In Selection Order</returns>
    public static List<string> GetFirstParts(
        IEnumerable<string> paths
    )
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

    /// <summary>Shows The Native Wildcard Picker Without Changing The Working Directory</summary>
    /// <param name="owner">Owning Window Handle</param>
    /// <param name="filterSpecification">Null-Terminated Filter Specification</param>
    /// <param name="dialogTitle">Dialog Title</param>
    /// <returns>Selected Paths Or An Empty List When Cancelled</returns>
    private static List<string> Pick(
        nint owner,
        string filterSpecification,
        string dialogTitle
    )
    {
        const int BUFFER_LENGTH = 65536;
        nint buffer = Marshal.AllocHGlobal(BUFFER_LENGTH * sizeof(char));
        nint filter = 0;
        nint title = 0;

        try
        {
            Marshal.WriteInt16(buffer, 0);

            filter = Marshal.StringToHGlobalUni(filterSpecification);

            title = Marshal.StringToHGlobalUni(dialogTitle);

            NativeFileDialogModel dialog = new()
            {
                Size = Marshal.SizeOf<NativeFileDialogModel>(),
                Owner = owner,
                Filter = filter,
                FilterIndex = 1,
                File = buffer,
                MaximumFile = BUFFER_LENGTH,
                Title = title,
                Flags = 0x00080000 | 0x00000200 | 0x00000800 | 0x00001000 | 0x00000008
            };

            if (!GetOpenFileName(ref dialog))
            {
                int error = CommDlgExtendedError();

                if (error != 0)
                {
                    throw new Win32Exception(error, $"The file picker failed (0x{error:X}).");
                }

                return [];
            }

            List<string> parts = [];
            int position = 0;

            while (position < BUFFER_LENGTH)
            {
                string value = Marshal.PtrToStringUni(buffer + position * sizeof(char))
                    ?? throw new InvalidOperationException("The file picker returned an invalid filename.");

                if (value.Length == 0)
                {
                    break;
                }

                parts.Add(value);

                position += value.Length + 1;
            }

            if (parts.Count <= 1)
            {
                return parts;
            }

            return [.. parts.Skip(1).Select(name => Path.Combine(parts[0], name))];
        }
        finally
        {
            Marshal.FreeHGlobal(title);
            Marshal.FreeHGlobal(filter);
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>Displays The Unicode Windows Open Dialog</summary>
    /// <param name="dialog">Native Dialog Options</param>
    /// <returns>Whether Files Were Selected</returns>
    [LibraryImport("comdlg32.dll", EntryPoint = "GetOpenFileNameW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetOpenFileName(
        ref NativeFileDialogModel dialog
    );

    /// <summary>Retrieves A Native Dialog Failure Code Or Zero For Cancellation</summary>
    /// <returns>Native Dialog Error Code</returns>
    [LibraryImport("comdlg32.dll")]
    private static partial int CommDlgExtendedError();

    #endregion Private Methods

}
