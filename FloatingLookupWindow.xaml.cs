using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace ZhongMode;

public partial class FloatingLookupWindow : Window
{
    private const int MaximumMeaningLength = 180;
    private readonly CedictDictionary? _dictionary;
    private readonly VocabularyService _vocabularyService;
    private readonly Point? _anchorPosition;
    private List<SentenceAnalysisSegment> _recognizedSegments = [];

    public FloatingLookupWindow(
        string? selectedText,
        string captureStatus,
        CedictDictionary? dictionary,
        VocabularyService vocabularyService,
        Point? anchorPosition,
        string theme = "Dark")
    {
        InitializeComponent();
        ApplyTheme(theme);
        _dictionary = dictionary;
        _vocabularyService = vocabularyService;
        _anchorPosition = anchorPosition;
        DisplayText(selectedText, captureStatus);
    }


    private void ApplyTheme(string theme)
    {
        var light = theme == "Light";
        Resources["FloatingPanelBrush"] = new SolidColorBrush(Color.FromArgb(
            light ? (byte)246 : (byte)242, light ? (byte)250 : (byte)27, light ? (byte)252 : (byte)35, light ? (byte)255 : (byte)47));
        Resources["FloatingInsetBrush"] = new SolidColorBrush(light
            ? Color.FromArgb(235, 238, 244, 249)
            : Color.FromArgb(225, 20, 28, 38));
        Resources["FloatingEdgeBrush"] = new SolidColorBrush(light
            ? Color.FromArgb(255, 190, 207, 220)
            : Color.FromArgb(255, 65, 92, 113));
        Resources["FloatingPrimaryText"] = new SolidColorBrush(light ? Color.FromRgb(24, 33, 43) : Color.FromRgb(245, 247, 251));
        Resources["FloatingSecondaryText"] = new SolidColorBrush(light ? Color.FromRgb(53, 66, 82) : Color.FromRgb(209, 213, 224));
        Resources["FloatingMutedText"] = new SolidColorBrush(light ? Color.FromRgb(104, 116, 135) : Color.FromRgb(139, 149, 168));
        Resources["FloatingAccentBrush"] = new SolidColorBrush(light ? Color.FromRgb(0, 125, 153) : Color.FromRgb(110, 207, 230));
        Resources["FloatingAccentButtonBackground"] = new SolidColorBrush(light ? Color.FromRgb(0, 125, 153) : Color.FromArgb(210, 110, 207, 230));
        Resources["FloatingAccentButtonForeground"] = new SolidColorBrush(light ? Colors.White : Color.FromRgb(7, 19, 25));
        Resources["FloatingQuietHoverBrush"] = new SolidColorBrush(light ? Color.FromRgb(225, 236, 243) : Color.FromRgb(26, 38, 52));
    }

    private void DisplayText(string? text, string status)
    {
        OriginalText.Text = text ?? string.Empty;
        PinyinText.Text = string.Empty;
        MeaningSummary.Text = string.Empty;
        WordBreakdown.ItemsSource = null;
        DetailsPanel.Visibility = Visibility.Collapsed;
        ExpandButton.Content = "Word details  ?";
        _recognizedSegments = [];

        if (string.IsNullOrWhiteSpace(text))
        {
            LookupStatus.Text = status;
            SaveButton.Visibility = Visibility.Collapsed;
            ExpandButton.Visibility = Visibility.Collapsed;
            return;
        }

        if (_dictionary == null)
        {
            LookupStatus.Text = "CC-CEDICT data is missing. Run scripts/Download-CcCedict.ps1, then rebuild the app.";
            SaveButton.Visibility = Visibility.Collapsed;
            ExpandButton.Visibility = Visibility.Collapsed;
            return;
        }

        var analysis = _dictionary.AnalyzeSentence(text);
        PinyinText.Text = analysis.Pinyin;
        _recognizedSegments = analysis.Segments
            .Where(segment => segment.IsRecognized)
            .Select(segment => _vocabularyService.WordExists(segment.Hanzi)
                ? segment with { IsSaved = true }
                : segment)
            .ToList();
        WordBreakdown.ItemsSource = _recognizedSegments;
        MeaningSummary.Text = BuildMeaningSummary(_recognizedSegments);
        LookupStatus.Text = status;
        ExpandButton.Visibility = _recognizedSegments.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        SaveButton.Visibility = _recognizedSegments.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        UpdateSaveButton();
    }

    private static string BuildMeaningSummary(IReadOnlyList<SentenceAnalysisSegment> segments)
    {
        if (segments.Count == 0)
            return "No dictionary words were recognized.";

        IEnumerable<string> meanings = segments.Count == 1
            ? [FirstMeaning(segments[0].Meaning)]
            : segments.Take(3).Select(segment => $"{segment.Hanzi} - {FirstMeaning(segment.Meaning)}");
        var summary = string.Join(segments.Count == 1 ? string.Empty : " / ", meanings);
        return summary.Length <= MaximumMeaningLength
            ? summary
            : summary[..MaximumMeaningLength].TrimEnd() + "...";
    }

    private static string FirstMeaning(string meaning) =>
        meaning.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault() ?? meaning;

