using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface IExamService
{
    Task<List<ExamItem>> GetAllAsync();
    Task AddAsync(ExamItem exam);
    Task UpdateGradeAsync(int id, string? grade);
    Task DeleteAsync(int id);
}