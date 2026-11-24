using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Application.Interfaces;

public interface IProjectService
{
    Task<List<ProjectTask>> GetAllAsync();
    Task AddAsync(ProjectTask project);
    Task UpdateStatusAsync(int id, ProjectStatus status);
    Task DeleteAsync(int id);
}