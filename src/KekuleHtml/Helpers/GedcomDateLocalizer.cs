// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Globalization;
using System.Text.RegularExpressions;

namespace KekuleHtml;

/// <summary>
/// Turns the text of a GEDCOM date value into a readable form in the current culture, e.g. <c>BEF 15 JUN 1900</c> into "vor 15.06.1900".
/// </summary>
/// <remarks>
/// <para>
/// Works on the text of the date, not on the parsed <see cref="GeneGenie.Gedcom.GedcomDate"/>: GeneGenie fills missing or unrecognized components
/// with 1 and mis-splits several forms, so the parse result could claim a precision the source never had.
/// </para>
/// <para>
/// It is all or nothing. A value is only translated when every part of it is understood, otherwise <see cref="TryLocalize"/> returns
/// <see langword="null"/> and the caller keeps the text as written. Nothing is guessed.
/// </para>
/// <para>
/// The words of the qualifiers (<c>ABT</c>, <c>BEF</c>, <c>BET … AND …</c>, …) come from the resources and follow <see cref="CultureInfo.CurrentUICulture"/>.
/// The date parts are written in the order of the source, in every language. Day, month and year are formatted in <see cref="CultureInfo.CurrentCulture"/>.
/// What is understood as input is independent of both, see <see cref="DateMonthVocabulary"/>. In the input the qualifier always comes first and a
/// numeric date always starts with the day (<c>15.06.1900</c>, <c>06.1900</c>).
/// </para>
/// </remarks>
internal static class GedcomDateLocalizer
{
    #region Variables

    /// <summary>
    /// The options of all patterns: GEDCOM keywords and month names may come in any case.
    /// </summary>
    private const RegexOptions REGEX_OPTIONS = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    /// <summary>
    /// A qualifier in front of one date, or two dates joined by a keyword, and the resource that supplies its words.
    /// </summary>
    private sealed record QualifierRule(Regex Pattern, Func<string> Template);

    /// <summary>
    /// The order matters: the forms with two dates (<c>BET … AND …</c>, <c>FROM … TO …</c>) must come before the ones with a single date,
    /// or <c>FROM x TO y</c> would already be taken for <c>FROM x</c>.
    /// </summary>
    private static readonly QualifierRule[] _QualifierRules =
    [
        Rule(@"BET\s+(?<first>.+?)\s+AND\s+(?<second>.+)", () => Resources.GedcomQualifierBetween),
        Rule(@"FROM\s+(?<first>.+?)\s+TO\s+(?<second>.+)", () => Resources.GedcomQualifierFromTo),
        Rule(@"FROM\s+(?<first>.+)", () => Resources.GedcomQualifierFrom),
        Rule(@"TO\s+(?<first>.+)", () => Resources.GedcomQualifierTo),
        Rule(@"BEF\s+(?<first>.+)", () => Resources.GedcomQualifierBefore),
        Rule(@"AFT\s+(?<first>.+)", () => Resources.GedcomQualifierAfter),
        Rule(@"ABT\s+(?<first>.+)", () => Resources.GedcomQualifierAbout),
        Rule(@"CAL\s+(?<first>.+)", () => Resources.GedcomQualifierCalculated),
        Rule(@"EST\s+(?<first>.+)", () => Resources.GedcomQualifierEstimated),
    ];

    /// <summary>
    /// One date without qualifier, in one of these forms (the group names tell the parts apart):
    /// day month year (<c>15 JUN 1900</c>, with an optional dot after the day and after an abbreviated month), month year,
    /// numeric day.month.year, numeric month.year, year.
    /// </summary>
    private static readonly Regex _DateRegex = new(
        "^(?:" +
        @"(?<day>\d{1,2})\.?\s+(?<month>" + DateMonthVocabulary.CombinedPattern + @")\.?\s+(?<year>\d{3,4})" +
        "|(?<month>" + DateMonthVocabulary.CombinedPattern + @")\.?\s+(?<year>\d{3,4})" +
        @"|(?<day>\d{1,2})\.(?<monthNumber>\d{1,2})\.(?<year>\d{3,4})" +
        @"|(?<monthNumber>\d{1,2})\.(?<year>\d{3,4})" +
        @"|(?<year>\d{3,4})" +
        @")\z",
        REGEX_OPTIONS);

