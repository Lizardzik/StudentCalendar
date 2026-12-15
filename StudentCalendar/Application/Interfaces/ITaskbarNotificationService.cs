namespace StudentCalendar.Application.Interfaces;

public interface ITaskbarNotificationService
{
    event Action? AlertsChanged;
    Task RefreshAsync();
}