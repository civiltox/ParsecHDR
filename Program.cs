using System;
using System.Threading;
using System.Windows.Forms;

namespace ParsecHDR;

static class Program
{
    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Logger.Error($"Unhandled: {e.ExceptionObject}");

        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var mutex = new Mutex(true, "ParsecHDR_SingleInstance", out bool created);
            if (!created)
            {
                MessageBox.Show("ParsecHDR is already running.", "ParsecHDR",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Application.Run(new TrayApplication());
        }
        catch (Exception ex)
        {
            Logger.Error($"Fatal: {ex}");
            MessageBox.Show(ex.Message, "ParsecHDR Fatal Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
