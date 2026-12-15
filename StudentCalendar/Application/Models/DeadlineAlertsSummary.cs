namespace StudentCalendar.Application.Models;

public class DeadlineAlertsSummary
{
    public int UrgentProjectsCount { get; set; }
    public int UrgentExamsCount { get; set; }
    public int TotalUrgentCount => UrgentProjectsCount + UrgentExamsCount;
    public List<DeadlineAlertItem> AllUrgentAlerts { get; set; } = new();
    public List<DeadlineAlertItem> ImmediateAlerts => AllUrgentAlerts
        .Where(item => item.IsImmediateForToast)
        .ToList();
}