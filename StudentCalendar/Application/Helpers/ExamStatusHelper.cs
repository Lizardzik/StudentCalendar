using System.Globalization;
using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Helpers;

public enum ExamEvaluationState
{
    Scheduled,
    AwaitingGrade,
    Passed,
    Failed
}

public static class ExamStatusHelper
{
    private static readonly HashSet<string> FailingGradeTokens = new(StringComparer.OrdinalIgnoreCase)
    {
        "2",
        "2.0",
        "2,0",
        "1",
        "0",
        "nzal",
        "niezal",
        "niezaliczony",
        "ndst",
        "niedostateczny"
    };

    public static bool CanAssignGrade(DateTime examDate)
    {
        return examDate.Date <= DateTime.Today;
    }

    public static ExamEvaluationState GetEvaluationState(ExamItem exam)
    {
        if (exam.ExamDate.Date > DateTime.Today)
        {
            return ExamEvaluationState.Scheduled;
        }

        if (string.IsNullOrWhiteSpace(exam.Grade))
        {
            return ExamEvaluationState.AwaitingGrade;
        }

        return IsFailingGrade(exam.Grade)
            ? ExamEvaluationState.Failed
            : ExamEvaluationState.Passed;
    }

    public static bool IsFailingGrade(string? grade)
    {
        if (string.IsNullOrWhiteSpace(grade))
        {
            return false;
        }

        string normalized = grade.Trim();
        if (FailingGradeTokens.Contains(normalized))
        {
            return true;
        }

        string numericCandidate = normalized.Replace(',', '.');
        if (double.TryParse(numericCandidate, NumberStyles.Float, CultureInfo.InvariantCulture, out double numericGrade))
        {
            return numericGrade < 3.0;
        }

        return false;
    }

    public static string GetStatusLabel(ExamItem exam)
    {
        return GetEvaluationState(exam) switch
        {
            ExamEvaluationState.Scheduled => "Zaplanowane",
            ExamEvaluationState.AwaitingGrade => "Oczekuje na ocenę",
            ExamEvaluationState.Passed => "Zaliczony",
            ExamEvaluationState.Failed => "Do poprawy",
            _ => "Zaplanowane"
        };
    }

    public static string GetStatusCssClass(ExamItem exam)
    {
        return GetEvaluationState(exam) switch
        {
            ExamEvaluationState.Scheduled => "status-neutral",
            ExamEvaluationState.AwaitingGrade => "status-warning",
            ExamEvaluationState.Passed => "status-success",
            ExamEvaluationState.Failed => "status-danger",
            _ => "status-neutral"
        };
    }

    public static int GetSortPriority(ExamItem exam)
    {
        return GetEvaluationState(exam) switch
        {
            ExamEvaluationState.Scheduled => 0,
            ExamEvaluationState.AwaitingGrade => 1,
            ExamEvaluationState.Failed => 2,
            ExamEvaluationState.Passed => 3,
            _ => 0
        };
    }
}