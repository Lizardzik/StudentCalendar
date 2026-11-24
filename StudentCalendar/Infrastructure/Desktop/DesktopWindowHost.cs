using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace StudentCalendar.Infrastructure.Desktop;

public static class DesktopWindowHost
{
    public static void RunWindow(string url)
    {
        ManualResetEventSlim windowClosedSignal = new(false);

        Thread uiThread = new(() =>
        {
            System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            using Form mainForm = new()
            {
                Text = "Kalendarz Studenta",
                WindowState = FormWindowState.Maximized,
                StartPosition = FormStartPosition.CenterScreen,
                MinimumSize = new Size(1024, 700)
            };

            if (!string.IsNullOrWhiteSpace(Environment.ProcessPath))
            {
                mainForm.Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
            }

            using WebView2 webView = new()
            {
                Dock = DockStyle.Fill
            };

            mainForm.Controls.Add(webView);
            mainForm.Shown += async (_, _) =>
            {
                await webView.EnsureCoreWebView2Async();
                webView.CoreWebView2.Navigate(url);
            };

            System.Windows.Forms.Application.Run(mainForm);
            windowClosedSignal.Set();
        });

        uiThread.SetApartmentState(ApartmentState.STA);
        uiThread.Start();
        windowClosedSignal.Wait();
    }
}