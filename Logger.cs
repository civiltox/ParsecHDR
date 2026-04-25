using System;
using System.IO;
using System.Text.Json;

namespace ParsecHDR;

enum LogLevel { Debug, Info, Warning, Error }

static class Logger
{
    private static readonly string LogDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ParsecHDR");
    private static readonly string LogFile = Path.Combine(LogDir, "parsec-hdr.log");
    private static readonly string SettingsFile = Path.Combine(LogDir, "settings.json");
    private const long MaxLogSize = 100 * 1024; // 100 KB

    public static LogLevel Level { get; private set; } = LogLevel.Error;

    static Logger()
    {
        LoadSettings();
    }

    public static bool IsDebugEnabled => Level <= LogLevel.Debug;

    public static void ToggleDebug()
    {
        Level = IsDebugEnabled ? LogLevel.Error : LogLevel.Debug;
        SaveSettings();
    }

    public static void Debug(string msg) => Write(LogLevel.Debug, msg);
    public static void Info(string msg) => Write(LogLevel.Info, msg);
    public static void Warning(string msg) => Write(LogLevel.Warning, msg);
    public static void Error(string msg) => Write(LogLevel.Error, msg);

    private static void Write(LogLevel level, string msg)
    {
        if (level < Level) return;

        try
        {
            Directory.CreateDirectory(LogDir);
            string line = $"[{DateTime.Now:HH:mm:ss}] [{level}] {msg}";

            if (File.Exists(LogFile) && new FileInfo(LogFile).Length > MaxLogSize)
                File.Move(LogFile, LogFile + ".old", true);

            File.AppendAllText(LogFile, line + Environment.NewLine);
        }
        catch { }
    }

    private static void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsFile)) return;
            var json = JsonSerializer.Deserialize<Settings>(File.ReadAllText(SettingsFile));
            if (json?.DebugLogging == true)
                Level = LogLevel.Debug;
        }
        catch { }
    }

    private static void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(LogDir);
            var json = new Settings { DebugLogging = IsDebugEnabled };
            File.WriteAllText(SettingsFile, JsonSerializer.Serialize(json, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    private class Settings
    {
        public bool DebugLogging { get; set; }
    }
}
