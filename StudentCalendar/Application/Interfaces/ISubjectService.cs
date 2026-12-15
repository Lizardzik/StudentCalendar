using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface ISubjectService
{
    Task<List<Subject>> GetAllAsync();
    Task<Subject?> GetDetailsByIdAsync(int id);
    Task AddAsync(Subject subject);
    Task DeleteAsync(int id);
}