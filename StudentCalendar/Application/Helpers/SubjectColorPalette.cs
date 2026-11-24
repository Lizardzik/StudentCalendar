using StudentCalendar.Domain.Entities;

namespace StudentCalendar.Application.Helpers;

public sealed record SubjectColorOption(string Hex, string Name);

public static class SubjectColorPalette
{
    public const string DefaultNeutralHex = "#64748b";

    public static IReadOnlyList<SubjectColorOption> All { get; } = new List<SubjectColorOption>
    {
        new("#2563eb", "Niebieski"),
        new("#0d9488", "Morski"),
        new("#16a34a", "Zielony"),
        new("#d97706", "Bursztynowy"),
        new("#dc2626", "Czerwony"),
        new("#7c3aed", "Fioletowy"),
        new("#db2777", "Malinowy"),
        new("#4f46e5", "Indygo"),
        new("#0284c7", "B³êkitny"),
        new("#65a30d", "Limonkowy"),
        new("#ea580c", "Pomarañczowy"),
        new("#9333ea", "Purpurowy"),
        new("#059669", "Szmaragdowy"),
        new("#e11d48", "Karmazynowy"),
        new("#0891b2", "Cyjan"),
        new("#854d0e", "Br¹zowy")
    };

    public static string GetNextAvailableHex(IEnumerable<string> usedHexColors)
    {
        HashSet<string> usedSet = new(usedHexColors, StringComparer.OrdinalIgnoreCase);

        foreach (SubjectColorOption option in All)
        {
            if (!usedSet.Contains(option.Hex))
            {
                return option.Hex;
            }
        }

        return All[0].Hex;
    }

    public static string ResolveColor(Subject? subject)
    {
        return string.IsNullOrWhiteSpace(subject?.ColorHex)
            ? DefaultNeutralHex
            : subject.ColorHex;
    }
}