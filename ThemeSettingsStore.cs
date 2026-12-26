using System.IO;

namespace ZhongMode;

internal static class ThemeSettingsStore
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ZhongMode", "theme.txt");

    public static string Load()
    {
        try
        {
            return File.Exists(SettingsPath) && File.ReadAllText(SettingsPath).Trim() == "Light"
                ? "Light" : "Dark";
        }
        catch (IOException)
        {
            return "Dark";
        }
    }

    public static void Save(string theme)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, theme == "Light" ? "Light" : "Dark");
        }
        catch (IOException)
        {
            // Theme remains active for this session even if saving fails.
        }
    }
}
