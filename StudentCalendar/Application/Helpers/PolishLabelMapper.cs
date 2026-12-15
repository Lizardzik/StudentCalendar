using System.Globalization;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Application.Helpers;

public static class PolishLabelMapper
{
    private static readonly CultureInfo PolishCulture = new("pl-PL");

    public static string GetSessionTypeName(SessionType type)
    {
        return type switch
        {
            SessionType.Lecture => "Wyk³ad",
            SessionType.Exercise => "Æwiczenia",
            SessionType.Laboratory => "Laboratorium",
            SessionType.Project => "Projekt",
            SessionType.Seminar => "Seminarium",
            _ => "Inne"
        };
    }

    public static string GetExamTypeName(ExamType type)
    {
        return type switch
        {
            ExamType.Colloquium => "Kolokwium",
            ExamType.Exam => "Egzamin",
            ExamType.Retake => "Poprawka",
            _ => "Zaliczenie"
        };
    }

    public static string GetProjectStatusName(ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Todo => "Do zrobienia",
            ProjectStatus.InProgress => "W trakcie",
            ProjectStatus.Completed => "Oddany",
            ProjectStatus.NotDone => "Niezrobiony",
            ProjectStatus.Failed => "Niezdany",
            _ => "Nieznany"
        };
    }

    public static bool IsProjectOpen(ProjectStatus status)
    {
        return status == ProjectStatus.Todo || status == ProjectStatus.InProgress;
    }

    public static string GetProjectDeadlineLabel(DateTime dueDate, ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Completed => "Oddany",
            ProjectStatus.NotDone => "Niezrobiony",
            ProjectStatus.Failed => "Niezdany",
            _ => GetCountdownLabel(dueDate)
        };
    }

    public static string GetProjectDeadlineCssClass(DateTime dueDate, ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Completed => "status-success",
            ProjectStatus.NotDone => "urgent",
            ProjectStatus.Failed => "urgent",
            _ => dueDate.Date < DateTime.Today ? "urgent" : string.Empty
        };
    }

    public static string GetCountdownLabel(DateTime targetDate)
    {
        int daysDifference = (targetDate.Date - DateTime.Today).Days;

        if (daysDifference < 0)
        {
            return "Po terminie";
        }

        if (daysDifference == 0)
        {
            return "Dzisiaj";
        }

        if (daysDifference == 1)
        {
            return "Jutro";
        }

        return $"Za {daysDifference} dni";
    }

    public static string GetPolishMonthYear(DateTime date)
    {
        string raw = date.ToString("MMMM yyyy", PolishCulture);
        return char.ToUpper(raw[0], PolishCulture) + raw[1..];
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