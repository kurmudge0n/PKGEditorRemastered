using Microsoft.Maui.ApplicationModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using System;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using NativeColors = Microsoft.UI.Colors;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativePoint = Windows.Foundation.Point;
using NativeProgressBar = Microsoft.UI.Xaml.Controls.ProgressBar;
using NativeSolidColorBrush = Microsoft.UI.Xaml.Media.SolidColorBrush;

namespace PKGEditorRemastered.PKGEditor.Helpers;

/// <summary>
/// Displays Cancellable Operation Progress in a Modal Dialog
/// </summary>
internal sealed class OperationProgressDialog : IAsyncDisposable
{

    #region Constants

    /// <summary>
    /// Number of File or Package Path Characters Shown Before Truncation
    /// </summary>
    private const int MAX_DETAIL_LENGTH = 64;

    #endregion Constants

    #region Fields

    /// <summary>
    /// Cancellation Source
    /// </summary>
    private readonly CancellationTokenSource _cancellation = new();

    /// <summary>
    /// Native Progress Dialog
    /// </summary>
    private readonly ContentDialog _dialog;

    /// <summary>
    /// Progress Bar
    /// </summary>
    private readonly NativeProgressBar _progress;

    /// <summary>
    /// Progress Message
    /// </summary>
    private readonly TextBlock _message;

    /// <summary>
    /// Current File or Package
    /// </summary>
    private readonly TextBlock _detail;

    /// <summary>
    /// Dialog Completion
    /// </summary>
    private readonly Task<ContentDialogResult> _shown;

    /// <summary>
    /// Whether the Dialog Has Closed
    /// </summary>
    private bool _closed;

    /// <summary>
    /// Title Area Used to Move the Dialog
    /// </summary>
    private readonly NativeGrid _dragHandle;

    /// <summary>
    /// Dialog Surface Being Moved
    /// </summary>
    private FrameworkElement? _dragSurface;

    /// <summary>
    /// Container Used to Constrain Dialog Movement
    /// </summary>
    private FrameworkElement? _dragContainer;

    /// <summary>
    /// Captured Pointer Identifier
    /// </summary>
    private uint? _dragPointerID;

    /// <summary>
    /// Pointer Position at the Start of a Drag
    /// </summary>
    private NativePoint _dragStart;

    /// <summary>
    /// Surface Position at the Start of a Drag
    /// </summary>
    private NativePoint _surfaceStart;

    /// <summary>
    /// Surface Translation at the Start of a Drag
    /// </summary>
    private Vector3 _translationStart;

    #endregion Fields

    #region Constructors

