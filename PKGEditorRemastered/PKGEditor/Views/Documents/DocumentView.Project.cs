using PKGEditorRemastered.GP4;
using PKGEditorRemastered.GP4.Enums;
using PKGEditorRemastered.PKGEditor.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using PKGEditorRemastered.SFO;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// New Documents and Persistent GP4 Project Editing
/// </summary>
public partial class DocumentView
{

    #region Fields

    /// <summary>
    /// Unsaved GP4 Project Changes
    /// </summary>
    private bool _gp4Modified;

    #endregion Fields

    #region Public Methods

    /// <summary>
    /// Initializes a New Empty Editable Document
    /// </summary>
    /// <param name="project">Whether To Create A GP4 Project Instead Of SFO</param>
    public void InitializeNew(bool project)
    {
        if (project)
        {
            _loadedGp4 = GP4Project.Create(VOLUME_TYPE.PKGPS4ACData);

            OutputPathEntry.Text = LastUsedPathPreference.GetGP4OutputPath();

            ShowDocument(new FileSummaryModel("GP4 project", null, _loadedGp4));

            _gp4Modified = true;
        }
        else
        {
            _loadedSfo = new ParamSFO();

            ShowDocument(new FileSummaryModel("SFO document", null, null, sfo: _loadedSfo));

            _sfoModified = true;
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Saves the Active Editable Document to Its Current or a New Path
    /// </summary>
    /// <param name="saveAs">Whether To Choose Another Destination</param>
    public async Task SaveDocumentAsync(bool saveAs = false)
    {
        if (
            IsBusy
            || (
                _loadedSfo is null
                && _loadedGp4 is null
            )
        )
        {
            return;
        }

        if (_loadedSfo is not null && SFOEditor.HasPendingEdits)
        {
            await _owner.DisplayAlertAsync("Unapplied changes", "Apply or discard editor inputs before saving.", "OK");

            return;
        }

        await RunOperationAsync("Saving document", async () =>
        {
            string path = _selectedFilePath;

            if (saveAs)
            {
                string? chosen = await _owner.PickDocumentSavePathAsync(_loadedGp4 is not null, Path.GetFileName(path));

                path = chosen ?? throw new OperationCanceledException();
            }

            _owner.EnsureDocumentDestinationAvailable(this, path);

            if (_loadedGp4 is GP4Project project)
            {
                GP4Editor.ApplyChanges();

                GP4Project saved = await Task.Run(() => SaveProject(project, _selectedFilePath, path));

                _loadedGp4 = saved;

                GP4Editor.Load(saved, path);

                _gp4Modified = false;
            }
            else if (_loadedSfo is ParamSFO sfo)
            {
                await Task.Run(() => SaveSFO(sfo, path));

                _sfoModified = false;
            }

            _selectedFilePath = path;

            SelectedFileLabel.Text = path;

            StateChanged?.Invoke(this, EventArgs.Empty);
        });
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Marks Project Edits as Unsaved
    /// </summary>
    /// <param name="sender">Project Editor</param>
    /// <param name="e">Change Event</param>
    private void OnGP4Changed(object? sender, EventArgs e)
    {
        _gp4Modified = true;

        UpdateGP4Counts();

        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Updates the GP4 Directory and File Totals in the Document Status Area
    /// </summary>
    private void UpdateGP4Counts()
    {
        GP4CountsLabel.IsVisible = _loadedGp4 is not null;

        if (_loadedGp4 is not null)
        {
            GP4CountsLabel.Text = $"Directories: {GP4Editor.DirectoryCount:N0}   Files: {GP4Editor.FileCount:N0}";
        }
    }

    /// <summary>
    /// Saves a GP4 Project Atomically Without Truncating an Existing Project on Failure
    /// </summary>
    /// <param name="project">Project Data</param>
    /// <param name="originalPath">Current Project Path</param>
    /// <param name="path">Destination Path</param>
    /// <returns>Saved Project With Rebased Source Paths</returns>
    private static GP4Project SaveProject(
        GP4Project project,
        string originalPath,
        string path
    )
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(path))
            ?? throw new InvalidOperationException("The project directory is unavailable.");

        string originalDirectory = Path.GetDirectoryName(Path.GetFullPath(originalPath))
            ?? throw new InvalidOperationException("The original project directory is unavailable.");

        string destination = Path.GetFullPath(path);

        if (project.Files.Files.Any(file => string.Equals(destination,
            Path.GetFullPath(Path.Combine(originalDirectory, file.SourcePath)), StringComparison.OrdinalIgnoreCase)))
        {
            throw new IOException("The project destination must not overwrite a source file.");
        }

        GP4Project saved = project;

        if (!string.Equals(originalDirectory, directory, StringComparison.OrdinalIgnoreCase))
        {
            using MemoryStream copy = new();

            GP4Project.WriteTo(project, copy);

            copy.Position = 0;

            saved = GP4Project.ReadFrom(copy);

            foreach (GP4.Models.GP4FileModel file in saved.Files.Files)
            {
                string source = Path.GetFullPath(Path.Combine(originalDirectory, file.SourcePath));

                file.OriginalPath = Path.GetRelativePath(directory, source);
            }
        }

        string temporary = Path.Combine(directory, Path.GetRandomFileName());
        bool created = false;

        try
        {
            using (FileStream output = new(temporary, FileMode.CreateNew, FileAccess.Write))
            {
                created = true;

                GP4Project.WriteTo(saved, output);
            }

            File.Move(temporary, path, true);

            return saved;
        }
        finally
        {
            if (created && File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }

    #endregion Private Methods

}