    #endregion

    #region Methods

    /// <summary>
    /// Translates <paramref name="dateString"/>, the text of a date value as written in the source and without a calendar,
    /// or returns <see langword="null"/> when any part of it is not understood.
    /// </summary>
    public static string? TryLocalize(string? dateString)
    {
        if (string.IsNullOrWhiteSpace(dateString))
            return null;

        var text = dateString.Trim();

        foreach (var rule in _QualifierRules)
        {
            var match = rule.Pattern.Match(text);
            if (!match.Success)
                continue;

            var first = TryFormatDate(match.Groups["first"].Value);
            if (first == null)
                return null;

            if (!match.Groups["second"].Success)
                return string.Format(CultureInfo.CurrentCulture, rule.Template(), first);

            var second = TryFormatDate(match.Groups["second"].Value);
            return second == null ? null : string.Format(CultureInfo.CurrentCulture, rule.Template(), first, second);
        }

        return TryFormatDate(text);
    }

    /// <summary>
    /// The date in <paramref name="dateString"/> as a number to sort by, year, month and day like 19000615, with
    /// <paramref name="unknownPart"/> for a month or day it does not have. A range or a qualified date counts with its first date.
    /// <see langword="null"/> when the text is not understood.
    /// </summary>
    public static int? GetSortKey(string? dateString, int unknownPart)
    {
        if (string.IsNullOrWhiteSpace(dateString))
            return null;

        var text = dateString.Trim();

        // "ABT 1900" or "BET 1900 AND 1910" count with the date behind the first keyword
        var qualified = _QualifierRules.Select(rule => rule.Pattern.Match(text)).FirstOrDefault(match => match.Success);
        var date = _DateRegex.Match(qualified?.Groups["first"].Value ?? text);

        if (!date.Success)
            return null;

        var year = int.Parse(date.Groups["year"].Value, CultureInfo.InvariantCulture);
        var month = unknownPart;

        // the month is written as a name, like "MAY", or as a number
        if (date.Groups["month"].Success)
            DateMonthVocabulary.TryGetMonth(date.Groups["month"].Value, out month);
        else if (date.Groups["monthNumber"].Success)
            month = int.Parse(date.Groups["monthNumber"].Value, CultureInfo.InvariantCulture);

        var day = date.Groups["day"].Success ? int.Parse(date.Groups["day"].Value, CultureInfo.InvariantCulture) : unknownPart;

        // two digits each for month and day, so the numbers sort like the dates
        return (year * 10000) + (month * 100) + day;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Formats the single date <paramref name="text"/> in the precision it was written in: a full date in the short date format of the culture,
    /// a month with year as "Juni 1900", a year as it is. Returns <see langword="null"/> for anything that is not a valid date.
    /// </summary>
    private static string? TryFormatDate(string text)
    {
        var match = _DateRegex.Match(text);
        if (!match.Success)
            return null;

        var year = int.Parse(match.Groups["year"].Value, CultureInfo.InvariantCulture);
        if (year < 1)
            return null;

        int month;
        if (match.Groups["month"].Success)
            DateMonthVocabulary.TryGetMonth(match.Groups["month"].Value, out month);
        else if (match.Groups["monthNumber"].Success)
            month = int.Parse(match.Groups["monthNumber"].Value, CultureInfo.InvariantCulture);
        else
            return year.ToString(CultureInfo.InvariantCulture);

        if (month is < 1 or > 12)
            return null;

        if (!match.Groups["day"].Success)
            return new DateTime(year, month, 1).ToString("Y", CultureInfo.CurrentCulture);

        var day = int.Parse(match.Groups["day"].Value, CultureInfo.InvariantCulture);
        if (day < 1 || day > DateTime.DaysInMonth(year, month))
            return null;

        return new DateTime(year, month, day).ToString("d", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Creates a rule for a text that matches <paramref name="pattern"/> from start to end. <paramref name="template"/> supplies the translated words
    /// and is read on every use, so a changed culture is respected.
    /// </summary>
    private static QualifierRule Rule(string pattern, Func<string> template) => new(new Regex("^" + pattern + @"\z", REGEX_OPTIONS), template);

    #endregion
}
