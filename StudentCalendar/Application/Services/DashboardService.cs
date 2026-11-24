using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Models;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public DashboardService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();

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

        List<ProjectTask> activeProjects = await context.ProjectTasks
            .Include(project => project.Subject)
            .AsNoTracking()
            .Where(project => project.Status != ProjectStatus.Completed)
            .OrderBy(project => project.DueDate)
            .ToListAsync();

        List<ExamItem> upcomingExams = await context.ExamItems
            .Include(exam => exam.Subject)
            .AsNoTracking()
            .Where(exam => exam.ExamDate >= today)
            .OrderBy(exam => exam.ExamDate)
            .ToListAsync();

        return new DashboardSummary
        {
            CurrentWeekSessions = weekSessions,
            UpcomingProjects = activeProjects.Take(5).ToList(),
            UpcomingExams = upcomingExams.Take(5).ToList(),
            WeekSessionsCount = weekSessions.Count,
            ActiveProjectsCount = activeProjects.Count,
            UpcomingExamsCount = upcomingExams.Count
        };
    }
}