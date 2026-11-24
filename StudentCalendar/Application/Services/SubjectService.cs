using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public SubjectService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<Subject>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.Subjects
            .AsNoTracking()
            .OrderBy(subject => subject.Name)
            .ToListAsync();
    }

    public async Task AddAsync(Subject subject)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.Subjects.Add(subject);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        Subject? entity = await context.Subjects.FindAsync(id);
        if (entity is not null)
        {
            context.Subjects.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}