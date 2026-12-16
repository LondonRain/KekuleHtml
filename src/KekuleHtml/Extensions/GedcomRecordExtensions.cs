// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using GeneGenie.Gedcom.Enums;
using System.Text.RegularExpressions;

namespace KekuleHtml;

/// <summary>
/// Extension methods on different <see cref="GedcomRecord"/> objects.
/// </summary>
public static partial class GedcomRecordExtensions
{
    #region GedcomIndividualRecord

    /// <summary>
    /// The events GeneGenie has no property for, next to its own <see cref="GedcomIndividualRecord.Birth"/> and <see cref="GedcomIndividualRecord.Death"/>.
    /// </summary>
    /// <param name="person">The person whose events are looked up.</param>
    extension(GedcomIndividualRecord person)
    {
        /// <summary>
        /// The baptism, see <see cref="EventVocabulary.Baptism"/>. <see langword="null"/> if there is none.
        /// </summary>
        public GedcomIndividualEvent? Baptism => EventVocabulary.Baptism.Select(person.Events).FirstOrDefault();

        /// <summary>
        /// The burial, <see langword="null"/> if there is none.
        /// </summary>
        public GedcomIndividualEvent? Burial => EventVocabulary.Burial.Select(person.Events).FirstOrDefault();
    }

    /// <summary>
    /// The name of <paramref name="person"/> for display: "Surname, Given names" without commas and quotes in the given names,
    /// otherwise the full name without the surname slashes, or the localised "unknown" if there is no name at all.
    /// </summary>
    public static string GetFormattedName(this GedcomIndividualRecord person)
    {
        var name = person.GetName();

        if (name == null)
            return Resources.NameUnknown;

        var surname = name.Surname?.Trim();
        var given = name.Given?.Replace(",", string.Empty).Replace("\"", string.Empty).Replace("\'", string.Empty).Trim();

        if (!string.IsNullOrWhiteSpace(surname) &&
            !string.IsNullOrWhiteSpace(given))
        {
            return $"{surname}, {given}";
        }

        var raw = name.Name ?? string.Empty;

        return raw.Replace("/", string.Empty).Trim();
    }

    /// <summary>
    /// The year of birth of <paramref name="person"/>, else the year of the baptism.
    /// </summary>
    public static bool TryGetBirthYear(this GedcomIndividualRecord person, out int? year)
    {
        year = null;

        return person.Birth?.Date?.TryGetYear1(out year) == true
            || person.Baptism?.Date?.TryGetYear1(out year) == true;
    }

    /// <summary>
    /// The year of death of <paramref name="person"/>, else the year of the burial.
    /// </summary>
    public static bool TryGetDeathYear(this GedcomIndividualRecord person, out int? year)
    {
        year = null;

        return person.Death?.Date?.TryGetYear1(out year) == true
            || person.Burial?.Date?.TryGetYear1(out year) == true;
    }

    /// <summary>
    /// The dates of birth and death of <paramref name="person"/> for display, see <see cref="JoinBirthAndDeath"/>.
    /// Without a date of birth that of the baptism takes its place, without a date of death that of the burial. Empty if none is known.
    /// </summary>
    public static string GetFormattedDates(this GedcomIndividualRecord person)
    {
        var birth = FormatDate(person.Birth?.Date);
        var baptism = FormatDate(person.Baptism?.Date);
        var death = FormatDate(person.Death?.Date);
        var burial = FormatDate(person.Burial?.Date);

        var isBaptism = string.IsNullOrWhiteSpace(birth);
        var isBurial = string.IsNullOrWhiteSpace(death);

        return JoinBirthAndDeath(isBaptism ? baptism : birth, isBurial ? burial : death, isBaptism, isBurial);
    }

