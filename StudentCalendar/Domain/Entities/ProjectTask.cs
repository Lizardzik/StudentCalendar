using System.ComponentModel.DataAnnotations;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Domain.Entities;

public class ProjectTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa projektu jest wymagana.")]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);

    public ProjectStatus Status { get; set; } = ProjectStatus.Todo;

    [Range(1, int.MaxValue, ErrorMessage = "Wybierz przedmiot.")]
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
}