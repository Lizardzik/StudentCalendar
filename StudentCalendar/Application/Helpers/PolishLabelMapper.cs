using System.Globalization;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Application.Helpers;

public static class PolishLabelMapper
{
    private static readonly CultureInfo PolishCulture = new("pl-PL");

    public static string GetSessionTypeName(SessionType type) => type switch
    {
        SessionType.Lecture => "Wyk³ad",
        SessionType.Exercise => "Æwiczenia",
        SessionType.Laboratory => "Laboratorium",
        SessionType.Project => "Projekt",
        SessionType.Seminar => "Seminarium",
        _ => "Zajêcia"
    };

    public static string GetProjectStatusName(ProjectStatus status) => status switch
    {
        ProjectStatus.Todo => "Do zrobienia",
        ProjectStatus.InProgress => "W trakcie",
        ProjectStatus.Completed => "Zakoñczony",
        _ => "Nieznany"
    };

    public static string GetExamTypeName(ExamType type) => type switch
    {
        ExamType.Colloquium => "Kolokwium",
        ExamType.Exam => "Egzamin",
        ExamType.Retake => "Poprawka",
        _ => "Zaliczenie"
    };

    public static string GetCountdownLabel(DateTime targetDate)
    {
        int days = (targetDate.Date - DateTime.Today).Days;

        if (days < 0)
        {
            return "Termin min¹³";
        }

        if (days == 0)
        {
            return "Dzisiaj";
        }

        if (days == 1)
        {
            return "Jutro";
        }

        return $"Za {days} dni";
    }

    public static string GetPolishMonthYear(DateTime date)
    {
        string formatted = date.ToString("MMMM yyyy", PolishCulture);
        return char.ToUpper(formatted[0], PolishCulture) + formatted[1..];
    }

    public static string FormatFileSize(long bytes)
    {
        if (bytes < 1024)
        {
            return $"{bytes} B";
        }

        double kilobytes = bytes / 1024.0;
        if (kilobytes < 1024)
        {
            return $"{kilobytes:F1} KB";
        }

        double megabytes = kilobytes / 1024.0;
        return $"{megabytes:F2} MB";
    }
}