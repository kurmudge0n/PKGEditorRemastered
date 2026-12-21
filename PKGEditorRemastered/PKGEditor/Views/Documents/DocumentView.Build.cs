using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.GP4.Helpers;
using PKGEditorRemastered.GP4.Models;
using PKGEditorRemastered.PFS.Builders;
using PKGEditorRemastered.PFS.Models;
using PKGEditorRemastered.PKG.Helpers;
using PKGEditorRemastered.PKG.Models;
using PKGEditorRemastered.PKGEditor.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// Validated and Atomic Project Build Commands
/// </summary>
public partial class DocumentView
{

    #region Private Methods

    /// <summary>
    /// Applies Drafts and Validates a Project Before Building Its Image
    /// </summary>
    /// <param name="pfs">Whether To Build A PFS Image Instead Of A Package</param>
    private async Task BuildProjectAsync(bool pfs)
    {
        if (_loadedGp4 is not GP4Project project)
        {
            return;
        }

        LastUsedPathPreference.RememberGP4OutputPath(OutputPathEntry.Text);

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

            await using OperationProgressDialog dialog = new(
                _owner.CurrentDialogPage,
                pfs ? "Building PFS image" : "Building package"
            );
            IProgress<string> progress = new Progress<string>(message => dialog.Report(message));
            IProgress<(int Completed, int Total, string Message)> fileProgress =
                new Progress<(int Completed, int Total, string Message)>(report =>
                    dialog.Report(report.Message, report.Total == 0 ? null : (double)report.Completed / report.Total)
                );

            await Task.Run(
                () => WriteProjectImage(project, directory, output, pfs, progress, fileProgress, dialog.Token),
                dialog.Token
            );

            LastUsedPathPreference.RememberGP4OutputPath(OutputPathEntry.Text);
        }, showInlineProgress: false);
    }

    /// <summary>
    /// Builds Through a Temporary File So Failed Builds Preserve Existing Outputs
    /// </summary>
    /// <param name="project">Validated Project</param>
    /// <param name="directory">Source Base Directory</param>
    /// <param name="output">Destination Path</param>
    /// <param name="pfs">Whether To Build PFS</param>
    /// <param name="progress">Build Messages</param>
    /// <param name="cancellationToken">Cancellation Token</param>
    private static void WriteProjectImage(
        GP4Project project,
        string directory,
        string output,
        bool pfs,
        IProgress<string> progress,
        IProgress<(int Completed, int Total, string Message)> fileProgress,
        CancellationToken cancellationToken
    )
    {
        string outputDirectory = Path.GetDirectoryName(output)
            ?? throw new InvalidOperationException("The output directory is unavailable.");

        _ = Directory.CreateDirectory(outputDirectory);

        string temporary = Path.Combine(outputDirectory, Path.GetRandomFileName());

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            PKGPropertiesModel properties = PKGPropertiesModel.FromGP4(project, directory);

            if (pfs)
            {
                using FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write);

                new PFSBuilder(
                    PFSPropertiesModel.MakeInnerPFSProps(properties),
                    progress.Report,
                    fileProgress,
                    cancellationToken
                ).WriteImage(stream, cancellationToken);
            }
            else
            {
                _ = new PKGBuilder(properties).Write(temporary, progress.Report, fileProgress, cancellationToken);
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporary, output, true);
            progress.Report($"Saved to {output}");
            fileProgress.Report((1, 1, "Build complete"));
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
