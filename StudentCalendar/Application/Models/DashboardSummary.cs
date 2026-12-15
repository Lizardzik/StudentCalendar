using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Models;

public class DashboardSummary
{
    public ScheduleSession? NextSession { get; set; }
    public List<ScheduleSession> TodaySessions { get; set; } = new();
    public List<ScheduleSession> CurrentWeekSessions { get; set; } = new();
    public List<DeadlineAlertItem> UrgentAlerts { get; set; } = new();
    public List<ProjectTask> UpcomingProjects { get; set; } = new();
    public List<ExamItem> UpcomingExams { get; set; } = new();
    public List<SubjectExamCoverageItem> SubjectCoverages { get; set; } = new();
    public int WeekSessionsCount { get; set; }
    public int ActiveProjectsCount { get; set; }
    public int UrgentProjectsCount { get; set; }
    public int UpcomingExamsCount { get; set; }
    public int UrgentExamsCount { get; set; }
    public int SubjectsWithoutAssessmentCount => SubjectCoverages.Count(item => !item.HasAnyAssessment);
}