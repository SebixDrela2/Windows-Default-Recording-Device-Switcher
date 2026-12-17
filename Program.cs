using Application = System.Windows.Forms.Application;

namespace AudioSwitcher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        if (!OperatingSystem.IsWindows())
        {
            MessageBox.Show(
                "This application only runs on Windows.",
                "Audio Device Toggle",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        ApplicationConfiguration.Initialize();

        using var switcher = new AudioDeviceSwitcher();
        using var hotkeyWindow = new HotkeyWindow();
        using var trayIcon = CreateTrayIcon();

        hotkeyWindow.HotkeyPressed += (_, _) =>
        {
            try
            {
                var next = switcher.ToggleDefaultRecordingDevice();
                trayIcon.ShowBalloonTip(
                    1500,
                    "Recording device switched",
                    next.FriendlyName,
                    ToolTipIcon.Info);
            }
            catch (Exception ex)
            {
                trayIcon.ShowBalloonTip(
                    3000,
                    "Failed to switch recording device",
                    ex.Message,
                    ToolTipIcon.Error);
            }
        };

        Application.ApplicationExit += (_, _) => trayIcon.Visible = false;
        Application.Run(new ApplicationContext());
    }

    private static NotifyIcon CreateTrayIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Exit", null, (_, _) => Application.Exit());

        var icon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Audio Device Toggle — Function F7",
            ContextMenuStrip = menu,
            Visible = true
        };

        return icon;
    }
}