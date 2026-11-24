using System.ComponentModel.DataAnnotations;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Domain.Entities;

public class ExamItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa zaliczenia jest wymagana.")]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    public ExamType Type { get; set; } = ExamType.Colloquium;

    public DateTime ExamDate { get; set; } = DateTime.Today.AddDays(14);

    [MaxLength(100)]
    public string Room { get; set; } = string.Empty;

    [MaxLength(1500)]
    public string Scope { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Grade { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz przedmiot.")]
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
}