    /// <summary>
    /// Opens a Progress Dialog on the Specified Page
    /// </summary>
    /// <param name="owner">Dialog Owner</param>
    /// <param name="title">Operation Title</param>
    public OperationProgressDialog(Microsoft.Maui.Controls.Page owner, string title)
    {
        FrameworkElement nativePage = owner.Handler?.PlatformView as FrameworkElement
            ?? throw new InvalidOperationException("The progress dialog owner is unavailable.");

        _message = new TextBlock
        {
            Text = title,
            TextWrapping = TextWrapping.NoWrap,
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        _progress = new NativeProgressBar
        {
            IsIndeterminate = true,
            Minimum = 0,
            Maximum = 1
        };

        _detail = new TextBlock {
            MinHeight = 40,
            //TextWrapping = TextWrapping.Wrap
            TextWrapping = TextWrapping.NoWrap,
            TextTrimming = TextTrimming.CharacterEllipsis
        };

        StackPanel content = new()
        {
            Spacing = 8,
            Width = 560
        };

        content.Children.Add(_message);
        content.Children.Add(_progress);
        content.Children.Add(_detail);

        _dragHandle = new NativeGrid
        {
            Width = 560,
            Background = new NativeSolidColorBrush(NativeColors.Transparent)
        };

        _dragHandle.Children.Add(new TextBlock { Text = title });
        _dragHandle.Loaded += OnDragHandleLoaded;

        _dialog = new ContentDialog
        {
            XamlRoot = nativePage.XamlRoot,

            RequestedTheme = Microsoft.Maui.Controls.Application.Current?.RequestedTheme == AppTheme.Dark
                ? ElementTheme.Dark
                : ElementTheme.Light,

            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            Title = _dragHandle,
            Content = content,
            CloseButtonText = "Cancel"
        };

        _dialog.Resources["ContentDialogMaxWidth"] = 608d;
        _dialog.CloseButtonClick += OnCancelClicked;
        _shown = _dialog.ShowAsync().AsTask();
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// Gets the Cancellation Token for the Operation
    /// </summary>
    public CancellationToken Token => _cancellation.Token;

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// Updates the Progress Message and Optional Fraction on the UI Thread
    /// </summary>
    /// <param name="message">Progress Message</param>
    /// <param name="fraction">Optional Completed Fraction</param>
    public void Report(string message, double? fraction = null)
    {
        if (_closed)
        {
            return;
        }

        int separator = message.IndexOf(": ", StringComparison.Ordinal);

        string detail = separator >= 0
            ? message[(separator + 2)..]
            : string.Empty;

        _message.Text = separator >= 0
            ? message[..separator]
            : message;

        /*
        int[] textElements = StringInfo.ParseCombiningCharacters(detail);

        _detail.Text = textElements.Length <= MAX_DETAIL_LENGTH
            ? detail
            : string.Concat(detail.AsSpan(0, textElements[MAX_DETAIL_LENGTH]), "...");
        */
        _detail.Text = detail;

        ToolTipService.SetToolTip(
            _detail,
            //textElements.Length > MAX_DETAIL_LENGTH ? detail : null
            detail
        );

        _progress.IsIndeterminate = fraction is null;

        if (fraction is double value)
        {
            _progress.Value = Math.Clamp(value, 0, 1);
        }
    }

    /// <summary>
    /// Closes the Dialog After the Operation Has Stopped
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        _closed = true;
        _dialog.Hide();

        try
        {
            _ = await _shown;
        }
        finally
        {
            _dragHandle.Loaded -= OnDragHandleLoaded;
            _dialog.CloseButtonClick -= OnCancelClicked;

            if (_dragSurface is not null)
            {
                _dragSurface.PointerPressed -= OnDragPressed;
                _dragSurface.PointerMoved -= OnDragMoved;
                _dragSurface.PointerReleased -= OnDragEnded;
                _dragSurface.PointerCanceled -= OnDragEnded;
                _dragSurface.PointerCaptureLost -= OnDragEnded;
            }

            _cancellation.Dispose();
        }
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Attaches Pointer Handlers When the Title Enters the Dialog
    /// </summary>
    /// <param name="sender">Title Area</param>
    /// <param name="args">Loaded Event Arguments</param>
    private void OnDragHandleLoaded(object sender, RoutedEventArgs args)
    {
        if (_closed || _dragSurface is not null)
        {
            return;
        }

        DependencyObject? current = _dragHandle;

        while (current is not null && current is not FrameworkElement { Name: "BackgroundElement" })
        {
            current = VisualTreeHelper.GetParent(current);
        }

        _dragSurface = current as FrameworkElement
            ?? throw new InvalidOperationException("The progress dialog surface is unavailable.");

        _dragContainer = VisualTreeHelper.GetParent(_dragSurface) as FrameworkElement
            ?? throw new InvalidOperationException("The progress dialog container is unavailable.");

        _dragSurface.PointerPressed += OnDragPressed;
        _dragSurface.PointerMoved += OnDragMoved;
        _dragSurface.PointerReleased += OnDragEnded;
        _dragSurface.PointerCanceled += OnDragEnded;
        _dragSurface.PointerCaptureLost += OnDragEnded;
    }

    /// <summary>
    /// Captures the Pointer When Pressed Within the Title Area
    /// </summary>
    /// <param name="sender">Dialog Surface</param>
    /// <param name="args">Pointer Event Arguments</param>
    private void OnDragPressed(object sender, PointerRoutedEventArgs args)
    {
        if (_dragPointerID is not null || _dragSurface is null || _dragContainer is null)
        {
            return;
        }

        NativePoint position = args.GetCurrentPoint(_dragSurface).Position;
        NativePoint contentStart = _message.TransformToVisual(_dragSurface).TransformPoint(new NativePoint(0, 0));

        if (!args.GetCurrentPoint(_dragSurface).Properties.IsLeftButtonPressed || position.Y >= contentStart.Y)
        {
            return;
        }

        if (!_dragSurface.CapturePointer(args.Pointer))
        {
            return;
        }

        _dragPointerID = args.Pointer.PointerId;
        _dragStart = args.GetCurrentPoint(_dragContainer).Position;
        _surfaceStart = _dragSurface.TransformToVisual(_dragContainer).TransformPoint(new NativePoint(0, 0));
        _translationStart = _dragSurface.Translation;
        args.Handled = true;
    }

    /// <summary>
    /// Moves the Dialog Within Its Modal Container
    /// </summary>
    /// <param name="sender">Title Area</param>
    /// <param name="args">Pointer Event Arguments</param>
    private void OnDragMoved(object sender, PointerRoutedEventArgs args)
    {
        if (_dragPointerID != args.Pointer.PointerId || _dragSurface is null || _dragContainer is null)
        {
            return;
        }

        NativePoint position = args.GetCurrentPoint(_dragContainer).Position;

        double left = Math.Clamp(
            _surfaceStart.X + position.X - _dragStart.X,
            0,
            Math.Max(0, _dragContainer.ActualWidth - _dragSurface.ActualWidth)
        );

        double top = Math.Clamp(
            _surfaceStart.Y + position.Y - _dragStart.Y,
            0,
            Math.Max(0, _dragContainer.ActualHeight - _dragSurface.ActualHeight)
        );

        _dragSurface.Translation = new Vector3(
            _translationStart.X + (float)(left - _surfaceStart.X),
            _translationStart.Y + (float)(top - _surfaceStart.Y),
            _translationStart.Z
        );

        args.Handled = true;
    }

    /// <summary>
    /// Ends the Active Dialog Drag
    /// </summary>
    /// <param name="sender">Title Area</param>
    /// <param name="args">Pointer Event Arguments</param>
    private void OnDragEnded(object sender, PointerRoutedEventArgs args)
    {
        if (_dragPointerID != args.Pointer.PointerId)
        {
            return;
        }

        _dragPointerID = null;
        _dragSurface?.ReleasePointerCapture(args.Pointer);
        args.Handled = true;
    }

    /// <summary>
    /// Requests Cancellation Without Dismissing the Dialog Before Work Has Stopped
    /// </summary>
    /// <param name="sender">Dialog</param>
    /// <param name="args">Button Event Arguments</param>
    private void OnCancelClicked(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        args.Cancel = true;

        if (!_cancellation.IsCancellationRequested)
        {
            sender.CloseButtonText = "Cancelling...";
            _cancellation.Cancel();
        }
    }

    #endregion Private Methods

}
