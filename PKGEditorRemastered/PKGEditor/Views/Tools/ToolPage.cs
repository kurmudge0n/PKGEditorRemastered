namespace PKGEditorRemastered.PKGEditor.Views.Tools;

/// <summary>
/// Hosts A Tool With Close-Only Navigation
/// </summary>
public sealed partial class ToolPage : ContentPage
{

    #region Constructors

    /// <summary>
    /// Creates A Tool Page Without Navigation Bar Or Back Button
    /// </summary>
    /// <param name="content">Tool Content</param>
    public ToolPage(
        View content
    )
    {
        Title = string.Empty;

        Content = content;

        NavigationPage.SetHasNavigationBar(this, false);
        NavigationPage.SetHasBackButton(this, false);
    }

    #endregion Constructors

    #region Protected Methods

    /// <summary>
    /// Prevents Back Navigation From Bypassing The Tool's Close Guard
    /// </summary>
    /// <returns>Whether The Back Request Was Handled</returns>
    protected override bool OnBackButtonPressed()
    {
        return true;
    }

    #endregion Protected Methods

}
