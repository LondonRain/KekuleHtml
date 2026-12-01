// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using GeneGenie.Gedcom.Enums;
using KekuleHtml.Helpers;
using KekuleHtml.Properties;
using System.Text.RegularExpressions;

namespace KekuleHtml.Extensions
{
    /// <summary>
    /// Extension methods on different <see cref="GedcomRecord"/> objects.
    /// </summary>
    public static class GedcomRecordExtensions
    {
        #region GedcomIndividualRecord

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

        public static string GetFormattedDates(this GedcomIndividualRecord person) => JoinBirthAndDeath(FormatDate(person.Birth?.Date), FormatDate(person.Death?.Date));

        /// <summary>
        /// A no-break space, so a symbol never ends up alone at the end of a line, away from its date.
        /// </summary>
        private const char NO_BREAK_SPACE = '\u00A0';

        /// <summary>
        /// Puts the formatted birth and death date together as "* birth – † death". Either one may be missing.
        /// </summary>
        internal static string JoinBirthAndDeath(string? birth, string? death)
        {
            var hasBirth = !string.IsNullOrWhiteSpace(birth);
            var hasDeath = !string.IsNullOrWhiteSpace(death);

            if (hasBirth && hasDeath)
                return $"*{NO_BREAK_SPACE}{birth} – †{NO_BREAK_SPACE}{death}";
            else if (hasBirth)
                return $"*{NO_BREAK_SPACE}{birth}";
            else if (hasDeath)
                return $"†{NO_BREAK_SPACE}{death}";
            else
                return string.Empty;
        }

        public static string GetFormattedNameWithDates(this GedcomIndividualRecord person) => $"{GetFormattedName(person)} ({GetFormattedDates(person)})";

        /// <summary>
        /// The GEDCOM tags of the Hebrew months: Tishrei, Cheshvan, Kislev, Tevet, Shevat, Adar I, Adar II, Nisan, Iyar, Sivan, Tammuz, Av, Elul.
        /// </summary>
        private const string HEBREW_MONTH_PATTERN = "TSH|CSH|KSL|TVT|SHV|ADR|ADS|NSN|IYR|SVN|TMZ|AAV|ELL";

        /// <summary>
        /// A well-formed day-month-year date: English (short or long) or Hebrew month names as GeneGenie understands them.
        /// </summary>
        private static readonly Regex _ExactDateRegex = new(
            @"^\s*\d{1,2}\s+(" + DateMonthVocabulary.English.Pattern + "|" + HEBREW_MONTH_PATTERN + @")\.?\s+\d{3,4}\s*$",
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

        #region GedcomDate

        /// <summary>
        /// Year between 1000 and 2199.
        /// </summary>
        private static readonly Regex _YearRegex = new(@"\b(1\d{3}|20\d{2}|21\d{2})\b");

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
                MatchCollection matches = _YearRegex.Matches(text);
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

        #endregion
    }
}
