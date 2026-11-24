using System.ComponentModel.DataAnnotations;

namespace StudentCalendar.Domain.Entities;

public class StudyNoteFile
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tytu³ notatki jest wymagany.")]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(260)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(260)]
    public string StoredFileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz przedmiot.")]
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
}