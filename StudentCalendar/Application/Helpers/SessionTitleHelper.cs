using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Application.Helpers;

public static class SessionTitleHelper
{
    private static readonly string[] TypePrefixes =
    {
        "CWL - ",
        "CWA - ",
        "CWP - ",
        "ZW - ",
        "LAB - ",
        "ĆW - ",
        "CW - ",
        "PROJ - ",
        "SEM - ",
        "W - "
    };

    public static string ExtractCoreSubjectTitle(string sessionTitle)
    {
        string trimmed = sessionTitle.Trim();
        foreach (string prefix in TypePrefixes)
        {
            if (trimmed.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return trimmed[prefix.Length..].Trim();
            }
        }

        return trimmed;
    }

    public static SessionType InferSessionType(string summary)
    {
        string upper = summary.Trim().ToUpperInvariant();

        if (upper.StartsWith("CWL") || upper.Contains("LAB"))
        {
            return SessionType.Laboratory;
        }

        if (upper.StartsWith("CWA") || upper.StartsWith("ĆW") || upper.StartsWith("CW ") || upper.Contains("ĆWICZENIA"))
        {
            return SessionType.Exercise;
        }

        if (upper.StartsWith("CWP") || upper.StartsWith("PROJ"))
        {
            return SessionType.Project;
        }

        if (upper.StartsWith("SEM"))
        {
            return SessionType.Seminar;
        }

        return SessionType.Lecture;
    }

    public static int? MatchSubjectId(string sessionTitle, IEnumerable<Subject> subjects)
    {
        string coreTitle = ExtractCoreSubjectTitle(sessionTitle);

        Subject? exactMatch = subjects.FirstOrDefault(subject =>
            string.Equals(subject.Name.Trim(), coreTitle, StringComparison.OrdinalIgnoreCase));

        if (exactMatch is not null)
        {
            return exactMatch.Id;
        }

        Subject? partialMatch = subjects.FirstOrDefault(subject =>
            coreTitle.Contains(subject.Name.Trim(), StringComparison.OrdinalIgnoreCase) ||
            subject.Name.Trim().Contains(coreTitle, StringComparison.OrdinalIgnoreCase));

        return partialMatch?.Id;
    }
}