using System.Text;
using System.Windows.Forms;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Models;

namespace StudentCalendar.Infrastructure.Desktop;

public class WindowsTaskbarNotificationService : ITaskbarNotificationService
{
    private readonly IServiceScopeFactory scopeFactory;
    private Form? targetForm;
    private NotifyIcon? notifyIcon;
    private IntPtr currentBadgeHandle = IntPtr.Zero;

    public WindowsTaskbarNotificationService(IServiceScopeFactory scopeFactory)
    {
        this.scopeFactory = scopeFactory;
    }

    public void AttachWindow(Form form, NotifyIcon trayIcon)
    {
        targetForm = form;
        notifyIcon = trayIcon;
        targetForm.FormClosed += (_, _) => ReleaseCurrentIcon();
    }

    public event Action? AlertsChanged;

    public async Task RefreshAsync()
    {
        AlertsChanged?.Invoke();

        if (targetForm is null || targetForm.IsDisposed)
        {
            return;
        }

        using IServiceScope scope = scopeFactory.CreateScope();
        IDeadlineAlertService alertService = scope.ServiceProvider.GetRequiredService<IDeadlineAlertService>();
        DeadlineAlertsSummary summary = await alertService.GetAlertsSummaryAsync();

        if (targetForm.IsHandleCreated && !targetForm.IsDisposed)
        {
            targetForm.BeginInvoke(() => ApplyBadgeOnUiThread(summary));
        }
    }

    public async Task ShowStartupNotificationsAsync()
    {
        if (targetForm is null || targetForm.IsDisposed || notifyIcon is null)
        {
            return;
        }

        using IServiceScope scope = scopeFactory.CreateScope();
        IDeadlineAlertService alertService = scope.ServiceProvider.GetRequiredService<IDeadlineAlertService>();
        DeadlineAlertsSummary summary = await alertService.GetAlertsSummaryAsync();

        if (summary.ImmediateAlerts.Count == 0)
        {
            return;
        }

        string title = summary.ImmediateAlerts.Count == 1
            ? "Zbliżający się termin w kalendarzu"
            : $"Nadchodzące terminy ({summary.ImmediateAlerts.Count})";

        string message = BuildNotificationBody(summary.ImmediateAlerts);

        if (targetForm.IsHandleCreated && !targetForm.IsDisposed)
        {
            targetForm.BeginInvoke(() =>
            {
                if (notifyIcon is not null)
                {
                    notifyIcon.ShowBalloonTip(8000, title, message, ToolTipIcon.Info);
                }
            });
        }
    }

    private static string BuildNotificationBody(IReadOnlyList<DeadlineAlertItem> alerts)
    {
        StringBuilder builder = new();
        int visibleCount = Math.Min(alerts.Count, 3);

        for (int index = 0; index < visibleCount; index++)
        {
            DeadlineAlertItem item = alerts[index];
            string dayPrefix = item.IsToday ? "Dzisiaj" : "Jutro";
            string line = $"{dayPrefix}: {item.CategoryLabel} - {item.Title} ({item.SubjectName})";

            if (line.Length > 72)
            {
                line = line[..69] + "...";
            }

            if (index > 0)
            {
                builder.AppendLine();
            }

            builder.Append(line);
        }

        int remainingCount = alerts.Count - visibleCount;
        if (remainingCount > 0)
        {
            builder.AppendLine();
            builder.Append($"Oraz {remainingCount} inne terminy.");
        }

        return builder.ToString();
    }

    private void ApplyBadgeOnUiThread(DeadlineAlertsSummary summary)
    {
        if (targetForm is null || targetForm.IsDisposed || !targetForm.IsHandleCreated)
        {
            return;
        }

        ReleaseCurrentIcon();

        if (summary.TotalUrgentCount <= 0)
        {
            TaskbarOverlayInterop.ClearBadgeIcon(targetForm.Handle);
            return;
        }

        currentBadgeHandle = TaskbarBadgeRenderer.CreateCountBadgeIcon(summary.TotalUrgentCount);
        string description = $"Pilne terminy: {summary.TotalUrgentCount} (projekty: {summary.UrgentProjectsCount}, zaliczenia: {summary.UrgentExamsCount})";

        TaskbarOverlayInterop.SetBadgeIcon(
            targetForm.Handle,
            currentBadgeHandle,
            description);
    }

    private void ReleaseCurrentIcon()
    {
        if (currentBadgeHandle != IntPtr.Zero)
        {
            TaskbarOverlayInterop.DestroyNativeIcon(currentBadgeHandle);
            currentBadgeHandle = IntPtr.Zero;
        }
    }
}