using System.ComponentModel.DataAnnotations;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Domain.Entities;

public class ScheduleSession
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tytu³ zajêæ jest wymagany.")]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    public SessionType Type { get; set; } = SessionType.Lecture;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    [MaxLength(120)]
    public string Location { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
}