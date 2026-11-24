using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface ISubjectService
{
    Task<List<Subject>> GetAllAsync();
    Task AddAsync(Subject subject);
    Task DeleteAsync(int id);
}