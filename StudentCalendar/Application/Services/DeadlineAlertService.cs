using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Helpers;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Models;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class DeadlineAlertService : IDeadlineAlertService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public DeadlineAlertService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<DeadlineAlertsSummary> GetAlertsSummaryAsync(int badgeDaysAhead = 3, int toastDaysAhead = 1)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();

        DateTime today = DateTime.Today;
        DateTime badgeThresholdDate = today.AddDays(badgeDaysAhead);
        DateTime toastThresholdDate = today.AddDays(toastDaysAhead);

        List<ProjectTask> urgentProjects = await context.ProjectTasks
            .Include(project => project.Subject)
            .AsNoTracking()
            .Where(project =>
                (project.Status == ProjectStatus.Todo || project.Status == ProjectStatus.InProgress) &&
                project.DueDate.Date <= badgeThresholdDate)
            .OrderBy(project => project.DueDate)
            .ToListAsync();

        List<ExamItem> urgentExams = await context.ExamItems
            .Include(exam => exam.Subject)
            .AsNoTracking()
            .Where(exam =>
                exam.ExamDate.Date >= today &&
                exam.ExamDate.Date <= badgeThresholdDate &&
                string.IsNullOrWhiteSpace(exam.Grade))
            .OrderBy(exam => exam.ExamDate)
            .ToListAsync();

        List<DeadlineAlertItem> urgentAlerts = new();

        foreach (ProjectTask project in urgentProjects)
        {
            urgentAlerts.Add(new DeadlineAlertItem
            {
                Title = project.Title,
                CategoryLabel = "Projekt",
                TargetTabName = "Projekty",
                TargetRoute = "/projekty",
                SubjectName = project.Subject?.Name ?? "Ogólne",
                SubjectColorHex = SubjectColorPalette.ResolveColor(project.Subject),
                SubjectId = project.SubjectId,
                DueDate = project.DueDate,
                IsToday = project.DueDate.Date == today,
                IsOverdue = project.DueDate.Date < today,
                IsImmediateForToast = project.DueDate.Date >= today && project.DueDate.Date <= toastThresholdDate
            });
        }

        foreach (ExamItem exam in urgentExams)
        {
            urgentAlerts.Add(new DeadlineAlertItem
            {
                Title = exam.Title,
                CategoryLabel = PolishLabelMapper.GetExamTypeName(exam.Type),
                TargetTabName = "Kolokwia i egzaminy",
                TargetRoute = "/egzaminy",
                SubjectName = exam.Subject?.Name ?? "Ogólne",
                SubjectColorHex = SubjectColorPalette.ResolveColor(exam.Subject),
                SubjectId = exam.SubjectId,
                DueDate = exam.ExamDate,
                IsToday = exam.ExamDate.Date == today,
                IsOverdue = false,
                IsImmediateForToast = exam.ExamDate.Date <= toastThresholdDate
            });
        }

        List<DeadlineAlertItem> sortedAlerts = urgentAlerts
            .OrderBy(item => item.DueDate.Date)
            .ThenBy(item => item.Title)
            .ToList();

        return new DeadlineAlertsSummary
        {
            UrgentProjectsCount = urgentProjects.Count,
            UrgentExamsCount = urgentExams.Count,
            AllUrgentAlerts = sortedAlerts
        };
    }
}