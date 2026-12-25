using Microsoft.Maui.Controls;
using PKGEditorRemastered.Helpers;
using PKGEditorRemastered.PKGEditor.Models;
using PKGEditorRemastered.SFO;
using PKGEditorRemastered.SFO.Enums;
using PKGEditorRemastered.SFO.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace PKGEditorRemastered.PKGEditor.Views.SFOEditor;

/// <summary>
/// Edits the Entries of a Caller-Owned <see cref="ParamSFO"/> Without Performing File I/O
/// </summary>
public partial class SFOEditorView : ContentView
{

    #region Fields

    /// <summary>
    /// UTF-8 Encoder That Rejects Invalid Unicode
    /// </summary>
    private static readonly UTF8Encoding s_strictUtf8 = new(false, true);

    /// <summary>
    /// Rows Displayed by the List
    /// </summary>
    private readonly ObservableCollection<SFOEditorRowModel> _entries = [];

    /// <summary>
    /// The Caller-Owned SFO
    /// </summary>
    private ParamSFO? _sfo;

    /// <summary>
    /// The Currently Edited Entry, If Any
    /// </summary>
    private ValueModel? _selected;

    /// <summary>
    /// Prevents Changes to a Signed or Otherwise Protected SFO
    /// </summary>
    private bool _isReadOnly;

    /// <summary>
    /// Suppresses Handlers During Initialization and Programmatic Changes
    /// </summary>
    private bool _changing = true;

    /// <summary>
    /// The Key at the Last Editor Reset
    /// </summary>
    private string _initialKey = string.Empty;

    /// <summary>
    /// The Type at the Last Editor Reset
    /// </summary>
    private int _initialType;

    /// <summary>
    /// The Maximum Length at the Last Editor Reset
    /// </summary>
    private string _initialMaxLength = string.Empty;

    /// <summary>
    /// The Value at the Last Editor Reset
    /// </summary>
    private string _initialValue = string.Empty;

    #endregion Fields

    #region Events

    /// <summary>
    /// Raised After an Add, Update, Delete, Guided Apply, or Template Load Changes the Supplied SFO
    /// </summary>
    public event EventHandler? Changed;

    #endregion Events

    #region Properties

    /// <summary>
    /// Gets Whether Either Editor Contains Uncommitted Changes
    /// </summary>
    /// <value>True when table or guided changes still need to be applied.</value>
    public bool HasPendingEdits
    {
        get
        {
            return HasTablePendingEdits || GuidedEditor.HasPendingEdits;
        }
    }