    /// <summary>
    /// The kinds of the events whose dates <see cref="GetFormattedDates"/> shows for <paramref name="person"/>.
    /// </summary>
    public static IReadOnlySet<PointOrigin> GetOriginsOfFormattedDates(this GedcomIndividualRecord person)
    {
        var origins = new HashSet<PointOrigin>();

        if (!string.IsNullOrWhiteSpace(FormatDate(person.Birth?.Date)))
            origins.Add(PointOrigin.Birth);
        else if (!string.IsNullOrWhiteSpace(FormatDate(person.Baptism?.Date)))
            origins.Add(PointOrigin.Baptism);

        if (!string.IsNullOrWhiteSpace(FormatDate(person.Death?.Date)))
            origins.Add(PointOrigin.Death);
        else if (!string.IsNullOrWhiteSpace(FormatDate(person.Burial?.Date)))
            origins.Add(PointOrigin.Burial);

        return origins;
    }

    /// <summary>
    /// Puts the formatted birth and death date together as "* birth – † death", with "~" for a date of baptism and a coffin for a date of burial.
    /// Either one may be missing.
    /// </summary>
    internal static string JoinBirthAndDeath(string? birth, string? death, bool isBaptism = false, bool isBurial = false)
    {
        var hasBirth = !string.IsNullOrWhiteSpace(birth);
        var hasDeath = !string.IsNullOrWhiteSpace(death);
        var birthSymbol = isBaptism ? KekuleConsts.Symbols.Baptism : KekuleConsts.Symbols.Birth;
        var deathSymbol = isBurial ? KekuleConsts.Symbols.Burial : KekuleConsts.Symbols.Death;

        if (hasBirth && hasDeath)
            return $"{birthSymbol}{KekuleConsts.Symbols.NoBreakSpace}{birth} – {deathSymbol}{KekuleConsts.Symbols.NoBreakSpace}{death}";
        else if (hasBirth)
            return $"{birthSymbol}{KekuleConsts.Symbols.NoBreakSpace}{birth}";
        else if (hasDeath)
            return $"{deathSymbol}{KekuleConsts.Symbols.NoBreakSpace}{death}";
        else
            return string.Empty;
    }

    /// <summary>
    /// The name of <paramref name="person"/> followed by the dates in parentheses, as listed for choosing the start person.
    /// </summary>
    public static string GetFormattedNameWithDates(this GedcomIndividualRecord person) => $"{GetFormattedName(person)} ({GetFormattedDates(person)})";

