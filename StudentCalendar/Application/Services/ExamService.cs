using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Helpers;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class ExamService : IExamService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;
    private readonly ITaskbarNotificationService taskbarNotificationService;

    public ExamService(
        IDbContextFactory<AppDbContext> contextFactory,
        ITaskbarNotificationService taskbarNotificationService)
    {
        this.contextFactory = contextFactory;
        this.taskbarNotificationService = taskbarNotificationService;
    }

    public async Task<List<ExamItem>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        List<ExamItem> exams = await context.ExamItems
            .Include(exam => exam.Subject)
            .AsNoTracking()
            .ToListAsync();

        return exams
            .OrderBy(ExamStatusHelper.GetSortPriority)
            .ThenBy(exam => exam.ExamDate)
            .ToList();
    }

    public async Task AddAsync(ExamItem exam)
    {
        if (!ExamStatusHelper.CanAssignGrade(exam.ExamDate))
        {
            exam.Grade = null;
        }

        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ExamItems.Add(exam);
        await context.SaveChangesAsync();
        await taskbarNotificationService.RefreshAsync();
    }

    public async Task UpdateGradeAsync(int id, string? grade)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ExamItem? entity = await context.ExamItems.FindAsync(id);
        if (entity is null || !ExamStatusHelper.CanAssignGrade(entity.ExamDate))
        {
            return;
        }

        entity.Grade = string.IsNullOrWhiteSpace(grade) ? null : grade.Trim();
        await context.SaveChangesAsync();
        await taskbarNotificationService.RefreshAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ExamItem? entity = await context.ExamItems.FindAsync(id);
        if (entity is not null)
        {
            context.ExamItems.Remove(entity);
            await context.SaveChangesAsync();
            await taskbarNotificationService.RefreshAsync();
        }
    }
}