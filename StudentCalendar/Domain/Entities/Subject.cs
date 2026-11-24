using System.ComponentModel.DataAnnotations;

namespace StudentCalendar.Domain.Entities;

public class Subject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa przedmiotu jest wymagana.")]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Lecturer { get; set; } = string.Empty;

    [Required]
    [MaxLength(7)]
    public string ColorHex { get; set; } = "#2563eb";

    public ICollection<ScheduleSession> Sessions { get; set; } = new List<ScheduleSession>();
    public ICollection<ProjectTask> Projects { get; set; } = new List<ProjectTask>();
    public ICollection<ExamItem> Exams { get; set; } = new List<ExamItem>();
    public ICollection<StudyNoteFile> Notes { get; set; } = new List<StudyNoteFile>();
}