namespace StudentCalendar.Application.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream fileStream, string originalFileName, CancellationToken cancellationToken = default);
    void DeleteFile(string storedFileName);
    string GetPublicUrl(string storedFileName);
    Task<string?> ReadTextPreviewAsync(string storedFileName, int maxCharacters = 40000);
}