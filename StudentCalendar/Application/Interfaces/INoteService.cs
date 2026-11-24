using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Interfaces;

public interface INoteService
{
    Task<List<StudyNoteFile>> GetAllAsync();
    Task UploadAsync(string title, int subjectId, string originalFileName, string contentType, long fileSizeBytes, Stream contentStream);
    Task DeleteAsync(int id);
}