    /// <summary>
    /// A well-formed day-month-year date: English (short or long) or Hebrew month names as GeneGenie understands them.
    /// </summary>
    private static readonly Regex _ExactDateRegex = new(
        @"^\s*\d{1,2}\s+(" + DateMonthVocabulary.English.Pattern + "|" + DateMonthVocabulary.HebrewMonthPattern + @")\.?\s+\d{3,4}\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Formats a date for display, using the first of these that applies:
    /// <list type="number">
    /// <item><see cref="TryFormatExactDate"/>: a full date in the localized short format.</item>
    /// <item><see cref="GedcomDateLocalizer.TryLocalize"/>: qualifiers, partial dates and further spellings, translated.</item>
    /// <item>The text as written in the source (without a calendar escape or name).</item>
    /// </list>
    /// </summary>
    internal static string? FormatDate(GedcomDate? date)
    {
        if (date == null)
            return null;

        return TryFormatExactDate(date)
            ?? GedcomDateLocalizer.TryLocalize(date.DateString)
            ?? date.DateString?.Trim();
    }

    /// <summary>
    /// Formats an unqualified, well-formed full date in the localized "d" format, or returns <see langword="null"/> for any other date.
    /// </summary>
    internal static string? TryFormatExactDate(GedcomDate date)
    {
        /* GeneGenie fills missing or unrecognized components with 1 and still reports a DateTime for many qualified dates and ranges, so the
         * DateTime alone would claim a precision or certainty the record never had (e.g. "ABT 15 JUN 1900" or "BET JUN 1900 AND AUG 1920").
         * Dates in other calendars are converted to Gregorian. */
        if (date.DatePeriod == GedcomDatePeriod.Exact && date.DateTime1.HasValue && _ExactDateRegex.IsMatch(date.Date1))
            return date.DateTime1.Value.ToString("d");

        return null;
    }

    #endregion

    #region GedcomPlace

    /// <summary>
    /// The tag of the short name in a location record, as Ahnenblatt writes it (GEDCOM-L).
    /// </summary>
    private const string ABBREVIATION_TAG = "ABBR";

    /// <summary>
    /// The name the report shows for <paramref name="place"/>: the short name of its location record, else what stands before
    /// the first comma, leaving out empty parts. <see langword="null"/> if there is no name.
    /// </summary>
    public static string? GetShortName(this GedcomPlace? place)
    {
        if (place == null || string.IsNullOrWhiteSpace(place.Name))
            return null;

        var abbreviation = place.Location?.Lines.FirstOrDefault(line => line.Level == 1 && line.Tag == ABBREVIATION_TAG)?.Value.Trim();

        if (!string.IsNullOrEmpty(abbreviation))
            return abbreviation;

        return GetJurisdictions(place.Name).FirstOrDefault();
    }

    /// <summary>
    /// The whole name of <paramref name="place"/> without its empty parts, to tell places with the same short name apart.
    /// <see langword="null"/> if there is no name.
    /// </summary>
    public static string? GetLongName(this GedcomPlace? place)
    {
        if (place == null || string.IsNullOrWhiteSpace(place.Name))
            return null;

        var jurisdictions = GetJurisdictions(place.Name);

        return jurisdictions.Length == 0 ? null : string.Join(", ", jurisdictions);
    }

    /// <summary>
    /// The parts of <paramref name="placeName"/>. They are separated by commas, unknown ones are left empty, like ", , , Ireland", and left out here.
    /// </summary>
    private static string[] GetJurisdictions(string placeName) => placeName.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    #endregion

    #region GedcomDate

    /// <summary>
    /// Extracts the start year from <paramref name="date"/>.
    /// </summary>
    public static bool TryGetYear1(this GedcomDate date, out int? year1)
    {
        year1 = null;
        if (date == null)
            return false;

        return TryGetYear(date.Date1, date.DateTime1, true, out year1);
    }

    /// <summary>
    /// Extracts the end year from <paramref name="date"/>.
    /// </summary>
    public static bool TryGetYear2(this GedcomDate date, out int? year2)
    {
        year2 = null;
        if (date == null)
            return false;

        /* GeneGenie keeps the whole "FROM x TO y" (and "BET x AND y") range text in Date1 and usually leaves Date2 empty. So we look at Date2
         * when it is populated, otherwise at Date1, and take the *last* year – for a range that is the end year (this also recovers the end year
         * for precision combinations like "FROM AUG 1900 TO 1920" where GeneGenie fails to populate DateTime2), for a single date it is simply the
         * start year again. */
        var text = !string.IsNullOrEmpty(date.Date2) ? date.Date2 : date.Date1;
        return TryGetYear(text, date.DateTime2, false, out year2);
    }

    /// <summary>
    /// Reads a year from <paramref name="text"/> (the first or last plausible year, 1000–2199), preferring it over
    /// <paramref name="dateTime"/>: for several non-standard inputs GeneGenie mis-parses the DateTime while the raw text still carries the
    /// correct year (e.g. "26/1/1920" is parsed as year 26, "1900-1920" as its end year). The regex only matches four-digit years, so a
    /// genuinely pre-1000 date – which GeneGenie *can* parse – falls through to the <paramref name="dateTime"/> fallback.
    /// </summary>
    private static bool TryGetYear(string? text, DateTime? dateTime, bool takeFirst, out int? year)
    {
        year = null;

        if (!string.IsNullOrEmpty(text))
        {
            MatchCollection matches = YearRegex().Matches(text);
            if (matches.Count > 0)
            {
                year = int.Parse(takeFirst ? matches[0].Value : matches[^1].Value);
                return true;
            }
        }

        if (dateTime.HasValue)
        {
            year = dateTime.Value.Year;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Year between 1000 and 2199.
    /// </summary>
    [GeneratedRegex(@"\b(1\d{3}|20\d{2}|21\d{2})\b")]
    private static partial Regex YearRegex();

    #endregion
}
