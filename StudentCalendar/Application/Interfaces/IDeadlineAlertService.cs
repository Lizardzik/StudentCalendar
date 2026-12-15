using StudentCalendar.Application.Models;

namespace StudentCalendar.Application.Interfaces;

public interface IDeadlineAlertService
{
    Task<DeadlineAlertsSummary> GetAlertsSummaryAsync(int badgeDaysAhead = 3, int toastDaysAhead = 1);
}