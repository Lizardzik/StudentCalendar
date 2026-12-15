using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace StudentCalendar.Infrastructure.Desktop;

public static class DesktopWindowHost
{
    public static void RunWindow(
        string url,
        EventWaitHandle toggleWindowSignal,
        WindowsTaskbarNotificationService notificationService)
    {
        ManualResetEventSlim windowClosedSignal = new(false);

        Thread uiThread = new(() =>
        {
            System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.SystemAware);
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            Rectangle workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1440, 900);
            int windowWidth = (int)(workingArea.Width * 0.8);
            int windowHeight = (int)(workingArea.Height * 0.8);

            using Form mainForm = new()
            {
                Text = "Kalendarz Studenta",
                WindowState = FormWindowState.Normal,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(windowWidth, windowHeight),
                MinimumSize = new Size(960, 640),
                ShowInTaskbar = true,
                MinimizeBox = true,
                MaximizeBox = true
            };

            if (!string.IsNullOrWhiteSpace(Environment.ProcessPath))
            {
                mainForm.Icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath);
            }

            using NotifyIcon trayIcon = new()
            {
                Icon = mainForm.Icon ?? SystemIcons.Application,
                Text = "Kalendarz Studenta",
                Visible = true
            };

            trayIcon.BalloonTipClicked += (_, _) => RestoreWindow(mainForm);
            trayIcon.MouseClick += (_, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    RestoreWindow(mainForm);
                }
            };

            using WebView2 webView = new()
            {
                Dock = DockStyle.Fill
            };

            using System.Windows.Forms.Timer refreshTimer = new()
            {
                Interval = 600_000
            };

            refreshTimer.Tick += async (_, _) => await notificationService.RefreshAsync();

            mainForm.Controls.Add(webView);
            mainForm.Shown += async (_, _) =>
            {
                notificationService.AttachWindow(mainForm, trayIcon);
                await notificationService.RefreshAsync();
                await notificationService.ShowStartupNotificationsAsync();
                refreshTimer.Start();

                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "StudentCalendar",
                    "WebView2");

                CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await webView.EnsureCoreWebView2Async(environment);
                webView.CoreWebView2.Navigate(url);
            };

            Thread signalListenerThread = new(() =>
            {
                while (!mainForm.IsDisposed)
                {
                    toggleWindowSignal.WaitOne();
                    if (mainForm.IsDisposed || !mainForm.IsHandleCreated)
                    {
                        break;
                    }

                    mainForm.BeginInvoke(() => ToggleWindowState(mainForm));
                }
            })
            {
                IsBackground = true
            };

            signalListenerThread.Start();
            System.Windows.Forms.Application.Run(mainForm);
            trayIcon.Visible = false;
            windowClosedSignal.Set();
        });

        uiThread.SetApartmentState(ApartmentState.STA);
        uiThread.Start();
        windowClosedSignal.Wait();
    }

    private static void RestoreWindow(Form form)
    {
        form.Show();
        form.WindowState = FormWindowState.Normal;
        form.Activate();
        TaskbarOverlayInterop.BringWindowToFront(form.Handle);
    }

    private static void ToggleWindowState(Form form)
    {
        if (form.WindowState == FormWindowState.Minimized || !form.Visible)
        {
            RestoreWindow(form);
        }
        else
        {
            form.WindowState = FormWindowState.Minimized;
        }
    }
}