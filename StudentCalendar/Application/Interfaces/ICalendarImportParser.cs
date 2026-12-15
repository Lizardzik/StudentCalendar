using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface ICalendarImportParser
{
    Task<List<ScheduleSession>> ParseAsync(
        Stream fileStream,
        int? defaultSubjectId,
        IEnumerable<Subject> existingSubjects);
}