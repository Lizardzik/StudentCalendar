using StudentCalendar.Application.Interfaces;

namespace StudentCalendar.Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string uploadsFolderPath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        uploadsFolderPath = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolderPath);
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string originalFileName, CancellationToken cancellationToken = default)
    {
        string extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        string storedFileName = $"{Guid.NewGuid():N}{extension}";
        string destinationPath = Path.Combine(uploadsFolderPath, storedFileName);

        await using FileStream destinationStream = new(destinationPath, FileMode.Create);
        await fileStream.CopyToAsync(destinationStream, cancellationToken);

        return storedFileName;
    }

    public void DeleteFile(string storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            return;
        }

        string filePath = Path.Combine(uploadsFolderPath, storedFileName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public string GetPublicUrl(string storedFileName)
    {
        return $"/uploads/{storedFileName}";
    }
}