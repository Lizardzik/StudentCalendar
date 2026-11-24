using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class ExamService : IExamService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public ExamService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<ExamItem>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.ExamItems
            .Include(exam => exam.Subject)
            .AsNoTracking()
            .OrderBy(exam => exam.ExamDate)
            .ToListAsync();
    }

    public async Task AddAsync(ExamItem exam)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ExamItems.Add(exam);
        await context.SaveChangesAsync();
    }

    public async Task UpdateGradeAsync(int id, string? grade)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ExamItem? entity = await context.ExamItems.FindAsync(id);
        if (entity is not null)
        {
            entity.Grade = string.IsNullOrWhiteSpace(grade) ? null : grade.Trim();
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ExamItem? entity = await context.ExamItems.FindAsync(id);
        if (entity is not null)
        {
            context.ExamItems.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}