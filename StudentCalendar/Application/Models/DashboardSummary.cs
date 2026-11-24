using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Models;

public class DashboardSummary
{
    public List<ScheduleSession> CurrentWeekSessions { get; set; } = new();
    public List<ProjectTask> UpcomingProjects { get; set; } = new();
    public List<ExamItem> UpcomingExams { get; set; } = new();
    public int WeekSessionsCount { get; set; }
    public int ActiveProjectsCount { get; set; }
    public int UpcomingExamsCount { get; set; }
}