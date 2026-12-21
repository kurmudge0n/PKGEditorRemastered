# PKG Editor Remastered

PKG Editor Remastered is a Windows desktop application for inspecting and working with PS4 PKG packages, PFS images, GP4 projects, and SFO metadata. It combines the editor and its format-handling code in a single .NET MAUI application.

## Screenshots

### Package information and headers

| Dark mode | Light mode |
|---|---|
| ![PKG package information, artwork, and header details in dark mode](docs/screenshots/package-info.png) | ![PKG package information, artwork, and header details in light mode](docs/screenshots/package-info-light.png) |

The package view combines copyable package information, artwork, package and PFS header trees, and document tabs for entries, files, SFO metadata, and digest validation.

### GP4 project editor

| Dark mode | Light mode |
|---|---|
| ![GP4 project editor in dark mode](docs/screenshots/gp4-editor.png) | ![GP4 project editor in light mode](docs/screenshots/gp4-editor-light.png) |

The GP4 editor provides package metadata and an independently scrolling project-file browser with directory navigation and file editing controls.

### Merge PKG parts

| Dark mode | Light mode |
|---|---|
| ![Merge PKG parts tool in dark mode](docs/screenshots/merge-pkg-parts.png) | ![Merge PKG parts tool in light mode](docs/screenshots/merge-pkg-parts-light.png) |

The Merge PKG Parts tool discovers and combines numbered package parts, with an editable destination and progress reporting.

## Requirements and dependencies

