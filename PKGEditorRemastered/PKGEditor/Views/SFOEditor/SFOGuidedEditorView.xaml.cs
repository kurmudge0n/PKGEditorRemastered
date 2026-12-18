using PKGEditorRemastered.SFO;
using PKGEditorRemastered.SFO.Models;
using System.Text;

namespace PKGEditorRemastered.PKGEditor.Views.SFOEditor;

/// <summary>
/// Stages, validates, and applies the original guided SFO fields and flags.
/// </summary>
public partial class SFOGuidedEditorView : ContentView
{

    #region Fields

    /// <summary>
    /// UTF-8 encoder that rejects invalid Unicode.
    /// </summary>
    private static readonly UTF8Encoding s_strictUtf8 = new(false, true);

    /// <summary>
    /// Checkboxes for ATTRIBUTE bit positions.
    /// </summary>
    private readonly CheckBox[] _attributeChecks = new CheckBox[32];

    /// <summary>
    /// Checkboxes for ATTRIBUTE2 bit positions.
    /// </summary>
    private readonly CheckBox[] _attribute2Checks = new CheckBox[32];

    /// <summary>
    /// The caller-owned SFO.
    /// </summary>
    private ParamSFO? _sfo;

    /// <summary>
    /// Suppresses input handlers while controls are initialized.
    /// </summary>
    private bool _changing = true;

    /// <summary>
    /// Prevents guided changes to a signed or otherwise protected SFO.
    /// </summary>
    private bool _isReadOnly;

    /// <summary>
    /// The selected supported category at the last load or successful apply.
    /// </summary>
    private string? _initialCategory;

    /// <summary>
    /// The stored category code, including unsupported codes.
    /// </summary>
    private string? _loadedCategory;

    /// <summary>
    /// The content ID at the last load or successful apply.
    /// </summary>
    private string _initialContentId = string.Empty;

    /// <summary>
    /// The title at the last load or successful apply.
    /// </summary>
    private string _initialTitle = string.Empty;

    /// <summary>
    /// The application version at the last load or successful apply.
    /// </summary>
    private string _initialAppVersion = string.Empty;

    /// <summary>
    /// The package version at the last load or successful apply.
    /// </summary>
    private string _initialVersion = string.Empty;

    /// <summary>
    /// The app type selection at the last load or successful apply.
    /// </summary>
    private int _initialAppTypeIndex;

    /// <summary>
    /// The download size selection at the last load or successful apply.
    /// </summary>
    private int _initialDownloadSizeIndex;

    /// <summary>
    /// The ATTRIBUTE flags at the last load or successful apply.
    /// </summary>
    private int _initialAttributeFlags;

    /// <summary>
    /// The ATTRIBUTE2 flags at the last load or successful apply.
    /// </summary>
    private int _initialAttribute2Flags;

    /// <summary>
    /// Whether ATTRIBUTE2 existed at the last load or successful apply.
    /// </summary>
    private bool _initialAttribute2Enabled;

    #endregion Fields

    #region Events

    /// <summary>
    /// Raised when the user requests to apply staged guided changes.
    /// </summary>
    public event EventHandler? ApplyRequested;

    /// <summary>
    /// Raised when guided fields change their pending state.
    /// </summary>
    public event EventHandler? PendingChanged;

    /// <summary>
    /// Raised after a successful apply changes the supplied SFO.
    /// </summary>
    public event EventHandler? Changed;

    #endregion Events

    #region Properties

