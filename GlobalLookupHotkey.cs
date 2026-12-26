using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Interop;

namespace ZhongMode;

public enum GlobalLookupHotkey
{
    ControlShiftSpace,
    ControlAltL,
    ControlShiftF8
}

public sealed class GlobalHotkeyManager : IDisposable
{
    private const int HotkeyId = 0x5A31;
    private const int WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint ModNoRepeat = 0x4000;

    private HwndSource? _source;
    private IntPtr _windowHandle;
    private Action? _onPressed;
    private GlobalLookupHotkey _currentHotkey;
    private bool _isRegistered;

    public bool TryRegister(Window window, GlobalLookupHotkey hotkey, Action onPressed)
    {
        _windowHandle = new WindowInteropHelper(window).Handle;
        _source = HwndSource.FromHwnd(_windowHandle);
        _onPressed = onPressed;
        _currentHotkey = hotkey;
        _source?.AddHook(WindowMessageHook);
        return Register(hotkey);
    }

    public bool TryChange(GlobalLookupHotkey hotkey)
    {
        if (_isRegistered)
        {
            NativeMethods.UnregisterHotKey(_windowHandle, HotkeyId);
            _isRegistered = false;
        }

        if (Register(hotkey))
            return true;

        Register(_currentHotkey);
        return false;
    }

    private bool Register(GlobalLookupHotkey hotkey)
    {
        var (modifiers, key) = hotkey switch
        {
            GlobalLookupHotkey.ControlAltL => (ModControl | ModAlt | ModNoRepeat, (uint)'L'),
            GlobalLookupHotkey.ControlShiftF8 => (ModControl | ModShift | ModNoRepeat, 0x77u),
            _ => (ModControl | ModShift | ModNoRepeat, 0x20u)
        };

        _isRegistered = NativeMethods.RegisterHotKey(_windowHandle, HotkeyId, modifiers, key);
        if (_isRegistered)
            _currentHotkey = hotkey;

        return _isRegistered;
    }

    private IntPtr WindowMessageHook(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == WmHotkey && wParam.ToInt32() == HotkeyId)
        {
            handled = true;
            _onPressed?.Invoke();
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_isRegistered)
        {
            NativeMethods.UnregisterHotKey(_windowHandle, HotkeyId);
            _isRegistered = false;
        }

        _source?.RemoveHook(WindowMessageHook);
        _source = null;
        _onPressed = null;
    }

    private static class NativeMethods
    {
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }
}

public static class HotkeySettingsStore
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ZhongMode",
        "settings.json");

    public static GlobalLookupHotkey Load()
    {
        try
        {
            var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(SettingsPath));
            return settings != null && Enum.IsDefined(typeof(GlobalLookupHotkey), settings.Hotkey)
                ? settings.Hotkey
                : GlobalLookupHotkey.ControlShiftSpace;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return GlobalLookupHotkey.ControlShiftSpace;
        }
    }

    public static bool Save(GlobalLookupHotkey hotkey)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(new Settings(hotkey)));
            return true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private sealed record Settings(GlobalLookupHotkey Hotkey);
}