- **Runtime:** 64-bit Windows 10 version 2004 (build 19041) or later. The project targets `win-x64` and is configured as an unpackaged Windows application. Deployment prerequisites depend on how the application is published.
- **Build:** The .NET 10 SDK and the .NET MAUI Windows workload. `global.json` selects SDK `10.0.405` with roll-forward to a later patch in the same feature band. A Windows development environment with the required MAUI and Windows SDK components is needed.
- **NuGet packages:** `Microsoft.Maui.Controls` 10.0.130, `Microsoft.Extensions.Logging.Debug` 11.0.1, and [WinUI.TableView](https://github.com/w-ahmad/WinUI.TableView) 1.5.2. NuGet restores their transitive dependencies when building.
- **Optional:** 010 Editor can use the binary templates in `PKGEditorRemastered\BinaryTemplates`; it is not required to run the application.

From the solution directory, build with:

```powershell
dotnet build PKGEditorRemastered.sln --configuration Release
```

The solution provides Debug and Release configurations. Open `PKGEditorRemastered.sln` in Visual Studio with .NET MAUI development support to build and debug the application there.

## Windows releases

Releases are unpackaged, self-contained Windows x64 ZIP archives containing the application, the .NET runtime, and Windows App SDK files. On Windows 10 version 2004 or later, extract the **entire** archive to a folder and run `PKGEditorRemastered.exe`. Keep the files together; the executable is not a standalone file. The archive is not code-signed, so Windows may display a security warning. Only run releases obtained from a trusted source.

To prepare a GitHub release:

1. Commit and push the changes to release, including the release workflow, to GitHub.
2. Create and push a tag using the form `vMAJOR.MINOR.PATCH`, for example `v1.2.3`. Each component must be a number from 0 to 65534, without leading zeroes.
3. GitHub Actions installs the SDK and MAUI Windows workload, publishes the tagged source, and creates a draft release with generated notes, the ZIP, and a `.sha256` checksum. The tag also determines the application's assembly and file versions.
4. Review the workflow run, test the downloaded ZIP, edit the draft release notes, and publish the draft on GitHub when ready. The workflow does not publish the release automatically.

The workflow requires GitHub Actions to be enabled and permission for its `GITHUB_TOKEN` to write repository contents. To retry using the current workflow without moving an existing tag, open **Actions > Windows release > Run workflow**, select the default branch, and enter the existing tag in the **Existing release tag** field. The workflow checks out and builds that tag. It does not overwrite existing releases: if a release for the tag already exists, manage it in GitHub before retrying. Workflow artifacts are also available from the Actions run, subject to GitHub's retention policy.

To publish a local self-contained build from the solution directory:

```powershell
dotnet publish PKGEditorRemastered\PKGEditorRemastered.csproj --framework net10.0-windows10.0.19041.0 --configuration Release --runtime win-x64 --self-contained true -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
```

The published files are placed in `PKGEditorRemastered\bin\Release\net10.0-windows10.0.19041.0\win-x64\publish`. Local builds use the version declared in the project unless version properties are overridden. A clean Windows machine is recommended for testing release dependencies before publication.

## Opening and managing documents

Use **File > Open**, drag files onto the main window, or supply filenames as command-line arguments. Supported extensions are `.pkg`, `.gp4`, `.sfo`, `.pfs`, and `.dat`; documents open in separate tabs. **File > New** creates a GP4 project or SFO file. Use **Save**, **Save As**, **Close**, and **Exit** to manage documents; unsaved changes and active operations are guarded. GP4 Save As rebases relative source paths so they still refer to the same files.

If a file cannot be loaded, the application displays its name and the reason. Dismissing the error closes the failed tab without closing other documents. The interface initially follows the Windows light or dark theme; the title-bar theme button changes the theme and saves the selection for the next launch. Long-running work displays progress when it can be measured, or an activity indicator otherwise.

## PKG packages

Open a PKG to inspect its information, artwork, entries, embedded SFO metadata, files, and validation results.

- **Info and headers:** Inspect copyable package information and expandable PKG, outer PFS, and inner PFS header trees. The inner header requires valid file-system keys.
- **Entries:** Browse package entries, preview an embedded parameter SFO, and export stored or decrypted entry bytes. Decryption requires appropriate keys or a valid passcode.
- **Files:** Unlock and browse the package file system, then export files or directory trees as described below.
- **SFO:** Inspect metadata fields and descriptions. Field preparation and grid display show progress separately.
- **Validate:** Run package digest checks and inspect the result details. Checks requiring unavailable keys remain unverified. Digest results are only valid for packages created with this application; progress is weighted by bytes read, not estimated time remaining.
- **Export to GP4 Project:** Extract the package files and create a GP4 project in the selected destination, with file-count progress.

## PFS browsing and extraction

Package file systems can be opened with a passcode, EKPFS key, or XTS data and tweak keys. Standalone PFS images support EKPFS or XTS keys. EKPFS values require 64 hexadecimal characters; each XTS key requires 32. After unlocking a package, **Change Keys** returns to the key fields.

The directory tree shows folders; selecting one lists its immediate files. Expand or collapse folders using the tree arrows. The file and entry grids support resizable columns, sorting, and copyable cell text.

- Select files with the row checkboxes or the current folder's select-all checkbox, then choose **Export Selected Files**. This exports only the selected files in that folder, not its subdirectories. A single file can be renamed during export.
- Choose **Export Directory** on a tree node to export its complete subtree, including empty directories.
- PFSC files are decompressed when necessary during normal export; **Export Stored Bytes** preserves their stored compressed bytes.

Existing destinations require confirmation. Recursive export checks destinations before writing and does not allow paths through symbolic links or junctions. If extraction fails, the application reports how many files were already exported. Reload the browser if the source package or image has changed.

**Key security:** Successful package keys are stored in plaintext in `%APPDATA%\PKG Editor Remastered\keydb.json` and reused for that package. Protect this file as sensitive key material. The legacy LibOrbisPkg key database is not imported automatically.

## GP4 project editor

Create or open a GP4 project to edit package and volume metadata, passcode, entitlement key, and creation-date settings. The project browser has an independently scrolling directory tree and file list; the tree width can be adjusted. The list shows the selected directory's immediate files and supports sorting without changing project order.

Add files of any type, import directories recursively, create or rename folders, and edit file source and target paths. Use the context menus or keyboard shortcuts to rename or remove project entries; removing an entry does not delete its source file. Files and directories can also be dragged onto the list. Imports reject duplicate targets and do not merge existing directories.

Build a PKG or PFS from the project by choosing an output path. Builds apply editor drafts, validate the project, block errors, and ask for confirmation of warnings or replacements. Source files are protected, and outputs are staged to preserve existing images if a build fails.

The GP4 output path is remembered independently of paths used to open files. Other file and folder dialogs also remember locations for their respective workflows. If a remembered folder no longer exists, the application defaults to Documents.

## SFO editor

Create, open, edit, and save SFO documents using the generic value table or the guided editor. Guided fields include category, Content ID and TITLE_ID, title and version, application type, download size, and 32-bit ATTRIBUTE and ATTRIBUTE2 flags. ATTRIBUTE2 flags appear when enabled. **Load AC Defaults** and **Load GP Defaults** load the available templates. Apply or discard pending or conflicting drafts before saving or committing conflicting changes.

Signed SFO containers and files with values that cannot be preserved are read-only. Incomplete or malformed SFO files are rejected with a load error.

## Tools

- **Merge PKG Parts:** Select numbered files named `<package>_<NUMBER>.pkg`. The application discovers contiguous parts, including part zero when a later part is selected. One package is saved to a chosen PKG file; multiple packages are saved to a chosen existing folder as `<package>.pkg`. The tool validates sizes and output names, protects source parts, confirms replacement, and reports byte-weighted progress. If a later job fails, it reports how many packages were already saved.
- **Crypto Debugger:** Open a PFS image, provide EKPFS derivation inputs or XTS data and tweak keys, and inspect selectable previews of the first sector and header.
- **Set PKG/PFS File Metadata:** Restore creation and modification timestamps from PFS header data for selected PKG or DAT files; failures are reported per file.

**Close** exits Merge PKG Parts or Crypto Debugger and resets that tool's fields. **Help > About** shows application version and repository information.

## What's different from the original project

PKG Editor Remastered builds on [maxton's LibOrbisPkg](https://github.com/maxton/LibOrbisPkg). Compared with the original project's separate WinForms editor and library projects, this version has a Windows-targeted .NET 10 MAUI interface and combines the editor and format sources in one project and assembly. Highlights of the remastered application include:

- A tabbed document workspace with a persistent light/dark theme, selectable text, and sortable, resizable native grids.
- A GP4 editor with an adjustable directory tree, file-list operations, project validation, and staged PKG/PFS builds.
- A guided SFO editor, package header and digest views, and PFS browsing with file and recursive directory export.
- Dedicated merge and crypto-debugging views, operation progress, and load-error dialogs that close failed tabs.

The solution does not include the original project's separate PkgTool command-line utility; command-line arguments here open documents in the graphical application. The source root namespace is now `PKGEditorRemastered` rather than `LibOrbisPkg`. Consumers of the original library must update imports and account for API and type changes rather than assuming binary compatibility. The current source separates format code, shared helpers, and feature-specific application views under the `PKGEditorRemastered` project. Auxiliary 010 Editor templates are grouped in the project's `BinaryTemplates` folder, with related includes kept together.

## License

See [LICENSE.txt](LICENSE.txt) for the GNU Lesser General Public License, version 3. Third-party dependencies have their own licenses; WinUI.TableView is MIT-licensed.

