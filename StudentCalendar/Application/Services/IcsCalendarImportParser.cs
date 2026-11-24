using System.Globalization;
using System.Text;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Domain.Entities;
using StudentCalendar.Domain.Enums;

namespace StudentCalendar.Application.Services;

public class IcsCalendarImportParser : ICalendarImportParser
{
    public async Task<List<ScheduleSession>> ParseAsync(Stream fileStream, int? defaultSubjectId)
    {
        using StreamReader reader = new(fileStream, Encoding.UTF8);
        string rawContent = await reader.ReadToEndAsync();
        List<string> unfoldedLines = UnfoldLines(rawContent);

        List<ScheduleSession> sessions = new();
        ScheduleSession? currentSession = null;

        foreach (string line in unfoldedLines)
        {
            if (line.Equals("BEGIN:VEVENT", StringComparison.OrdinalIgnoreCase))
            {
                currentSession = new ScheduleSession
                {
                    SubjectId = defaultSubjectId,
                    Type = SessionType.Lecture
                };
                continue;
            }

            if (line.Equals("END:VEVENT", StringComparison.OrdinalIgnoreCase))
            {
                if (currentSession is not null && !string.IsNullOrWhiteSpace(currentSession.Title) && currentSession.StartTime != default)
                {
                    if (currentSession.EndTime == default || currentSession.EndTime < currentSession.StartTime)
                    {
                        currentSession.EndTime = currentSession.StartTime.AddMinutes(90);
                    }

                    sessions.Add(currentSession);
                }

                currentSession = null;
                continue;
            }

            if (currentSession is null)
            {
                continue;
            }

            int colonIndex = line.IndexOf(':');
            if (colonIndex <= 0)
            {
                continue;
            }

            string propertyPart = line[..colonIndex];
            string valuePart = UnescapeIcsText(line[(colonIndex + 1)..]);
            string propertyName = propertyPart.Split(';')[0].ToUpperInvariant();

            switch (propertyName)
            {
                case "SUMMARY":
                    currentSession.Title = Truncate(valuePart, 160);
                    currentSession.Type = InferSessionType(valuePart);
                    break;
                case "DTSTART":
                    if (TryParseIcsDateTime(valuePart, out DateTime start))
                    {
                        currentSession.StartTime = start;
                    }
                    break;
                case "DTEND":
                    if (TryParseIcsDateTime(valuePart, out DateTime end))
                    {
                        currentSession.EndTime = end;
                    }
                    break;
                case "LOCATION":
                    currentSession.Location = Truncate(valuePart, 120);
                    break;
                case "DESCRIPTION":
                    currentSession.Description = Truncate(valuePart, 500);
                    break;
            }
        }

        return sessions;
    }

    private static List<string> UnfoldLines(string content)
    {
        string normalized = content.Replace("\r\n", "\n");
        string[] rawLines = normalized.Split('\n');
        List<string> result = new();

        foreach (string rawLine in rawLines)
        {
            if ((rawLine.StartsWith(' ') || rawLine.StartsWith('\t')) && result.Count > 0)
            {
                result[^1] += rawLine[1..];
            }
            else if (!string.IsNullOrWhiteSpace(rawLine))
            {
                result.Add(rawLine.TrimEnd());
            }
        }

        return result;
    }

    private static bool TryParseIcsDateTime(string value, out DateTime result)
    {
        string cleaned = value.Trim();

        if (cleaned.EndsWith('Z'))
        {
            if (DateTime.TryParseExact(cleaned, "yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out DateTime utcDate))
            {
                result = utcDate.ToLocalTime();
                return true;
            }
        }

        string[] formats =
        {
            "yyyyMMdd'T'HHmmss",
            "yyyyMMdd"
        };

        return DateTime.TryParseExact(cleaned, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result);
    }

    private static SessionType InferSessionType(string summary)
    {
        string lower = summary.ToLowerInvariant();
        if (lower.Contains("lab"))
        {
            return SessionType.Laboratory;
        }

        if (lower.Contains("æw") || lower.Contains("cwiczenia"))
        {
            return SessionType.Exercise;
        }

        if (lower.Contains("proj"))
        {
            return SessionType.Project;
        }

        if (lower.Contains("sem"))
        {
            return SessionType.Seminar;
        }

        return SessionType.Lecture;
    }

    private static string UnescapeIcsText(string text)
    {
        return text
            .Replace("\\n", " ")
            .Replace("\\N", " ")
            .Replace("\\,", ",")
            .Replace("\\;", ";")
            .Replace("\\\\", "\\")
            .Trim();
    }

    private static string Truncate(string value, int maxLength)
    {
        return value.Length <= maxLength ? value : value[..maxLength];
    }
}