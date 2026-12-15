using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Helpers;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;
    private readonly ITaskbarNotificationService taskbarNotificationService;

    public ProjectService(
        IDbContextFactory<AppDbContext> contextFactory,
        ITaskbarNotificationService taskbarNotificationService)
    {
        this.contextFactory = contextFactory;
        this.taskbarNotificationService = taskbarNotificationService;
    }

    public async Task<List<ProjectTask>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        List<ProjectTask> projects = await context.ProjectTasks
            .Include(project => project.Subject)
            .AsNoTracking()
            .ToListAsync();

        return projects
            .OrderBy(project => PolishLabelMapper.IsProjectOpen(project.Status) ? 0 : 1)
            .ThenBy(project => project.Status)
            .ThenBy(project => project.DueDate)
            .ToList();
    }

    public async Task AddAsync(ProjectTask project)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.ProjectTasks.Add(project);
        await context.SaveChangesAsync();
        await taskbarNotificationService.RefreshAsync();
    }

    public async Task UpdateStatusAsync(int id, ProjectStatus status)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        ProjectTask? entity = await context.ProjectTasks.FindAsync(id);
        if (entity is not null)
        {
            entity.Status = status;
            await context.SaveChangesAsync();
            await taskbarNotificationService.RefreshAsync();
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
            await taskbarNotificationService.RefreshAsync();
        }
    }
}