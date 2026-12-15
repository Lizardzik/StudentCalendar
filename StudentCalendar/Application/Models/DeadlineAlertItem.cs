namespace StudentCalendar.Application.Models;

public class DeadlineAlertItem
{
    public string Title { get; set; } = string.Empty;
    public string CategoryLabel { get; set; } = string.Empty;
    public string TargetTabName { get; set; } = string.Empty;
    public string TargetRoute { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectColorHex { get; set; } = "#64748b";
    public int? SubjectId { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsToday { get; set; }
    public bool IsOverdue { get; set; }
    public bool IsImmediateForToast { get; set; }
}