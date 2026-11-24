using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Infrastructure.Persistence;

namespace StudentCalendar.Application.Services;

public class NoteService : INoteService
{
    private readonly IDbContextFactory<AppDbContext> contextFactory;
    private readonly IFileStorageService fileStorageService;

    public NoteService(IDbContextFactory<AppDbContext> contextFactory, IFileStorageService fileStorageService)
    {
        this.contextFactory = contextFactory;
        this.fileStorageService = fileStorageService;
    }

    public async Task<List<StudyNoteFile>> GetAllAsync()
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        return await context.StudyNoteFiles
            .Include(note => note.Subject)
            .AsNoTracking()
            .OrderByDescending(note => note.UploadedAt)
            .ToListAsync();
    }

    public async Task UploadAsync(string title, int subjectId, string originalFileName, string contentType, long fileSizeBytes, Stream contentStream)
    {
        string storedFileName = await fileStorageService.SaveFileAsync(contentStream, originalFileName);

        StudyNoteFile note = new()
        {
            Title = title.Trim(),
            SubjectId = subjectId,
            OriginalFileName = originalFileName,
            StoredFileName = storedFileName,
            ContentType = contentType,
            FileSizeBytes = fileSizeBytes,
            UploadedAt = DateTime.Now
        };

        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        context.StudyNoteFiles.Add(note);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using AppDbContext context = await contextFactory.CreateDbContextAsync();
        StudyNoteFile? entity = await context.StudyNoteFiles.FindAsync(id);
        if (entity is not null)
        {
            fileStorageService.DeleteFile(entity.StoredFileName);
            context.StudyNoteFiles.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}