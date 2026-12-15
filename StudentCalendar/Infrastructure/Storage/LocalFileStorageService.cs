using System.Text;
using StudentCalendar.Application.Interfaces;

namespace StudentCalendar.Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string uploadsFolderPath;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        string webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
            ? Path.Combine(AppContext.BaseDirectory, "wwwroot")
            : environment.WebRootPath;

        uploadsFolderPath = Path.Combine(webRoot, "uploads");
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

        string safeName = Path.GetFileName(storedFileName);
        string filePath = Path.Combine(uploadsFolderPath, safeName);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public string GetPublicUrl(string storedFileName)
    {
        string safeName = Path.GetFileName(storedFileName);
        return $"/uploads/{safeName}";
    }

    public async Task<string?> ReadTextPreviewAsync(string storedFileName, int maxCharacters = 40000)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            return null;
        }

        string safeName = Path.GetFileName(storedFileName);
        string filePath = Path.Combine(uploadsFolderPath, safeName);
        if (!File.Exists(filePath))
        {
            return null;
        }

        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using StreamReader reader = new(fileStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        char[] buffer = new char[maxCharacters];
        int readCount = await reader.ReadBlockAsync(buffer, 0, maxCharacters);
        string content = new(buffer, 0, readCount);

        if (!reader.EndOfStream)
        {
            content += "\n\n... (podgl¹d zosta³ skrócony do pierwszych 40 000 znaków)";
        }

        return content;
    }
}