namespace StudentCalendar.Application.Models;

public class SubjectExamCoverageItem
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string Lecturer { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#2563eb";
    public int ColloquiumCount { get; set; }
    public int ExamCount { get; set; }
    public int ProjectsCount { get; set; }
    public int SessionsCount { get; set; }
    public bool HasAnyAssessment => ColloquiumCount > 0 || ExamCount > 0;
}