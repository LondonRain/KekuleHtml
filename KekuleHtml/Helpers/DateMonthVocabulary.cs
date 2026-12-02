// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text.RegularExpressions;

namespace KekuleHtml;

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
    #region Vocabularies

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
    /// The GEDCOM tags of the Hebrew months: Tishrei, Cheshvan, Kislev, Tevet, Shevat, Adar I, Adar II, Nisan, Iyar, Sivan, Tammuz, Av, Elul.
    /// Deliberately no vocabulary and not part of <see cref="All"/>: these are not the 12 Gregorian months, and GeneGenie converts such dates itself.
    /// Only the step that formats exact dates has to recognize the tags.
    /// </summary>
    public const string HebrewMonthPattern = "TSH|CSH|KSL|TVT|SHV|ADR|ADS|NSN|IYR|SVN|TMZ|AAV|ELL";

    /// <summary>
    /// All input languages the date localizer understands.
    /// </summary>
    public static IReadOnlyList<DateMonthVocabulary> All { get; } = [English, German];

    /// <summary>
    /// A regular expression alternation of every spelling of <see cref="All"/>, longest first.
    /// </summary>
    public static readonly string CombinedPattern = BuildPattern(All);

    #endregion

    #region Variables

    /// <summary>
    /// The month (1 = January) of every spelling of all vocabularies, ignoring case.
    /// </summary>
    private static readonly Dictionary<string, int> _MonthBySpelling = BuildLookup();

    /// <summary>
    /// Spellings per month, index 0 is January.
    /// </summary>
    private readonly string[][] _Spellings;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the vocabulary called <paramref name="name"/> from <paramref name="spellingsPerMonth"/>: the accepted spellings of each month, January first.
    /// Every one of the 12 months needs at least one spelling.
    /// </summary>
    private DateMonthVocabulary(string name, string[][] spellingsPerMonth)
    {
        if (spellingsPerMonth.Length != 12 || spellingsPerMonth.Any(spellings => spellings.Length == 0))
            throw new ArgumentException("A vocabulary needs at least one spelling for each of the 12 months.", nameof(spellingsPerMonth));

        Name = name;
        _Spellings = spellingsPerMonth;
    }

    #endregion

    #region Properties

    /// <summary>
    /// The name of the language, used in error messages.
    /// </summary>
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

    #endregion

    #region Methods

    /// <summary>
    /// Looks up the month (1 = January) <paramref name="spelling"/> stands for in any registered vocabulary, ignoring case.
    /// </summary>
    public static bool TryGetMonth(string spelling, out int month) => _MonthBySpelling.TryGetValue(spelling, out month);

    #endregion

    #region Helpers

    /// <summary>
    /// Joins every spelling of <paramref name="vocabularies"/> into a regular expression alternation, longest first, so a long name wins over its abbreviation.
    /// </summary>
    private static string BuildPattern(IEnumerable<DateMonthVocabulary> vocabularies) =>
        string.Join("|", vocabularies.SelectMany(vocabulary => vocabulary.Entries)
                                     .Select(entry => entry.Spelling)
                                     .Distinct(StringComparer.OrdinalIgnoreCase)
                                     .OrderByDescending(spelling => spelling.Length)
                                     .ThenBy(spelling => spelling, StringComparer.Ordinal)
                                     .Select(Regex.Escape));

    /// <summary>
    /// Maps every spelling of all vocabularies to its month, ignoring case. Throws when a spelling means different months in two vocabularies.
    /// </summary>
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

    #endregion
}
