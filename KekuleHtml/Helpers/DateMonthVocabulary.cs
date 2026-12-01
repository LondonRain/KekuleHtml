// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text.RegularExpressions;

namespace KekuleHtml.Helpers;

/// <summary>
/// The month names of one input language, as they may be written in a GEDCOM date.
/// </summary>
/// <remarks>
/// This is the language of the <i>input</i>, independent of the language the report is shown in: a German month name is understood in an
/// English report as well. To understand another input language, declare its vocabulary below and add it to <see cref="All"/>.
/// Nothing else has to change. A spelling must never mean different months in two vocabularies, this is checked when the type is initialized.
/// </remarks>
internal sealed class DateMonthVocabulary
{
    /// <summary>
    /// The English month tags of the GEDCOM standard plus the long names, as GeneGenie understands them.
    /// </summary>
    public static readonly DateMonthVocabulary English = new("English",
    [
        ["JAN", "JANUARY"],
        ["FEB", "FEBRUARY"],
        ["MAR", "MARCH"],
        ["APR", "APRIL"],
        ["MAY"],
        ["JUN", "JUNE"],
        ["JUL", "JULY"],
        ["AUG", "AUGUST"],
        ["SEP", "SEPT", "SEPTEMBER"],
        ["OCT", "OCTOBER"],
        ["NOV", "NOVEMBER"],
        ["DEC", "DECEMBER"],
    ]);

    /// <summary>
    /// German month names and their usual abbreviations. Not part of the GEDCOM standard, but common in files written by hand.
    /// </summary>
    public static readonly DateMonthVocabulary German = new("German",
    [
        ["Januar", "Jan"],
        ["Februar", "Feb"],
        ["März", "Maerz", "Mär", "Mrz"],
        ["April", "Apr"],
        ["Mai"],
        ["Juni", "Jun"],
        ["Juli", "Jul"],
        ["August", "Aug"],
        ["September", "Sept", "Sep"],
        ["Oktober", "Okt"],
        ["November", "Nov"],
        ["Dezember", "Dez"],
    ]);

    /// <summary>
    /// All input languages the date localizer understands.
    /// </summary>
    public static IReadOnlyList<DateMonthVocabulary> All { get; } = [English, German];

    /// <summary>
    /// A regular expression alternation of every spelling of <see cref="All"/>, longest first.
    /// </summary>
    public static readonly string CombinedPattern = BuildPattern(All);

    private static readonly Dictionary<string, int> _MonthBySpelling = BuildLookup();

    /// <summary>
    /// Spellings per month, index 0 is January.
    /// </summary>
    private readonly string[][] _Spellings;

    private DateMonthVocabulary(string name, string[][] spellingsPerMonth)
    {
        if (spellingsPerMonth.Length != 12 || spellingsPerMonth.Any(spellings => spellings.Length == 0))
            throw new ArgumentException("A vocabulary needs at least one spelling for each of the 12 months.", nameof(spellingsPerMonth));

        Name = name;
        _Spellings = spellingsPerMonth;
    }

    public string Name { get; }

    /// <summary>
    /// Every spelling together with the month (1 = January) it stands for.
    /// </summary>
    public IEnumerable<(string Spelling, int Month)> Entries =>
        _Spellings.SelectMany((spellings, index) => spellings.Select(spelling => (Spelling: spelling, Month: index + 1)));

    /// <summary>
    /// A regular expression alternation of the spellings of this vocabulary only, longest first.
    /// </summary>
    public string Pattern => BuildPattern([this]);

    /// <summary>
    /// Looks up the month (1 = January) a spelling stands for in any registered vocabulary, ignoring case.
    /// </summary>
    public static bool TryGetMonth(string spelling, out int month) => _MonthBySpelling.TryGetValue(spelling, out month);

    private static string BuildPattern(IEnumerable<DateMonthVocabulary> vocabularies) =>
        string.Join("|", vocabularies.SelectMany(vocabulary => vocabulary.Entries)
                                     .Select(entry => entry.Spelling)
                                     .Distinct(StringComparer.OrdinalIgnoreCase)
                                     .OrderByDescending(spelling => spelling.Length)
                                     .ThenBy(spelling => spelling, StringComparer.Ordinal)
                                     .Select(Regex.Escape));

    private static Dictionary<string, int> BuildLookup()
    {
        var lookup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var vocabulary in All)
        {
            foreach (var (spelling, month) in vocabulary.Entries)
            {
                if (lookup.TryGetValue(spelling, out var existing) && existing != month)
                    throw new InvalidOperationException($"\"{spelling}\" means month {existing} in one vocabulary and month {month} in the {vocabulary.Name} one.");

                lookup[spelling] = month;
            }
        }

        return lookup;
    }
}