    private void UpdateSaveButton()
    {
        var uniqueWords = _recognizedSegments
            .DistinctBy(segment => segment.Hanzi, StringComparer.Ordinal)
            .ToList();
        var unsavedCount = uniqueWords.Count(segment => !segment.IsSaved);
        if (unsavedCount == 0)
        {
            SaveButton.Content = uniqueWords.Count == 1 ? "Saved" : "Words saved";
            SaveButton.IsEnabled = false;
            return;
        }

        SaveButton.Content = unsavedCount == 1
            ? $"Save {uniqueWords.First(segment => !segment.IsSaved).Hanzi}"
            : $"Save {unsavedCount} words";
        SaveButton.IsEnabled = true;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var updatedSegments = _recognizedSegments.ToList();
        foreach (var segment in updatedSegments.Where(segment => !segment.IsSaved)
                     .DistinctBy(segment => segment.Hanzi, StringComparer.Ordinal).ToList())
        {
            SaveSegment(segment);
            for (var index = 0; index < updatedSegments.Count; index++)
            {
                if (updatedSegments[index].Hanzi == segment.Hanzi)
                    updatedSegments[index] = updatedSegments[index] with { IsSaved = true };
            }
        }

        _recognizedSegments = updatedSegments;
        WordBreakdown.ItemsSource = _recognizedSegments;
        UpdateSaveButton();
    }

    private void SaveSegment_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.DataContext is not SentenceAnalysisSegment segment ||
            !segment.CanSave)
        {
            return;
        }

        SaveSegment(segment);
        _recognizedSegments = _recognizedSegments
            .Select(item => item.Hanzi == segment.Hanzi ? item with { IsSaved = true } : item)
            .ToList();
        WordBreakdown.ItemsSource = _recognizedSegments;
        UpdateSaveButton();
    }

    private void SaveSegment(SentenceAnalysisSegment segment)
    {
        var example = BeginnerExampleCatalog.FindForWord(segment.Hanzi);
        var exampleText = example == null ? string.Empty : $"{example.Sentence} - {example.Translation}";
        _vocabularyService.AddWord(segment.Hanzi, segment.Pinyin, segment.Meaning, exampleText);
    }

    private void Expand_Click(object sender, RoutedEventArgs e)
    {
        var isExpanded = DetailsPanel.Visibility != Visibility.Visible;
        DetailsPanel.Visibility = isExpanded ? Visibility.Visible : Visibility.Collapsed;
        ExpandButton.Content = isExpanded ? "Hide details" : "Word details";
    }

    private void UseClipboard_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var text = Clipboard.ContainsText() ? Clipboard.GetText() : string.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                LookupStatus.Text = "No copied text was found. Copy a selection yourself, then try again.";
                return;
            }

            DisplayText(text, "Read from clipboard without changing it.");
        }
        catch (Exception exception) when (exception is ExternalException or InvalidOperationException)
        {
            LookupStatus.Text = "The clipboard is temporarily unavailable. Try again in a moment.";
        }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        PositionNearAnchor(_anchorPosition ?? GetCursorPosition());
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }

    private void Window_Deactivated(object? sender, EventArgs e)
    {
        Close();
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void PositionNearAnchor(Point anchor)
    {
        var handle = new WindowInteropHelper(this).Handle;
        var dpi = NativeMethods.GetDpiForWindowSafe(handle);
        var scale = dpi / 96d;
        var width = (int)Math.Ceiling(ActualWidth * scale);
        var height = (int)Math.Ceiling(ActualHeight * scale);
        var nativeAnchor = new NativePoint((int)Math.Round(anchor.X), (int)Math.Round(anchor.Y));
        var monitor = NativeMethods.MonitorFromPoint(nativeAnchor, NativeMethods.MonitorDefaultToNearest);
        var monitorInfo = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (monitor == IntPtr.Zero || !NativeMethods.GetMonitorInfo(monitor, ref monitorInfo))
            return;

        var workArea = monitorInfo.WorkArea;
        var left = nativeAnchor.X + (int)(12 * scale);
        var top = nativeAnchor.Y + (int)(12 * scale);
        if (left + width > workArea.Right)
            left = nativeAnchor.X - width - (int)(12 * scale);
        if (top + height > workArea.Bottom)
            top = nativeAnchor.Y - height - (int)(12 * scale);

        left = Math.Clamp(left, workArea.Left, Math.Max(workArea.Left, workArea.Right - width));
        top = Math.Clamp(top, workArea.Top, Math.Max(workArea.Top, workArea.Bottom - height));
        NativeMethods.SetWindowPos(
            handle,
            NativeMethods.HwndTopmost,
            left,
            top,
            width,
            height,
            NativeMethods.SwpNoActivate | NativeMethods.SwpShowWindow);
    }

    private static Point GetCursorPosition()
    {
        return NativeMethods.GetCursorPos(out var cursor)
            ? new Point(cursor.X, cursor.Y)
            : new Point(100, 100);
    }

    private static class NativeMethods
    {
        internal const uint MonitorDefaultToNearest = 2;
        internal const uint SwpNoActivate = 0x0010;
        internal const uint SwpShowWindow = 0x0040;
        internal static readonly IntPtr HwndTopmost = new(-1);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetCursorPos(out NativePoint point);

        [DllImport("user32.dll")]
        internal static extern IntPtr MonitorFromPoint(NativePoint point, uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfo monitorInfo);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

        [DllImport("user32.dll", EntryPoint = "GetDpiForWindow")]
        private static extern uint GetDpiForWindow(IntPtr window);

        internal static uint GetDpiForWindowSafe(IntPtr window)
        {
            try
            {
                return GetDpiForWindow(window);
            }
            catch (EntryPointNotFoundException)
            {
                return 96;
            }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint(int x, int y)
    {
        public int X = x;
        public int Y = y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect Monitor;
        public NativeRect WorkArea;
        public uint Flags;
    }
}
