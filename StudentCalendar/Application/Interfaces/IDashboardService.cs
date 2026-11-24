using StudentCalendar.Application.Models;

namespace StudentCalendar.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummary> GetSummaryAsync();
}