    /// <summary>
    /// Gets whether guided controls contain unapplied edits.
    /// </summary>
    /// <value>True when the current controls differ from their loaded values.</value>
    public bool HasPendingEdits
    {
        get
        {
            return _sfo is not null
                && (
                    GetSelectedCategory() != _initialCategory
                    || (ContentIdEntry.Text ?? string.Empty) != _initialContentId
                    || (TitleEntry.Text ?? string.Empty) != _initialTitle
                    || (AppVersionEntry.Text ?? string.Empty) != _initialAppVersion
                    || (VersionEntry.Text ?? string.Empty) != _initialVersion
                    || AppTypePicker.SelectedIndex != _initialAppTypeIndex
                    || DownloadSizePicker.SelectedIndex != _initialDownloadSizeIndex
                    || GetAttributeFlags(_attributeChecks) != _initialAttributeFlags
                    || Attribute2EnabledCheckBox.IsChecked != _initialAttribute2Enabled
                    || (
                        Attribute2EnabledCheckBox.IsChecked
                        && GetAttributeFlags(_attribute2Checks) != _initialAttribute2Flags
                    )
                );
        }
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates the guided SFO editor.
    /// </summary>
    public SFOGuidedEditorView()
    {
        InitializeComponent();

        CategoryPicker.ItemsSource = SFOData.SFOTypes;

        AppTypePicker.ItemsSource = SFOData.AppTypes;

        DownloadSizePicker.ItemsSource = SFOData.DownloadSizes;

        InitializeFlagControls(SFOData.AttributeNames, _attributeChecks, AttributesPanel);
        InitializeFlagControls(SFOData.Attribute2Names, _attribute2Checks, Attributes2Panel);
        UpdatePendingIndicator();
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Loads an SFO and discards any previously staged guided edits.
    /// </summary>
    /// <param name="sfo">Caller-Owned SFO To Edit</param>
    /// <param name="isReadOnly">Whether The SFO Must Not Be Changed</param>
    public void Load(
        ParamSFO sfo,
        bool isReadOnly = false
    )
    {
        ArgumentNullException.ThrowIfNull(sfo);

        _sfo = sfo;

        _isReadOnly = isReadOnly;

        _changing = true;

        ValueModel? category = sfo["CATEGORY"];

        _loadedCategory = category?.ToString();

        CategoryPicker.SelectedItem = SFOData.SFOTypes.FirstOrDefault(
            type => type.Category == _loadedCategory
        );

        ContentIdEntry.Text = sfo["CONTENT_ID"]?.ToString() ?? string.Empty;

        TitleEntry.Text = sfo["TITLE"]?.ToString() ?? string.Empty;

        AppVersionEntry.Text = sfo["APP_VER"]?.ToString() ?? string.Empty;

        VersionEntry.Text = sfo["VERSION"]?.ToString() ?? string.Empty;

        int appType = sfo["APP_TYPE"] is IntegerValueModel appTypeValue
            ? appTypeValue.Value
            : 0;

        AppTypePicker.SelectedIndex = SFOData.AppTypes.FindIndex(
            type => type.Type == appType
        );

        int? downloadSize = sfo["DOWNLOAD_DATA_SIZE"] is IntegerValueModel downloadSizeValue
            ? downloadSizeValue.Value
            : null;

        DownloadSizePicker.SelectedIndex = GetDownloadSizeIndex(downloadSize);

        SetAttributeFlags(_attributeChecks, GetIntegerValue(sfo["ATTRIBUTE"]));

        ValueModel? attribute2 = sfo["ATTRIBUTE2"];

        Attribute2EnabledCheckBox.IsChecked = attribute2 is not null;

        SetAttributeFlags(_attribute2Checks, GetIntegerValue(attribute2));

        SetControlEditability();
        CaptureBaseline();

        _changing = false;

        StatusLabel.Text = string.Empty;

        UpdatePendingIndicator();
    }

    /// <summary>
    /// Applies all changed guided fields after validating the complete draft.
    /// </summary>
    /// <exception cref="InvalidOperationException">The SFO is missing, read-only, or the draft is invalid.</exception>
    public void ApplyChanges()
    {
        if (_isReadOnly)
        {
            throw new InvalidOperationException("This SFO is read-only.");
        }

        if (_sfo is null)
        {
            throw new InvalidOperationException("Load an SFO before applying guided changes.");
        }

        if (
            !TryCreateChanges(out Dictionary<string, ValueModel?>? changes, out string error)
            || changes is null
        )
        {
            throw new InvalidOperationException(error);
        }

        bool changed = false;

        foreach (KeyValuePair<string, ValueModel?> change in changes)
        {
            ValueModel? existing = _sfo[change.Key];

            if (!AreEquivalent(existing, change.Value))
            {
                _sfo[change.Key] = change.Value;

                changed = true;
            }
        }

        if (changed)
        {
            Load(_sfo, _isReadOnly);
            Changed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            CaptureBaseline();
            UpdatePendingIndicator();
        }
    }

    /// <summary>
    /// Displays a validation or coordination message in the guided editor.
    /// </summary>
    /// <param name="message">Status Message</param>
    public void SetStatus(
        string message
    )
    {
        StatusLabel.Text = message;
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the 32 labeled checkboxes for one attribute bit field.
    /// </summary>
    /// <param name="names">Bit Labels</param>
    /// <param name="checks">Checkbox Storage</param>
    /// <param name="panel">Checkbox Container</param>
    private void InitializeFlagControls(
        string[] names,
        CheckBox[] checks,
        VerticalStackLayout panel
    )
    {
        for (int index = 0; index < 32; index++)
        {
            CheckBox checkBox = new()
            {
                IsEnabled = !_isReadOnly,
                VerticalOptions = LayoutOptions.Center
            };

            checkBox.CheckedChanged += OnFlagChanged;

            HorizontalStackLayout row = new()
            {
                Spacing = 6
            };

            row.Children.Add(checkBox);

            row.Children.Add(
                new Label
                {
                    Text = names[index],
                    VerticalOptions = LayoutOptions.Center
                }
            );

            checks[index] = checkBox;

            panel.Children.Add(row);
        }
    }

    /// <summary>
    /// Captures the current control values as the clean baseline.
    /// </summary>
    private void CaptureBaseline()
    {
        _initialCategory = GetSelectedCategory();

        _initialContentId = ContentIdEntry.Text ?? string.Empty;

        _initialTitle = TitleEntry.Text ?? string.Empty;

        _initialAppVersion = AppVersionEntry.Text ?? string.Empty;

        _initialVersion = VersionEntry.Text ?? string.Empty;

        _initialAppTypeIndex = AppTypePicker.SelectedIndex;

        _initialDownloadSizeIndex = DownloadSizePicker.SelectedIndex;

        _initialAttributeFlags = GetAttributeFlags(_attributeChecks);

        _initialAttribute2Flags = GetAttributeFlags(_attribute2Checks);

        _initialAttribute2Enabled = Attribute2EnabledCheckBox.IsChecked;
    }

    /// <summary>
    /// Enables or disables guided controls according to category and read-only state.
    /// </summary>
    private void SetControlEditability()
    {
        bool enabled = !_isReadOnly;

        CategoryPicker.IsEnabled = enabled;

        ContentIdEntry.IsEnabled = enabled;

        TitleEntry.IsEnabled = enabled;

        VersionEntry.IsEnabled = enabled;

        Attribute2EnabledCheckBox.IsEnabled = enabled;

        foreach (CheckBox checkBox in _attributeChecks)
        {
            checkBox.IsEnabled = enabled;
        }

        bool game = IsGameCategory(GetSelectedCategory() ?? _loadedCategory);

        AppVersionEntry.IsEnabled = enabled && game;

        AppTypePicker.IsEnabled = enabled && game;

        DownloadSizePicker.IsEnabled = enabled && game;

        foreach (CheckBox checkBox in _attribute2Checks)
        {
            checkBox.IsEnabled = enabled && Attribute2EnabledCheckBox.IsChecked;
        }

        ApplyButton.IsEnabled = enabled && HasPendingEdits;
    }

    /// <summary>
    /// Returns the selected category code when it is a supported option.
    /// </summary>
    /// <returns>Selected Category Code, Or Null</returns>
    private string? GetSelectedCategory()
    {
        return (CategoryPicker.SelectedItem as SFOTypeModel)?.Category;
    }

    /// <summary>
    /// Returns whether a category uses the game-specific guided fields.
    /// </summary>
    /// <param name="category">Category Code</param>
    /// <returns>Whether The Category Starts With A Game Code</returns>
    private static bool IsGameCategory(
        string? category
    )
    {
        return category?.StartsWith("g", StringComparison.OrdinalIgnoreCase) == true;
    }

    /// <summary>
    /// Reads an integer SFO field without interpreting non-integer values as flags.
    /// </summary>
    /// <param name="value">SFO Value</param>
    /// <returns>Integer Value, Or Zero</returns>
    private static int GetIntegerValue(
        ValueModel? value
    )
    {
        return value is IntegerValueModel integerValue ? integerValue.Value : 0;
    }

    /// <summary>
    /// Combines the checked bit positions into a signed 32-bit flag value.
    /// </summary>
    /// <param name="checks">Bit Checkboxes</param>
    /// <returns>Combined 32-Bit Flags</returns>
    private static int GetAttributeFlags(
        CheckBox[] checks
    )
    {
        int flags = 0;

        for (int index = 0; index < 32; index++)
        {
            if (checks[index].IsChecked)
            {
                flags |= 1 << index;
            }
        }

        return flags;
    }

    /// <summary>
    /// Displays the set bits in a signed 32-bit flag value.
    /// </summary>
    /// <param name="checks">Bit Checkboxes</param>
    /// <param name="flags">Combined 32-Bit Flags</param>
    private static void SetAttributeFlags(
        CheckBox[] checks,
        int flags
    )
    {
        for (int index = 0; index < 32; index++)
        {
            checks[index].IsChecked = (flags & (1 << index)) != 0;
        }
    }

    /// <summary>
    /// Resolves a supported download size to its picker position.
    /// </summary>
    /// <param name="size">Download Size In Bytes</param>
    /// <returns>Picker Position, Or Minus One For An Unsupported Value</returns>
    private static int GetDownloadSizeIndex(
        int? size
    )
    {
        if (size is null)
        {
            return 0;
        }

        return size.Value switch
        {
            0 => 0,
            64 => 1,
            128 => 2,
            256 => 3,
            512 => 4,
            1024 => 5,
            _ => -1
        };
    }

    /// <summary>
    /// Creates all pending SFO replacements after validating each changed field.
    /// </summary>
    /// <param name="changes">Validated Key Replacements</param>
    /// <param name="error">Validation Error, If Any</param>
    /// <returns>Whether The Draft Is Valid</returns>
    private bool TryCreateChanges(
        out Dictionary<string, ValueModel?>? changes,
        out string error
    )
    {
        changes = null;

        error = string.Empty;

        string? category = GetSelectedCategory();
        bool categoryChanged = category != _initialCategory;

        if (categoryChanged && category is null)
        {
            error = "Select a supported SFO category before applying changes";

            return false;
        }

        bool gameCategory = IsGameCategory(category ?? _loadedCategory);
        bool contentIdChanged = (ContentIdEntry.Text ?? string.Empty) != _initialContentId;
        bool titleChanged = (TitleEntry.Text ?? string.Empty) != _initialTitle;
        bool appVersionChanged = (AppVersionEntry.Text ?? string.Empty) != _initialAppVersion;
        bool versionChanged = (VersionEntry.Text ?? string.Empty) != _initialVersion;
        bool appTypeChanged = AppTypePicker.SelectedIndex != _initialAppTypeIndex;
        bool downloadSizeChanged = DownloadSizePicker.SelectedIndex != _initialDownloadSizeIndex;
        bool attributeFlagsChanged = GetAttributeFlags(_attributeChecks) != _initialAttributeFlags;
        bool attribute2Enabled = Attribute2EnabledCheckBox.IsChecked;
        bool attribute2FlagsChanged = GetAttributeFlags(_attribute2Checks) != _initialAttribute2Flags;

        Dictionary<string, ValueModel?> replacements = new(StringComparer.Ordinal);

        if (categoryChanged && category is not null)
        {
            replacements["CATEGORY"] = new UTF8ValueModel("CATEGORY", category, 4);
        }

        if (contentIdChanged)
        {
            string contentId = ContentIdEntry.Text ?? string.Empty;

            if (contentId.Length == 0)
            {
                replacements["CONTENT_ID"] = null;

                replacements["TITLE_ID"] = null;
            }
            else
            {
                if (!IsValidContentId(contentId))
                {
                    error = "Content ID must match the 36-character format PREFIX-TITLEID_00-CONTENTNAME";

                    return false;
                }

                replacements["CONTENT_ID"] = new UTF8ValueModel("CONTENT_ID", contentId, 48);

                replacements["TITLE_ID"] = new UTF8ValueModel("TITLE_ID", contentId.Substring(7, 9), 12);
            }
        }

        if (titleChanged)
        {
            if (!TryValidateText(TitleEntry.Text ?? string.Empty, 128, "Title", out error))
            {
                return false;
            }

            replacements["TITLE"] = new UTF8ValueModel("TITLE", TitleEntry.Text ?? string.Empty, 128);
        }

        if (versionChanged)
        {
            if (!TryValidateText(VersionEntry.Text ?? string.Empty, 8, "Version", out error))
            {
                return false;
            }

            replacements["VERSION"] = new UTF8ValueModel("VERSION", VersionEntry.Text ?? string.Empty, 8);
        }

        if (categoryChanged && !gameCategory)
        {
            replacements["APP_VER"] = null;

            replacements["APP_TYPE"] = null;
        }
        else if (
            gameCategory
            && (
                appVersionChanged
                || categoryChanged
            )
        )
        {
            string appVersion = AppVersionEntry.Text ?? string.Empty;

            if (appVersion.Length > 5 || !TryValidateText(appVersion, 8, "App version", out error))
            {
                if (error.Length == 0)
                {
                    error = "App version must be no more than five characters and fit within 8 bytes";
                }

                return false;
            }

            replacements["APP_VER"] = new UTF8ValueModel("APP_VER", appVersion, 8);
        }

        if (
            gameCategory
            && (
                appTypeChanged
                || categoryChanged
            )
        )
        {
            int selectedIndex = AppTypePicker.SelectedIndex;

            if (selectedIndex < 0 || selectedIndex >= SFOData.AppTypes.Count)
            {
                error = "Select a supported app type before applying changes";

                return false;
            }

            replacements["APP_TYPE"] = new IntegerValueModel(
                "APP_TYPE",
                SFOData.AppTypes[selectedIndex].Type
            );
        }

        if (
            gameCategory
            && (
                downloadSizeChanged
                || categoryChanged
            )
        )
        {
            int selectedIndex = DownloadSizePicker.SelectedIndex;

            if (selectedIndex < 0 || selectedIndex >= SFOData.DownloadSizes.Length)
            {
                error = "Select a supported download data size before applying changes";

                return false;
            }

            int downloadSize = selectedIndex == 0 ? 0 : 64 << (selectedIndex - 1);

            replacements["DOWNLOAD_DATA_SIZE"] = new IntegerValueModel(
                "DOWNLOAD_DATA_SIZE",
                downloadSize
            );
        }

        if (attributeFlagsChanged)
        {
            replacements["ATTRIBUTE"] = new IntegerValueModel(
                "ATTRIBUTE",
                GetAttributeFlags(_attributeChecks)
            );
        }

        if (attribute2Enabled != _initialAttribute2Enabled)
        {
            replacements["ATTRIBUTE2"] = attribute2Enabled
                ? new IntegerValueModel("ATTRIBUTE2", GetAttributeFlags(_attribute2Checks))
                : null;
        }
        else if (attribute2Enabled && attribute2FlagsChanged)
        {
            replacements["ATTRIBUTE2"] = new IntegerValueModel(
                "ATTRIBUTE2",
                GetAttributeFlags(_attribute2Checks)
            );
        }

        changes = replacements;

        return true;
    }

    /// <summary>
    /// Checks the original SFO content ID shape and supported ASCII characters.
    /// </summary>
    /// <param name="contentId">Entered Content ID</param>
    /// <returns>Whether The Content ID Is Valid</returns>
    private static bool IsValidContentId(
        string contentId
    )
    {
        if (
            contentId.Length != 36
            || contentId[6] != '-'
            || contentId[16] != '_'
            || contentId[17] != '0'
            || contentId[18] != '0'
            || contentId[19] != '-'
        )
        {
            return false;
        }

        for (int index = 0; index < contentId.Length; index++)
        {
            if (index is 6 or 16 or 17 or 18 or 19)
            {
                continue;
            }

            char character = contentId[index];

            if (
                !(
                    (character >= 'A' && character <= 'Z')
                    || (character >= 'a' && character <= 'z')
                    || (character >= '0' && character <= '9')
                )
            )
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Validates a text value against its UTF-8 storage capacity.
    /// </summary>
    /// <param name="value">Entered Text</param>
    /// <param name="maxLength">Maximum Storage Length In Bytes</param>
    /// <param name="fieldName">Field Name For Errors</param>
    /// <param name="error">Validation Error, If Any</param>
    /// <returns>Whether The Text Can Be Serialized</returns>
    private static bool TryValidateText(
        string value,
        int maxLength,
        string fieldName,
        out string error
    )
    {
        error = string.Empty;

        if (value.Contains('\0'))
        {
            error = $"{fieldName} cannot contain a null character";

            return false;
        }

        int byteCount;

        try
        {
            byteCount = s_strictUtf8.GetByteCount(value);
        }
        catch (EncoderFallbackException)
        {
            error = $"{fieldName} contains invalid Unicode";

            return false;
        }

        if ((long)byteCount + 1 > maxLength)
        {
            error = $"{fieldName} must fit within {maxLength} bytes, including its null terminator";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Compares an existing value with a proposed replacement.
    /// </summary>
    /// <param name="current">Current SFO Value</param>
    /// <param name="replacement">Proposed SFO Value</param>
    /// <returns>Whether Both Values Are Equivalent</returns>
    private static bool AreEquivalent(
        ValueModel? current,
        ValueModel? replacement
    )
    {
        if (current is null || replacement is null)
        {
            return current is null && replacement is null;
        }

        return current.Name == replacement.Name
            && current.Type == replacement.Type
            && current.MaxLength == replacement.MaxLength
            && current.ToString() == replacement.ToString();
    }

    /// <summary>
    /// Updates the pending indicator and apply-button state.
    /// </summary>
    private void UpdatePendingIndicator()
    {
        if (_changing)
        {
            return;
        }

        bool pending = HasPendingEdits;

        PendingLabel.IsVisible = pending;

        ApplyButton.IsEnabled = pending && !_isReadOnly;

        PendingChanged?.Invoke(this, EventArgs.Empty);
    }

    #endregion Private Methods

    #region Event Handlers

    /// <summary>
    /// Refreshes the pending state after a text field changes.
    /// </summary>
    /// <param name="sender">Changed Text Field</param>
    /// <param name="e">Text Change Arguments</param>
    private void OnTextChanged(
        object? sender,
        TextChangedEventArgs e
    )
    {
        OnInputChanged();
    }

    /// <summary>
    /// Refreshes the pending state after a picker changes.
    /// </summary>
    /// <param name="sender">Changed Picker</param>
    /// <param name="e">Selection Change Arguments</param>
    private void OnPickerChanged(
        object? sender,
        EventArgs e
    )
    {
        OnInputChanged();
    }

    /// <summary>
    /// Refreshes the pending state after a flag checkbox changes.
    /// </summary>
    /// <param name="sender">Changed Checkbox</param>
    /// <param name="e">Checkbox Change Arguments</param>
    private void OnFlagChanged(
        object? sender,
        CheckedChangedEventArgs e
    )
    {
        OnInputChanged();
    }

    /// <summary>
    /// Updates ATTRIBUTE2 control availability and pending state.
    /// </summary>
    /// <param name="sender">Enable Checkbox</param>
    /// <param name="e">Checkbox Change Arguments</param>
    private void OnAttribute2EnabledChanged(
        object? sender,
        CheckedChangedEventArgs e
    )
    {
        Attributes2Panel.IsVisible = e.Value;

        if (_changing)
        {
            return;
        }

        foreach (CheckBox checkBox in _attribute2Checks)
        {
            checkBox.IsEnabled = !_isReadOnly && e.Value;
        }

        OnInputChanged();
    }

    /// <summary>
    /// Refreshes the pending state and clears stale validation text.
    /// </summary>
    private void OnInputChanged()
    {
        if (_changing)
        {
            return;
        }

        StatusLabel.Text = string.Empty;

        UpdateCategoryControls();
        UpdatePendingIndicator();
    }

    /// <summary>
    /// Enables game-specific fields when the selected category is a game category.
    /// </summary>
    private void UpdateCategoryControls()
    {
        bool enabled = !_isReadOnly && IsGameCategory(GetSelectedCategory() ?? _loadedCategory);

        AppVersionEntry.IsEnabled = enabled;

        AppTypePicker.IsEnabled = enabled;

        DownloadSizePicker.IsEnabled = enabled;
    }

    /// <summary>
    /// Requests the parent editor to validate and apply guided changes.
    /// </summary>
    /// <param name="sender">Apply Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnApplyClicked(
        object? sender,
        EventArgs e
    )
    {
        if (!_isReadOnly)
        {
            ApplyRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Discards staged values and restores the current SFO fields.
    /// </summary>
    /// <param name="sender">Discard Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnDiscardClicked(
        object? sender,
        EventArgs e
    )
    {
        if (_sfo is not null)
        {
            Load(_sfo, _isReadOnly);
        }
    }

    #endregion Event Handlers

}
