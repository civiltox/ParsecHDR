using System;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Win32;

namespace ParsecHDR;

static class StartupManager
{
    private const string RegistryKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
    private const string AppName = "ParsecHDR";

    public static bool IsEnabled
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
                string? value = key?.GetValue(AppName) as string;
                return value == QuotedPath();
            }
            catch { return false; }
        }
    }

    public static void Toggle()
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RegistryKey);
            if (IsEnabled)
            {
                key.DeleteValue(AppName, false);
            }
            else
            {
                key.SetValue(AppName, QuotedPath());
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"StartupManager.Toggle: {ex.Message}");
        }
    }

    private static string QuotedPath()
    {
        return $"\"{Process.GetCurrentProcess().MainModule?.FileName ?? Assembly.GetExecutingAssembly().Location}\"";
    }
}
