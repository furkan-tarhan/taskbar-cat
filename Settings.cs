using System.Text.Json;
using Microsoft.Win32;

namespace Kedi;

public sealed class Settings
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public static readonly string Folder = Environment.GetEnvironmentVariable("KEDI_KLASOR")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HamurKedi");
    static readonly string FilePath = Path.Combine(Folder, "kedi.json");

    public bool Yarn { get; set; } = true;
    /// <summary>Kedinin ve yumağın yeri, ekran genişliğine oranla.</summary>
    public float CatAt { get; set; } = 0.7f;
    public float YarnAt { get; set; } = 0.62f;

    public static Settings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException) { return new(); }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    public static bool RunAtStartup
    {
        get { using var k = Registry.CurrentUser.OpenSubKey(RunKey); return k?.GetValue("HamurKedi") != null; }
        set
        {
            using var k = Registry.CurrentUser.CreateSubKey(RunKey);
            if (value) k.SetValue("HamurKedi", $"\"{Environment.ProcessPath}\"");
            else k.DeleteValue("HamurKedi", false);
        }
    }
}