    /// <summary>
    /// Gets Whether Either Editor Contains Changes That Have Not Been Applied
    /// </summary>
    /// <value>True when table or guided changes still need to be applied.</value>
    public bool HasPendingChanges
    {
        get
        {
            return HasPendingEdits;
        }
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Creates an Editor
    /// </summary>
    /// <remarks>
    /// Call <see cref="Load"/> before editing.
    /// </remarks>
    public SFOEditorView()
    {
        InitializeComponent();

        EntriesList.ItemsSource = _entries;

        TypePicker.ItemsSource = new[] { "UTF-8", "UTF-8 Special", "Integer" };

        GuidedEditor.ApplyRequested += OnGuidedApplyRequested;

        GuidedEditor.Changed += OnGuidedChanged;

        GuidedEditor.PendingChanged += OnGuidedPendingChanged;

        ClearEditor();
    }

    #endregion Constructors

    #region Public Methods

    /// <summary>
    /// Displays and Edits the Supplied Instance
    /// </summary>
    /// <remarks>
    /// Loading does not raise <see cref="Changed"/>.
    /// Check <see cref="HasPendingEdits"/> first; loading discards the current draft.
    /// Call again to refresh after changes made outside this view.
    /// </remarks>
    /// <param name="sfo">Caller-Owned SFO To Edit</param>
    /// <param name="isReadOnly">Whether The SFO Must Not Be Changed</param>
    public void Load(ParamSFO sfo, bool isReadOnly = false)
    {
        ArgumentNullException.ThrowIfNull(sfo);

        _sfo = sfo;

        _isReadOnly = isReadOnly;

        EditorPanel.IsEnabled = !_isReadOnly;

        AcDefaultsButton.IsEnabled = !_isReadOnly;

        GpDefaultsButton.IsEnabled = !_isReadOnly;

        GuidedEditor.Load(sfo, _isReadOnly);
        RefreshEntries(null);
        ClearEditor();
    }

    /// <summary>
    /// Applies a Single Pending Editor Draft After Validation
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The SFO is read-only, drafts conflict, or a draft is invalid.
    /// </exception>
    public void ApplyChanges()
    {
        if (_isReadOnly)
        {
            throw new InvalidOperationException("This SFO is read-only.");
        }

        bool tablePending = HasTablePendingEdits;
        bool guidedPending = GuidedEditor.HasPendingEdits;

        if (tablePending && guidedPending)
        {
            throw new InvalidOperationException(
                "Apply or discard table edits before applying guided edits, or vice versa."
            );
        }

        if (guidedPending)
        {
            GuidedEditor.ApplyChanges();

            return;
        }

        if (tablePending && !TrySaveEntry(_selected is not null, out string error))
        {
            throw new InvalidOperationException(error);
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Replaces the Supplied SFO Entries with a Fresh Copy of the Selected Default Template
    /// </summary>
    /// <param name="template">Default Template To Load</param>
    private void LoadTemplate(ParamSFO template)
    {
        if (_isReadOnly)
        {
            SetEditorStatus("This SFO is read-only");

            return;
        }

        if (_sfo is null)
        {
            SetEditorStatus("Load an SFO before loading a default template");

            return;
        }

        if (HasPendingEdits)
        {
            SetEditorStatus("Apply or discard pending edits before loading a default template");

            return;
        }

        List<ValueModel> templateValues = [.. template.Values.Select(CloneValue)];

        _sfo.Values.Clear();
        _sfo.Values.AddRange(templateValues);

        _selected = null;

        RefreshEntries(null);
        ClearEditor();
        GuidedEditor.Load(_sfo, _isReadOnly);
        SetEditorStatus(string.Empty);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Creates an Independent Copy of a Supported SFO Value
    /// </summary>
    /// <param name="value">Value To Copy</param>
    /// <returns>Independent Value Copy</returns>
    /// <exception cref="InvalidOperationException">The value uses an unsupported model type.</exception>
    private static ValueModel CloneValue(ValueModel value)
    {
        return value switch {
            IntegerValueModel integer => new IntegerValueModel(integer.Name, integer.Value),
            UTF8ValueModel utf8 => new UTF8ValueModel(utf8.Name, utf8.Value, utf8.MaxLength),
            UTF8SpecialValueModel special => new UTF8SpecialValueModel(
                special.Name,
                special.Value,
                special.MaxLength
            ),
            _ => throw new InvalidOperationException(
                $"Cannot copy unsupported SFO value type {value.GetType().Name}."
            )
        };
    }

    /// <summary>
    /// Displays a Status Message in the Visible Editor Surface
    /// </summary>
    /// <param name="message">Status Message</param>
    private void SetEditorStatus(string message)
    {
        StatusLabel.Text = message;

        GuidedEditor.SetStatus(message);
    }

    /// <summary>
    /// Rebuilds the Rows and Displays the Selected Value
    /// </summary>
    /// <param name="selected">Value To Select, Or Null</param>
    private void RefreshEntries(ValueModel? selected)
    {
        _changing = true;

        EntriesList.SelectedItem = null;

        _entries.Clear();

        if (_sfo is not null)
        {
            foreach (ValueModel value in _sfo.Values)
            {
                _entries.Add(new SFOEditorRowModel(value));
            }
        }

        EntriesList.SelectedItem = _entries.FirstOrDefault(
            row => ReferenceEquals(row.Value, selected)
        );

        _changing = false;

        PopulateEditor(selected);
    }

    /// <summary>
    /// Clears the Selection and Initializes a New-Entry Draft
    /// </summary>
    private void ClearEditor()
    {
        _changing = true;

        EntriesList.SelectedItem = null;

        _changing = false;

        PopulateEditor(null);
    }

    /// <summary>
    /// Displays an Entry or a Blank Draft and Records Its Baseline
    /// </summary>
    /// <param name="value">Value To Display, Or Null For A New Entry</param>
    private void PopulateEditor(ValueModel? value)
    {
        _changing = true;

        _selected = value;

        KeyEntry.Text = value?.Name ?? string.Empty;

        TypePicker.SelectedIndex = value?.Type switch {
            SFO_ENTRY_TYPE.UTF8Special => 1,
            SFO_ENTRY_TYPE.Integer => 2,
            SFO_ENTRY_TYPE.UTF8 or null => 0,
            _ => -1
        };

        MaxLengthEntry.IsEnabled = TypePicker.SelectedIndex != 2;

        MaxLengthEntry.Text = value?.MaxLength.ToString(CultureInfo.InvariantCulture) ?? "1";

        ValueEntry.Text = value?.ToString() ?? string.Empty;

        UpdateButton.IsEnabled = value is not null;

        DeleteButton.IsEnabled = value is not null;

        _initialKey = KeyEntry.Text ?? string.Empty;

        _initialType = TypePicker.SelectedIndex;

        _initialMaxLength = MaxLengthEntry.Text ?? string.Empty;

        _initialValue = ValueEntry.Text ?? string.Empty;

        StatusLabel.Text = string.Empty;

        _changing = false;

        UpdatePendingIndicator();
    }

    /// <summary>
    /// Compares Lengths Numerically When Both Are Valid
    /// </summary>
    /// <param name="left">Current Length</param>
    /// <param name="right">Baseline Length</param>
    /// <returns>Whether the lengths represent the same value.</returns>
    private static bool EquivalentLength(string left, string right)
    {
        return left == right
            || (
                int.TryParse(left, NumberStyles.None, CultureInfo.InvariantCulture, out int a)
                && int.TryParse(right, NumberStyles.None, CultureInfo.InvariantCulture, out int b)
                && a == b
            );
    }

    /// <summary>
    /// Compares Values, Treating Equivalent Integer Representations as Equal
    /// </summary>
    /// <param name="left">Current Value</param>
    /// <param name="right">Baseline Value</param>
    /// <param name="type">Baseline Type Index</param>
    /// <returns>Whether the values are equivalent.</returns>
    private static bool EquivalentValue(
        string left,
        string right,
        int type
    )
    {
        return left == right
            || (
                type == 2
                && TryParseInteger(left, out int a)
                && TryParseInteger(right, out int b)
                && a == b
            );
    }

    /// <summary>
    /// Parses a Decimal or Prefixed Hexadecimal Integer
    /// </summary>
    /// <param name="text">Entered Value</param>
    /// <param name="value">Parsed Integer</param>
    /// <returns>Whether parsing succeeded.</returns>
    private static bool TryParseInteger(string text, out int value)
    {
        bool hex = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase);

        return int.TryParse(
            hex ? text[2..] : text,
            hex ? NumberStyles.AllowHexSpecifier : NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out value
        );
    }

    /// <summary>
    /// Updates the Visible Warning for Table and Guided Drafts
    /// </summary>
    private void UpdatePendingIndicator()
    {
        if (_changing)
        {
            return;
        }

        bool tablePending = HasTablePendingEdits;
        bool guidedPending = GuidedEditor.HasPendingEdits;

        PendingLabel.IsVisible = tablePending || guidedPending;

        PendingLabel.Text = tablePending && guidedPending
            ? "Uncommitted table and guided edits: apply or discard one editor before the other"
            : guidedPending
                ? "Uncommitted guided edits: use Apply Guided Changes or discard them"
                : "Uncommitted table edits: use Add or Update, or discard them";
    }

    /// <summary>
    /// Commits the Current Table Draft After Validation
    /// </summary>
    /// <param name="update">True To Replace The Selected Entry; False To Add</param>
    private void SaveEntry(bool update)
    {
        if (!TrySaveEntry(update, out string error))
        {
            StatusLabel.Text = error;
        }
    }

    /// <summary>
    /// Validates and Commits the Current Table Draft
    /// </summary>
    /// <param name="update">True To Replace The Selected Entry; False To Add</param>
    /// <param name="error">Validation Error, If Any</param>
    /// <returns>Whether The Draft Was Valid And Could Be Applied</returns>
    private bool TrySaveEntry(bool update, out string error)
    {
        error = string.Empty;

        if (_isReadOnly)
        {
            error = "This SFO is read-only";

            return false;
        }

        if (GuidedEditor.HasPendingEdits)
        {
            error = "Apply or discard guided edits before applying table edits";

            return false;
        }

        if (
            _sfo is null
            || (
                update
                && (
                    _selected is null
                    || !_sfo.Values.Contains(_selected)
                )
            )
        )
        {
            error = "The selected entry is no longer available. Reload the SFO";

            return false;
        }

        ValueModel? original = update ? _selected : null;

        if (!TryCreateValue(original, out ValueModel? value, out error) || value is null)
        {
            return false;
        }

        if (
            original is not null
            && original.Name == value.Name
            && original.Type == value.Type
            && original.MaxLength == value.MaxLength
            && original.ToString() == value.ToString()
        )
        {
            PopulateEditor(original);

            return true;
        }

        if (original is not null)
        {
            _ = _sfo.Values.Remove(original);
        }

        _sfo[value.Name] = value;

        RefreshEntries(value);
        GuidedEditor.Load(_sfo, _isReadOnly);
        Changed?.Invoke(this, EventArgs.Empty);

        return true;
    }

    /// <summary>
    /// Gets Whether the Table Editor Contains a Draft That Has Not Been Applied
    /// </summary>
    /// <value>True when the table fields differ from their baseline.</value>
    private bool HasTablePendingEdits
    {
        get
        {
            return _sfo is not null
                && (
                    (KeyEntry.Text ?? string.Empty) != _initialKey
                    || TypePicker.SelectedIndex != _initialType
                    || !EquivalentLength(MaxLengthEntry.Text ?? string.Empty, _initialMaxLength)
                    || !EquivalentValue(ValueEntry.Text ?? string.Empty, _initialValue, _initialType)
                );
        }
    }

    /// <summary>
    /// Validates the Draft and Constructs an SFO Value
    /// </summary>
    /// <param name="original">Entry Being Replaced, If Any</param>
    /// <param name="result">Validated Value</param>
    /// <param name="error">Validation Error, If Any</param>
    /// <returns>Whether validation succeeded.</returns>
    private bool TryCreateValue(
        ValueModel? original,
        out ValueModel? result,
        out string error
    )
    {
        result = null;

        error = string.Empty;

        if (_sfo is null)
        {
            error = "Load an SFO before editing";

            return false;
        }

        string key = KeyEntry.Text ?? string.Empty;
        string text = ValueEntry.Text ?? string.Empty;

        if (
            string.IsNullOrWhiteSpace(key)
            || key.Any(character => character < Constants.HEX_20 || character > 0x7e)
        )
        {
            error = "Key must contain printable ASCII characters and cannot be blank";

            return false;
        }

        if (
            _sfo.Values.Any(
                value => !ReferenceEquals(value, original) && value.Name == key
            )
        )
        {
            error = "An entry with this key already exists";

            return false;
        }

        if (!int.TryParse(
            MaxLengthEntry.Text,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out int maxLength
        ))
        {
            error = "Maximum length must be a non-negative whole number of bytes";

            return false;
        }

        switch (TypePicker.SelectedIndex)
        {
            case 0:
            case 1:
                int byteCount;

                try
                {
                    byteCount = s_strictUtf8.GetByteCount(text);
                }
                catch (EncoderFallbackException)
                {
                    error = "Value contains invalid Unicode";

                    return false;
                }

                if (text.Contains('\0'))
                {
                    error = "Value cannot contain a null character";

                    return false;
                }

                long required = (long)byteCount + (TypePicker.SelectedIndex == 0 ? 1 : 0);

                if (required > maxLength)
                {
                    error = $"Maximum length must be at least {required} bytes for this value";

                    return false;
                }

                result = TypePicker.SelectedIndex == 0
                    ? new UTF8ValueModel(key, text, maxLength)
                    : new UTF8SpecialValueModel(key, text, maxLength);

                break;
            case 2:
                if (!TryParseInteger(text, out int integer))
                {
                    error = "Integer must be a signed 32-bit decimal or a 0x-prefixed 32-bit hexadecimal value";

                    return false;
                }

                if (maxLength != 4)
                {
                    error = "Integer maximum length must be 4 bytes";

                    return false;
                }

                result = new IntegerValueModel(key, integer);

                break;
            default:
                error = "Select a supported entry type";

                return false;
        }

        long keyBytes = (long)key.Length + 1;
        long dataBytes = result.MaxLength;
        int count = 1;

        foreach (ValueModel existing in _sfo.Values)
        {
            if (!ReferenceEquals(existing, original))
            {
                keyBytes += (long)existing.Name.Length + 1;

                dataBytes += existing.MaxLength;

                count++;
            }
        }

        if (
            keyBytes > 65536
            || 0x14L + 0x10L * count + keyBytes + 3 + dataBytes > int.MaxValue
        )
        {
            result = null;

            error = "The entries exceed SFO key table or file size limits";

            return false;
        }

        return true;
    }

    #endregion Private Methods

    #region Event Handlers

    /// <summary>
    /// Loads a Fresh Copy of the Additional-Content Default Template
    /// </summary>
    /// <param name="sender">AC Defaults Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnAcDefaultsClicked(object? sender, EventArgs e)
    {
        LoadTemplate(ParamSFO.DefaultAC);
    }

    /// <summary>
    /// Loads a Fresh Copy of the Game-Digital Default Template
    /// </summary>
    /// <param name="sender">GP Defaults Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnGpDefaultsClicked(object? sender, EventArgs e)
    {
        LoadTemplate(ParamSFO.DefaultGD);
    }

    /// <summary>
    /// Shows the Table Editor Tab
    /// </summary>
    /// <param name="sender">Table Tab Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnTableTabClicked(object? sender, EventArgs e)
    {
        TableEditorTab.IsVisible = true;

        GuidedEditor.IsVisible = false;
    }

    /// <summary>
    /// Shows the Guided Editor Tab
    /// </summary>
    /// <param name="sender">Guided Tab Button</param>
    /// <param name="e">Click Arguments</param>
    private void OnGuidedTabClicked(object? sender, EventArgs e)
    {
        TableEditorTab.IsVisible = false;

        GuidedEditor.IsVisible = true;
    }

    /// <summary>
    /// Applies a Guided Draft After Checking for Conflicting Table Edits
    /// </summary>
    /// <param name="sender">Guided Editor</param>
    /// <param name="e">Apply Request</param>
    private void OnGuidedApplyRequested(object? sender, EventArgs e)
    {
        if (HasTablePendingEdits)
        {
            GuidedEditor.SetStatus("Apply or discard table edits before applying guided edits");

            return;
        }

        try
        {
            GuidedEditor.ApplyChanges();
        }
        catch (InvalidOperationException exception)
        {
            GuidedEditor.SetStatus(exception.Message);
        }
    }

    /// <summary>
    /// Refreshes the Table After Guided Changes Are Applied and Forwards the Change Notification
    /// </summary>
    /// <param name="sender">Guided Editor</param>
    /// <param name="e">Change Arguments</param>
    private void OnGuidedChanged(object? sender, EventArgs e)
    {
        ValueModel? selected = _selected is not null && _sfo?.Values.Contains(_selected) == true
            ? _selected
            : null;

        RefreshEntries(selected);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Updates the Table Warning When Guided Draft State Changes
    /// </summary>
    /// <param name="sender">Guided Editor</param>
    /// <param name="e">Pending State Arguments</param>
    private void OnGuidedPendingChanged(object? sender, EventArgs e)
    {
        UpdatePendingIndicator();
    }

    /// <summary>
    /// Preserves a Draft When the User Selects Another Row
    /// </summary>
    /// <param name="sender">List</param>
    /// <param name="e">Selection Change</param>
    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_changing)
        {
            return;
        }

        if (HasPendingEdits)
        {
            _changing = true;

            EntriesList.SelectedItem = _entries.FirstOrDefault(
                row => ReferenceEquals(row.Value, _selected)
            );

            _changing = false;

            StatusLabel.Text = "Add, update, or discard the current edits before changing selection";

            return;
        }

        PopulateEditor(e.CurrentSelection.Count > 0
            ? (e.CurrentSelection[0] as SFOEditorRowModel)?.Value
            : null);
    }

    /// <summary>
    /// Updates the Integer Maximum Length and Draft Warning
    /// </summary>
    /// <param name="sender">Type Picker</param>
    /// <param name="e">Event Arguments</param>
    private void OnTypeChanged(object? sender, EventArgs e)
    {
        if (_changing)
        {
            return;
        }

        bool integer = TypePicker.SelectedIndex == 2;

        MaxLengthEntry.IsEnabled = !integer;

        if (integer)
        {
            MaxLengthEntry.Text = "4";
        }

        UpdatePendingIndicator();
    }

    /// <summary>
    /// Updates the Draft Warning When a Field Changes
    /// </summary>
    /// <param name="sender">Changed Field</param>
    /// <param name="e">Text Change</param>
    private void OnInputChanged(object? sender, TextChangedEventArgs e)
    {
        UpdatePendingIndicator();
    }

    /// <summary>
    /// Starts a New Draft If the Current One Is Not Pending
    /// </summary>
    /// <param name="sender">Button</param>
    /// <param name="e">Event Arguments</param>
    private void OnNewClicked(object? sender, EventArgs e)
    {
        if (HasPendingEdits)
        {
            StatusLabel.Text = "Add, update, or discard the current edits before starting a new entry";

            return;
        }

        ClearEditor();
    }

    /// <summary>
    /// Discards the Current Draft Explicitly
    /// </summary>
    /// <param name="sender">Button</param>
    /// <param name="e">Event Arguments</param>
    private void OnDiscardClicked(object? sender, EventArgs e)
    {
        PopulateEditor(_selected);
    }

    /// <summary>
    /// Adds the Current Draft
    /// </summary>
    /// <param name="sender">Button</param>
    /// <param name="e">Event Arguments</param>
    private void OnAddClicked(object? sender, EventArgs e)
    {
        SaveEntry(false);
    }

    /// <summary>
    /// Updates the Selected Entry
    /// </summary>
    /// <param name="sender">Button</param>
    /// <param name="e">Event Arguments</param>
    private void OnUpdateClicked(object? sender, EventArgs e)
    {
        SaveEntry(true);
    }

    /// <summary>
    /// Deletes the Selected Entry When No Draft Would Be Lost
    /// </summary>
    /// <param name="sender">Button</param>
    /// <param name="e">Event Arguments</param>
    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (HasPendingEdits)
        {
            StatusLabel.Text = "Add, update, or discard the current edits before deleting";

            return;
        }

        if (_isReadOnly)
        {
            StatusLabel.Text = "This SFO is read-only";

            return;
        }

        if (
            _sfo is null
            || _selected is null
            || !_sfo.Values.Remove(_selected)
        )
        {
            StatusLabel.Text = "The selected entry is no longer available. Reload the SFO";

            return;
        }

        RefreshEntries(null);
        GuidedEditor.Load(_sfo, _isReadOnly);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    #endregion Event Handlers

}
