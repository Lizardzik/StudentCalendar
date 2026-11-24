using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;

    public ProjectService(IDbContextFactory<AppDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<ProjectTask>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.ProjectTasks
            .Include(project => project.Subject)
            .AsNoTracking()
            .OrderBy(project => project.Status)
            .ThenBy(project => project.DueDate)
            .ToListAsync();
    }

    public async Task AddAsync(ProjectTask project)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ProjectTasks.Add(project);
        await context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, ProjectStatus status)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ProjectTask? entity = await context.ProjectTasks.FindAsync(id);
        if (entity is not null)
        {
            entity.Status = status;
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ProjectTask? entity = await context.ProjectTasks.FindAsync(id);
        if (entity is not null)
        {
            context.ProjectTasks.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}