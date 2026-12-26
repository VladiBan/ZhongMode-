using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows;

namespace ZhongMode;

public sealed record SelectedTextCaptureResult(string? Text, string Status, Point? AnchorPosition = null);

public sealed class SelectedTextCaptureService
{
    private const int MaximumSelectionLength = 5000;

    public SelectedTextCaptureResult CaptureFromForegroundApplication()
    {
        var foregroundWindow = NativeMethods.GetForegroundWindow();
        if (foregroundWindow == IntPtr.Zero)
            return new SelectedTextCaptureResult(null, "Could not identify the foreground application.");

        NativeMethods.GetWindowThreadProcessId(foregroundWindow, out var processId);
        if (processId == Environment.ProcessId)
            return new SelectedTextCaptureResult(null, "Select text in another application, then press the lookup shortcut.");

        try
        {
            var element = AutomationElement.FocusedElement;
            for (var depth = 0; element != null && depth < 12; depth++)
            {
                var selection = ReadTextSelection(element);
                if (selection != null)
                    return new SelectedTextCaptureResult(
                        selection.Value.Text.Trim(),
                        "Selected text captured.",
                        selection.Value.AnchorPosition);

                element = TreeWalker.ControlViewWalker.GetParent(element);
            }
        }
        catch (Exception exception) when (exception is ElementNotAvailableException or COMException or
                                           InvalidOperationException or UnauthorizedAccessException or TimeoutException)
        {
            return new SelectedTextCaptureResult(null, "The foreground application did not provide an accessible text selection.");
        }

        return new SelectedTextCaptureResult(
            null,
            "This application did not expose its selection through Windows UI Automation. Copy the text yourself, then use the clipboard option below.");
    }

    private static TextSelection? ReadTextSelection(AutomationElement element)
    {
        if (element.TryGetCurrentPattern(TextPattern.Pattern, out var textPatternObject) &&
            textPatternObject is TextPattern textPattern)
        {
            var ranges = textPattern.GetSelection();
            var selectedText = string.Join(Environment.NewLine,
                ranges.Select(range => range.GetText(MaximumSelectionLength)));
            if (!string.IsNullOrWhiteSpace(selectedText))
                return new TextSelection(selectedText, ranges.Select(GetRangeAnchor).FirstOrDefault(point => point != null));
        }

        if (element.TryGetCurrentPattern(SelectionPattern.Pattern, out var selectionPatternObject) &&
            selectionPatternObject is SelectionPattern selectionPattern)
        {
            var selectedElements = selectionPattern.Current.GetSelection();
            var selectedItems = selectedElements
                .Select(GetElementText)
                .Where(text => !string.IsNullOrWhiteSpace(text));
            var selectedText = string.Join(Environment.NewLine, selectedItems);
            if (!string.IsNullOrWhiteSpace(selectedText))
                return new TextSelection(selectedText, selectedElements.Select(GetElementAnchor).FirstOrDefault(point => point != null));
        }

        return null;
    }

    private static Point? GetRangeAnchor(TextPatternRange range)
    {
        var bounds = range.GetBoundingRectangles()
            .FirstOrDefault(rectangle => !rectangle.IsEmpty && rectangle.Width > 0 && rectangle.Height > 0);
        if (bounds.IsEmpty || bounds.Width <= 0 || bounds.Height <= 0)
            return null;

        return new Point(bounds.Left + bounds.Width / 2, bounds.Bottom);
    }

    private static Point? GetElementAnchor(AutomationElement element)
    {
        var bounds = element.Current.BoundingRectangle;
        return bounds.IsEmpty || bounds.Width <= 0 || bounds.Height <= 0
            ? null
            : new Point(bounds.Left + bounds.Width / 2, bounds.Bottom);
    }

    private static string? GetElementText(AutomationElement element)
    {
        if (element.TryGetCurrentPattern(TextPattern.Pattern, out var textPatternObject) &&
            textPatternObject is TextPattern textPattern)
        {
            var text = string.Join(
                Environment.NewLine,
                textPattern.GetSelection().Select(range => range.GetText(MaximumSelectionLength)));
            if (!string.IsNullOrWhiteSpace(text))
                return text;
        }

        if (element.TryGetCurrentPattern(ValuePattern.Pattern, out var valuePatternObject) &&
            valuePatternObject is ValuePattern valuePattern &&
            !string.IsNullOrWhiteSpace(valuePattern.Current.Value))
        {
            return valuePattern.Current.Value;
        }

        return element.Current.Name;
    }

    private readonly record struct TextSelection(string Text, Point? AnchorPosition);

    private static class NativeMethods
    {
        [DllImport("user32.dll")]
        internal static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr windowHandle, out uint processId);
    }
}
