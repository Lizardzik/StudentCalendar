using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Helpers;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Models;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;
    private readonly IDeadlineAlertService deadlineAlertService;

    public DashboardService(
        IDbContextFactory<AppDbContext> contextFactory,
        IDeadlineAlertService deadlineAlertService)
    {
        this.contextFactory = contextFactory;
        this.deadlineAlertService = deadlineAlertService;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();

        DateTime now = DateTime.Now;
        DateTime today = DateTime.Today;
        int daysFromMonday = ((int)today.DayOfWeek + 6) % 7;
        DateTime weekStart = today.AddDays(-daysFromMonday);
        DateTime nextWeekStart = weekStart.AddDays(7);

        List<ScheduleSession> weekSessions = await context.ScheduleSessions
            .Include(session => session.Subject)
            .AsNoTracking()
            .Where(session => session.StartTime >= today && session.StartTime < nextWeekStart)
            .OrderBy(session => session.StartTime)
            .ToListAsync();

        List<ScheduleSession> todaySessions = weekSessions
            .Where(session => session.StartTime.Date == today)
            .ToList();

        ScheduleSession? nextSession = weekSessions
            .FirstOrDefault(session => session.EndTime >= now);

        if (nextSession is null)
        {
            nextSession = await context.ScheduleSessions
                .Include(session => session.Subject)
                .AsNoTracking()
                .Where(session => session.StartTime >= nextWeekStart)
                .OrderBy(session => session.StartTime)
                .FirstOrDefaultAsync();
        }

        List<ProjectTask> activeProjects = await context.ProjectTasks
            .Include(project => project.Subject)
            .AsNoTracking()
            .Where(project => project.Status == ProjectStatus.Todo || project.Status == ProjectStatus.InProgress)
            .OrderBy(project => project.DueDate)
            .ToListAsync();

        List<ExamItem> upcomingExams = await context.ExamItems
            .Include(exam => exam.Subject)
            .AsNoTracking()
            .Where(exam => exam.ExamDate >= today)
            .OrderBy(exam => exam.ExamDate)
            .ToListAsync();

        List<Subject> allSubjects = await context.Subjects
            .Include(subject => subject.Exams)
            .Include(subject => subject.Projects)
            .Include(subject => subject.Sessions)
            .AsSplitQuery()
            .AsNoTracking()
            .ToListAsync();

        List<SubjectExamCoverageItem> coverages = allSubjects
            .Select(subject => new SubjectExamCoverageItem
            {
                SubjectId = subject.Id,
                SubjectName = subject.Name,
                Lecturer = subject.Lecturer,
                ColorHex = SubjectColorPalette.ResolveColor(subject),
                ColloquiumCount = subject.Exams.Count(exam => exam.Type == ExamType.Colloquium),
                ExamCount = subject.Exams.Count(exam => exam.Type == ExamType.Exam || exam.Type == ExamType.Retake),
                ProjectsCount = subject.Projects.Count,
                SessionsCount = subject.Sessions.Count
            })
            .OrderBy(item => item.HasAnyAssessment)
            .ThenBy(item => item.SubjectName)
            .ToList();

        DeadlineAlertsSummary alertsSummary = await deadlineAlertService.GetAlertsSummaryAsync();

        return new DashboardSummary
        {
            NextSession = nextSession,
            TodaySessions = todaySessions,
            CurrentWeekSessions = weekSessions,
            UrgentAlerts = alertsSummary.AllUrgentAlerts,
            UpcomingProjects = activeProjects.Take(4).ToList(),
            UpcomingExams = upcomingExams.Take(4).ToList(),
            SubjectCoverages = coverages,
            WeekSessionsCount = weekSessions.Count,
            ActiveProjectsCount = activeProjects.Count,
            UrgentProjectsCount = alertsSummary.UrgentProjectsCount,
            UpcomingExamsCount = upcomingExams.Count,
            UrgentExamsCount = alertsSummary.UrgentExamsCount
        };
    }
}