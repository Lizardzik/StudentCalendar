using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Helpers;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class ScheduleService : IScheduleService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public ScheduleService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<ScheduleSession>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.ScheduleSessions
            .Include(session => session.Subject)
            .AsNoTracking()
            .OrderBy(session => session.StartTime)
            .ToListAsync();
    }

    public async Task<List<ScheduleSession>> GetByRangeAsync(DateTime start, DateTime end)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.ScheduleSessions
            .Include(session => session.Subject)
            .AsNoTracking()
            .Where(session => session.StartTime >= start && session.StartTime < end)
            .OrderBy(session => session.StartTime)
            .ToListAsync();
    }

    public async Task AddAsync(ScheduleSession session)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ScheduleSessions.Add(session);
        await context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<ScheduleSession> sessions)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ScheduleSessions.AddRange(sessions);
        await context.SaveChangesAsync();
    }

    public async Task AssignSubjectAsync(int sessionId, int? subjectId)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ScheduleSession? entity = await context.ScheduleSessions.FindAsync(sessionId);
        if (entity is not null)
        {
            entity.SubjectId = subjectId;
            await context.SaveChangesAsync();
        }
    }

    public async Task<int> AssignSubjectByTitleAsync(string title, int subjectId)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        string targetCoreTitle = SessionTitleHelper.ExtractCoreSubjectTitle(title);

        List<ScheduleSession> allSessions = await context.ScheduleSessions.ToListAsync();
        List<ScheduleSession> matchingSessions = allSessions
            .Where(session => string.Equals(
                SessionTitleHelper.ExtractCoreSubjectTitle(session.Title),
                targetCoreTitle,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (ScheduleSession session in matchingSessions)
        {
            session.SubjectId = subjectId;
        }

        await context.SaveChangesAsync();
        return matchingSessions.Count;
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ScheduleSession? entity = await context.ScheduleSessions.FindAsync(id);
        if (entity is not null)
        {
            context.ScheduleSessions.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}