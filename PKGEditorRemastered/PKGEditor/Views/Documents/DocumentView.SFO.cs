using PKGEditorRemastered.PKGEditor.Models;
using PKGEditorRemastered.SFO;
using PKGEditorRemastered.SFO.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PKGEditorRemastered.PKGEditor.Views.Documents;

/// <summary>
/// Deferred Display of Read-Only Package SFO Metadata
/// </summary>
public partial class DocumentView
{

    #region Fields

    /// <summary>
    /// Package SFO Rows Awaiting Display
    /// </summary>
    private List<object>? _preparedPackageSFO;

    /// <summary>
    /// Whether Package SFO Preparation or Display Is Active
    /// </summary>
    private bool _packageSFOPreparing;

    /// <summary>
    /// Whether Package SFO Rows Have Been Published
    /// </summary>
    private bool _packageSFODisplayed;

    /// <summary>
    /// Identifies the Current Document Summary
    /// </summary>
    private int _packageSFOGeneration;

    #endregion Fields

    #region Private Methods

    /// <summary>
    /// Clears Package SFO Rows and Invalidates Previous Preparation
    /// </summary>
    private void ResetPackageSFO()
    {
        _packageSFOGeneration++;

        _packageSFOPreparing = false;

        _packageSFODisplayed = false;

        _preparedPackageSFO = null;

        PKGSFOGrid.SetItems([]);

        SFOProgressPanel.IsVisible = false;

        SFOActivityIndicator.IsRunning = false;
    }

    /// <summary>
    /// Prepares Package SFO Rows After the Empty Panel Has Started Rendering
    /// </summary>
    private async void EnsurePackageSFODisplayed()
    {
        if (_packageSFOPreparing || _packageSFODisplayed || _loadedPkg is null)
        {
            return;
        }

        int generation = _packageSFOGeneration;

        ParamSFO? sfo = _loadedPkg.ParamSFO?.ParamSFO;

        _packageSFOPreparing = true;

        SFOProgressPanel.IsVisible = true;

        SFOProgressBar.IsVisible = _preparedPackageSFO is null;

        SFOProgressBar.Progress = 0;

        SFOActivityIndicator.IsVisible = _preparedPackageSFO is not null;

        SFOActivityIndicator.IsRunning = _preparedPackageSFO is not null;

        SFOProgressLabel.Text = _preparedPackageSFO is null ? "Preparing SFO fields" : "Displaying SFO fields";

        try
        {
            if (!await WaitForDocumentFrameAsync() || generation != _packageSFOGeneration)
            {
                return;
            }

            if (_preparedPackageSFO is null)
            {
                int total = sfo?.Values.Count ?? 0;

                Progress<int> progress = new(completed =>
                {
                    if (
                        generation == _packageSFOGeneration
                        && _packageSFOPreparing
                        && _preparedPackageSFO is null
                        && total > 0
                    )
                    {
                        SFOProgressBar.Progress = (double)completed / total;

                        SFOProgressLabel.Text = $"Preparing SFO fields ({completed:N0}/{total:N0})";
                    }
                });

                List<object> rows = await Task.Run(() => PreparePackageSFO(sfo, progress));

                if (generation != _packageSFOGeneration)
                {
                    return;
                }

                _preparedPackageSFO = rows;
            }

            if (!IsVisible || !PKGSFOPanel.IsVisible || Handler is null)
            {
                return;
            }

            SFOProgressBar.IsVisible = false;

            SFOActivityIndicator.IsVisible = true;

            SFOActivityIndicator.IsRunning = true;

            SFOProgressLabel.Text = "Displaying SFO fields";

            if (
                !await WaitForDocumentFrameAsync()
                || generation != _packageSFOGeneration
                || !IsVisible
                || !PKGSFOPanel.IsVisible
                || Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement { IsLoaded: true }
                || _preparedPackageSFO is not List<object> rowsToDisplay
            )
            {
                return;
            }

            PKGSFOGrid.SetItems(rowsToDisplay);

            _packageSFODisplayed = true;

            _preparedPackageSFO = null;

            _ = await WaitForDocumentFrameAsync();

            if (generation == _packageSFOGeneration)
            {
                SFOProgressPanel.IsVisible = false;

                SFOActivityIndicator.IsRunning = false;
            }
        }
        catch (Exception ex)
        {
            if (generation == _packageSFOGeneration)
            {
                SFOActivityIndicator.IsRunning = false;

                SFOActivityIndicator.IsVisible = false;

                SFOProgressBar.IsVisible = false;

                SFOProgressLabel.Text = $"Could not display SFO fields: {ex.Message}. Select SFO to retry";
            }
        }
        finally
        {
            if (generation == _packageSFOGeneration)
            {
                _packageSFOPreparing = false;
            }
        }
    }

    /// <summary>
    /// Creates Read-Only Field Rows Without Accessing UI Controls
    /// </summary>
    /// <param name="sfo">Package SFO Or Null</param>
    /// <param name="progress">Completed Field Reporter</param>
    /// <returns>Prepared Field Rows</returns>
    private static List<object> PreparePackageSFO(ParamSFO? sfo, IProgress<int> progress)
    {
        List<object> rows = new(sfo?.Values.Count ?? 0);

        if (sfo is not null)
        {
            long nextReport = 0;

            foreach (ValueModel value in sfo.Values)
            {
                rows.Add(new HeaderDetailModel(value.Name, value.ToString() ?? string.Empty));

                long now = Environment.TickCount64;

                if (now >= nextReport)
                {
                    progress.Report(rows.Count);

                    nextReport = now + 100;
                }
            }
        }

        progress.Report(rows.Count);

        return rows;
    }

    #endregion Private Methods

}
