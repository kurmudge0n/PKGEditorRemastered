using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Helpers;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PFS.Builders;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// Validated And Atomic Project Build Commands
/// </summary>
public partial class DocumentView
{

    #region Private Methods

    /// <summary>
    /// Applies Drafts And Validates A Project Before Building Its Image
    /// </summary>
    /// <param name="pfs">Whether To Build A PFS Image Instead Of A Package</param>
    private async Task BuildProjectAsync(
        bool pfs
    )
    {
        if (_loadedGp4 is not GP4Project project)
        {
            return;
        }

        IProgress<string> progress = new Progress<string>(message => ProgressLabel.Text = message);

        await RunOperationAsync(pfs ? "Building PFS image" : "Building package", async () =>
        {
            GP4Editor.ApplyChanges();

            string projectPath = Path.GetFullPath(_selectedFilePath);

            string directory = Path.GetDirectoryName(projectPath)
                ?? throw new InvalidOperationException("The input directory is unavailable.");

            List<ValidateResultModel> results = await Task.Run(() => GP4Validators.ValidateProject(project, directory));

            if (results.Any(result => result.Type == VALIDATION_RESULT_TYPE.Fatal))
            {
                throw new InvalidOperationException(string.Join(Environment.NewLine,
                    results.Select(result => $"{result.Type}: {result.Message}")));
            }

            if (
                results.Count > 0
                && !await _owner.DisplayAlertAsync(
                    "Project validation warnings",
                    string.Join(Environment.NewLine, results.Select(result => result.Message)),
                    "Build anyway",
                    "Cancel"
                )
            )
            {
                throw new OperationCanceledException();
            }

            string output = Path.GetFullPath(ResolveOutputFilePath(OutputPathEntry.Text, projectPath,
                pfs ? "Project.dat" : project.Volume.Package.ContentID + ".pkg", pfs ? ".dat" : ".pkg"));

            if (
                string.Equals(output, projectPath, StringComparison.OrdinalIgnoreCase)
                || project.Files.Files.Any(file => string.Equals(output,
                    Path.GetFullPath(Path.Combine(directory, file.SourcePath)), StringComparison.OrdinalIgnoreCase))
            )
            {
                throw new IOException("The build destination must not overwrite the project or any source file.");
            }

            if (
                File.Exists(output)
                && !await _owner.DisplayAlertAsync(
                    "Replace output?",
                    $"Replace {Path.GetFileName(output)}?",
                    "Replace",
                    "Cancel"
                )
            )
            {
                throw new OperationCanceledException();
            }

            await Task.Run(() => WriteProjectImage(project, directory, output, pfs, progress));
        });
    }

    /// <summary>
    /// Builds Through A Temporary File So Failed Builds Preserve Existing Outputs
    /// </summary>
    /// <param name="project">Validated Project</param>
    /// <param name="directory">Source Base Directory</param>
    /// <param name="output">Destination Path</param>
    /// <param name="pfs">Whether To Build PFS</param>
    /// <param name="progress">Build Messages</param>
    private static void WriteProjectImage(
        GP4Project project,
        string directory,
        string output,
        bool pfs,
        IProgress<string> progress
    )
    {
        string outputDirectory = Path.GetDirectoryName(output)
            ?? throw new InvalidOperationException("The output directory is unavailable.");

        Directory.CreateDirectory(outputDirectory);

        string temporary = Path.Combine(outputDirectory, Path.GetRandomFileName());

        try
        {
            PKGPropertiesModel properties = PKGPropertiesModel.FromGP4(project, directory);

            if (pfs)
            {
                using FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write);

                new PFSBuilder(PFSPropertiesModel.MakeInnerPFSProps(properties), message => progress.Report(message))
                    .WriteImage(stream);
            }
            else
            {
                new PKGBuilder(properties).Write(temporary, message => progress.Report(message));
            }

            File.Move(temporary, output, true);
            progress.Report($"Saved to {output}");
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }

    #endregion Private Methods

}
