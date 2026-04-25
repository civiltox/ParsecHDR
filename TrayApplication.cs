using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ParsecHDR;

class TrayApplication : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly System.Windows.Forms.Timer _pollTimer;
    private readonly ToolStripMenuItem _statusItem;
    private readonly ToolStripMenuItem _hdrItem;
    private readonly ToolStripMenuItem _debugItem;
    private bool _wasConnected;
    private bool _hdrWasEnabled;

    public TrayApplication()
    {
        _statusItem = new ToolStripMenuItem("Status: Idle") { Enabled = false };
        _hdrItem = new ToolStripMenuItem("HDR: Checking...") { Enabled = false };
        _debugItem = new ToolStripMenuItem("Debug logging", null, OnToggleDebug)
        {
            Checked = Logger.IsDebugEnabled
        };

        var startupItem = new ToolStripMenuItem("Run on startup", null, OnToggleStartup)
        {
            Checked = StartupManager.IsEnabled
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add(_statusItem);
        menu.Items.Add(_hdrItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Open log folder", null, (_, _) => OpenLogFolder());
        menu.Items.Add(_debugItem);
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => ExitApplication());

        _trayIcon = new NotifyIcon
        {
            Icon = IconHelper.CreateTrayIcon(),
            Text = "ParsecHDR",
            ContextMenuStrip = menu,
            Visible = true
        };

        _pollTimer = new System.Windows.Forms.Timer { Interval = 2000 };
        _pollTimer.Tick += (_, _) => CheckState();
        _pollTimer.Start();

        CheckState();
    }

    private void CheckState()
    {
        try
        {
            bool connected = ParsecDetector.IsParsecConnected();
            bool hdrEnabled = HdrManager.IsHdrEnabled();
            _hdrItem.Text = $"HDR: {(hdrEnabled ? "Enabled" : "Disabled")}";

            if (connected)
            {
                _statusItem.Text = "Status: Parsec connected";
                _trayIcon.Text = "ParsecHDR - Parsec connected";

                if (!_wasConnected)
                {
                    _hdrWasEnabled = hdrEnabled;
                    if (hdrEnabled)
                    {
                        HdrManager.SetHdr(false);
                        _trayIcon.ShowBalloonTip(3000, "ParsecHDR", "HDR disabled for Parsec session.", ToolTipIcon.Info);
                    }
                }
                else if (hdrEnabled)
                {
                    HdrManager.SetHdr(false);
                }
            }
            else
            {
                _statusItem.Text = "Status: Idle";
                _trayIcon.Text = "ParsecHDR - Idle";

                if (_hdrWasEnabled)
                {
                    HdrManager.SetHdr(true);
                    if (HdrManager.IsHdrEnabled())
                    {
                        _trayIcon.ShowBalloonTip(3000, "ParsecHDR", "HDR re-enabled after Parsec session.", ToolTipIcon.Info);
                        _hdrWasEnabled = false;
                    }
                }
            }

            _wasConnected = connected;
        }
        catch (Exception ex)
        {
            Logger.Error($"CheckState: {ex}");
            _statusItem.Text = "Status: Error";
            _trayIcon.Text = $"ParsecHDR - {ex.Message}";
        }
    }

    private static void OnToggleDebug(object? sender, EventArgs e)
    {
        Logger.ToggleDebug();
        if (sender is ToolStripMenuItem item)
            item.Checked = Logger.IsDebugEnabled;
    }

    private static void OnToggleStartup(object? sender, EventArgs e)
    {
        StartupManager.Toggle();
        if (sender is ToolStripMenuItem item)
            item.Checked = StartupManager.IsEnabled;
    }

    private static void OpenLogFolder()
    {
        string dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ParsecHDR");
        Process.Start(new ProcessStartInfo("explorer.exe", dir) { UseShellExecute = true });
    }

    private void ExitApplication()
    {
        _pollTimer?.Stop();
        _trayIcon?.Dispose();
        Application.Exit();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _trayIcon?.Dispose();
            _pollTimer?.Dispose();
        }
        base.Dispose(disposing);
    }
}
