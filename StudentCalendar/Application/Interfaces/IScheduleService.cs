using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface IScheduleService
{
    Task<List<ScheduleSession>> GetAllAsync();
    Task<List<ScheduleSession>> GetByRangeAsync(DateTime start, DateTime end);
    Task AddAsync(ScheduleSession session);
    Task AddRangeAsync(IEnumerable<ScheduleSession> sessions);
    Task DeleteAsync(int id);
}