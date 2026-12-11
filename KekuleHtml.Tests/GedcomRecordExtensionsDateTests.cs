// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Globalization;

namespace KekuleHtml.Tests;

/// <summary>
/// <para>
/// Tests for our own date/year logic in <see cref="GedcomRecordExtensions"/>.
/// </para>
/// <para>
/// Tests <see cref="GedcomRecordExtensions.TryFormatExactDate(GedcomDate)"/> (the exact-date step on its own), <see cref="GedcomRecordExtensions.FormatDate(GedcomDate?)"/>
/// (all steps together), <see cref="GedcomRecordExtensions.JoinBirthAndDeath(string?, string?, bool)"/>, <see cref="GedcomRecordExtensions.TryGetYear1(GedcomDate, out int?)"/>
/// and <see cref="GedcomRecordExtensions.TryGetYear2(GedcomDate, out int?)"/>. The text of the dates is tested in <see cref="GedcomDateLocalizerTests"/>.
/// </para>
/// <para>
/// Dates are produced in-memory via <see cref="GedcomDate.ParseDateString(string)"/> – the same GeneGenie behaviour
/// pinned by <see cref="GeneGenieDateParsingTests"/>.
/// </para>
/// <para>
/// Expected years are derived by hand. Only well-formed full dates are formatted by the exact-date step, everything else is left to the
/// following steps. The date format and the words depend on the culture, so both cultures are pinned to de-DE.
/// </para>
/// </summary>
[TestClass]
public sealed class GedcomRecordExtensionsDateTests
{
    #region Setup

    /// <summary>
    /// Pins culture and UI culture to German before each test.
    /// </summary>
    [TestInitialize]
    public void PinCulture()
    {
        // The "d" format and the qualifier words depend on the culture; pin both so the expected strings are deterministic.
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
    }

    #endregion

    #region Tests

    // ---- TryFormatExactDate: exact expectations ----
    // Rows use the same four groups and order as GeneGenieDateParsingTests (Group 4 / blind text lives in the
    // separate robustness test below, since those inputs have no stable display string worth pinning).
    // The expectation null means "not an exact date": the step claims no precision, the following steps decide. That also holds
    // for every form GeneGenie mis-parses, which would otherwise be shown with an invented day or month.
    [TestMethod]
    // ===== Group 1: standard GEDCOM forms (parsed as specified) =====
    // Full precision -> localized "d".
    [DataRow("15 JUN 1900", "15.06.1900")]
    // Month+year and year only: no day is invented.
    [DataRow("JUN 1900", null)]
    [DataRow("1900", null)]
    [DataRow("ABT 1900", null)]
    [DataRow("BEF 1900", null)]
    [DataRow("AFT JUN 1900", null)]
    [DataRow("EST 1900", null)]
    [DataRow("CAL 1900", null)]
    // Two-ended ranges are never collapsed to a single invented date.
    [DataRow("BET 1900 AND 1920", null)]
    [DataRow("FROM 1900 TO 1920", null)]
    [DataRow("FROM JUN 1900 TO 1920", null)]
    // Open-ended ranges keep their qualifier.
    [DataRow("FROM 1900", null)]
    [DataRow("TO JUN 1920", null)]
    [DataRow("TO 1920", null)]
    [DataRow("999", null)]
    [DataRow("1000", null)]
    [DataRow("2199", null)]
    [DataRow("2200", null)]
    [DataRow("", null)]
    // Qualified full-precision dates are not exact, although GeneGenie reports a DateTime.
    [DataRow("ABT 15 JUN 1900", null)]
    [DataRow("BEF 15 JUN 1900", null)]
    [DataRow("AFT 15 JUN 1900", null)]
    [DataRow("FROM 15 JUN 1900", null)]
    [DataRow("TO 15 JUN 1920", null)]
    // Ranges are never collapsed to their start date.
    [DataRow("BET 15 JUN 1900 AND 1920", null)]
    [DataRow("BET JUN 1900 AND AUG 1920", null)]
    [DataRow("FROM JAN 1900 TO MAR 1900", null)]
    // Interpreted dates carry a phrase and are not exact.
    [DataRow("INT 15 JUN 1900 (lorem)", null)]
    [DataRow("INT 1900 (lorem 1920)", null)]
    // Full dates in other calendars: converted to Gregorian and localized.
    [DataRow("JULIAN 15 JUN 1900", "28.06.1900")]
    [DataRow("@#DHEBREW@ 15 TSH 5660", "19.09.1899")]
    // Dual dating is not an exact date, so the second year is not lost.
    [DataRow("15 JUN 1900/01", null)]
    // ===== Group 2: non-standard forms, parsed correctly (display honest) =====
    [DataRow("15.06.1900", null)]
    [DataRow("06.1900", null)]
    [DataRow("Juni 1900", null)]
    [DataRow("(06/1900)", null)]
    [DataRow("Vor 1900", null)]
    [DataRow("Ca 1900", null)]
    [DataRow("ABT 06.1900", null)]
    [DataRow("BEF 06.1900", null)]
    [DataRow("BET 10.1900 AND 1920", null)]
    [DataRow("ABOUT 1900", null)]
    [DataRow("15 JUNE 1900", "15.06.1900")]
    [DataRow("15 SEPT 1900", "15.09.1900")]
    // ===== Group 3: known GeneGenie bugs (mis-parsed internally, but never shown as an exact date) =====
    [DataRow("BEFORE 1900", null)]
    [DataRow("15 Juni 1900", null)]
    [DataRow("15. JUN 1900", null)]
    [DataRow("15/6/1900", null)]
    [DataRow("1900-1920", null)]
    [DataRow("1900 - 1920", null)]
    [DataRow("BF JUN 1900", null)]
    [DataRow("1900  OR 1920", null)]
    [DataRow("NN NNN 1900", null)]
    public void TryFormatExactDate_returns_expected_string(string input, string? expected)
    {
        Assert.AreEqual(expected, GedcomRecordExtensions.TryFormatExactDate(Parse(input)));
    }

    // ---- FormatDate: the steps together ----
    // The exact-date step comes first (it also converts other calendars, which the text reading would not), then the text reading, then the text as written.
    [TestMethod]
    // Exact-date step.
    [DataRow("15 JUN 1900", "15.06.1900")]
    [DataRow("JULIAN 15 JUN 1900", "28.06.1900")]
    [DataRow("@#DHEBREW@ 15 TSH 5660", "19.09.1899")]
    // Text reading: qualifiers, partial dates, German spellings (GeneGenie reads "15 Juni 1900" as a day in January).
    [DataRow("ABT 15 JUN 1900", "um 15.06.1900")]
    [DataRow("JUN 1900", "Juni 1900")]
    [DataRow("BET JUN 1900 AND AUG 1920", "zwischen Juni 1900 und August 1920")]
    [DataRow("15 Juni 1900", "15.06.1900")]
    [DataRow("15 Mai 1900", "15.05.1900")]
    [DataRow("06.1900", "Juni 1900")]
    [DataRow("1900", "1900")]
    // Text as written: nothing understood, or only a part of it.
    [DataRow("ABT 15 Juno 1900", "ABT 15 Juno 1900")]
    [DataRow("INT 15 JUN 1900 (lorem)", "INT 15 JUN 1900 (lorem)")]
    [DataRow("1900-1920", "1900-1920")]
    [DataRow("NN NNN 1900", "NN NNN 1900")]
    [DataRow("(lorem)", "(lorem)")]
    [DataRow("", "")]
    public void FormatDate_returns_expected_string(string input, string expected)
    {
        Assert.AreEqual(expected, GedcomRecordExtensions.FormatDate(Parse(input)));
    }

    [TestMethod]
    public void FormatDate_null_returns_null()
    {
        Assert.IsNull(GedcomRecordExtensions.FormatDate(null));
    }

    // Group 4 (data-less garbage / blind text): don't pin the exact string, only guarantee robustness
    // (no throw, non-null result).
    [TestMethod]
    [DataRow("NN NNN NNNN")]
    [DataRow("(lorem)")]
    [DataRow("(lorem ipsum)")]
    public void FormatDate_garbage_does_not_throw(string input)
    {
        Assert.IsNotNull(GedcomRecordExtensions.FormatDate(Parse(input)));
    }

    // ---- JoinBirthAndDeath ----
    // A no-break space (U+00A0) follows each symbol, in every combination, so a symbol never stands alone at the end of a line.
    [TestMethod]
    [DataRow("15.06.1900", "20.07.1950", "*\u00A015.06.1900 – †\u00A020.07.1950")]
    [DataRow("vor 1900", "um 1950", "*\u00A0vor 1900 – †\u00A0um 1950")]
    [DataRow("15.06.1900", null, "*\u00A015.06.1900")]
    [DataRow(null, "20.07.1950", "†\u00A020.07.1950")]
    [DataRow("15.06.1900", "  ", "*\u00A015.06.1900")]
    [DataRow(null, null, "")]
    [DataRow("", "  ", "")]
    public void JoinBirthAndDeath_returns_expected_string(string? birth, string? death, string expected)
    {
        Assert.AreEqual(expected, GedcomRecordExtensions.JoinBirthAndDeath(birth, death));
    }

    // ---- TryGetYear1 / TryGetYear2 ----
    // Columns: input, year1 found?, year1, year2 found?, year2 (the year value is ignored when "found" is false).
    // Same four groups and order as the classes above. Note: the unified helper is regex-first, so it repairs most of
    // the Group 3 mis-parses; and a single date reports year2 == year1 (a degenerate end year that
    // MigrationCollector.AddPoint collapses back to null via its yearTo == yearFrom guard).
    [TestMethod]
    // ===== Group 1: standard GEDCOM forms (parsed as specified) =====
    [DataRow("15 JUN 1900", true, 1900, true, 1900)]
    [DataRow("JUN 1900", true, 1900, true, 1900)]
    [DataRow("1900", true, 1900, true, 1900)]
    [DataRow("ABT 1900", true, 1900, true, 1900)]
    [DataRow("BEF 1900", true, 1900, true, 1900)]
    [DataRow("AFT JUN 1900", true, 1900, true, 1900)]
    [DataRow("EST 1900", true, 1900, true, 1900)]
    [DataRow("CAL 1900", true, 1900, true, 1900)]
    [DataRow("BET 1900 AND 1920", true, 1900, true, 1920)]
    [DataRow("FROM 1900 TO 1920", true, 1900, true, 1920)]
    // Mixed-precision range: end year recovered from the Date1 text (GeneGenie leaves DateTime2 null).
    [DataRow("FROM JUN 1900 TO 1920", true, 1900, true, 1920)]
    [DataRow("FROM 1900", true, 1900, true, 1900)]
    [DataRow("TO JUN 1920", true, 1920, true, 1920)]
    [DataRow("TO 1920", true, 1920, true, 1920)]
    // Boundary years fall outside the regex's 1000-2199 window -> the DateTime fallback supplies the year.
    [DataRow("999", true, 999, true, 999)]
    [DataRow("1000", true, 1000, true, 1000)]
    [DataRow("2199", true, 2199, true, 2199)]
    [DataRow("2200", true, 2200, true, 2200)]
    [DataRow("", false, 0, false, 0)]
    [DataRow("ABT 15 JUN 1900", true, 1900, true, 1900)]
    [DataRow("BEF 15 JUN 1900", true, 1900, true, 1900)]
    [DataRow("AFT 15 JUN 1900", true, 1900, true, 1900)]
    [DataRow("FROM 15 JUN 1900", true, 1900, true, 1900)]
    [DataRow("TO 15 JUN 1920", true, 1920, true, 1920)]
    [DataRow("BET 15 JUN 1900 AND 1920", true, 1900, true, 1920)]
    [DataRow("BET JUN 1900 AND AUG 1920", true, 1900, true, 1920)]
    [DataRow("FROM JAN 1900 TO MAR 1900", true, 1900, true, 1900)]
    // The year in the phrase must not be taken for the end year.
    [DataRow("INT 15 JUN 1900 (lorem)", true, 1900, true, 1900)]
    [DataRow("INT 1900 (lorem 1920)", true, 1900, true, 1900)]
    [DataRow("JULIAN 15 JUN 1900", true, 1900, true, 1900)]
    // Hebrew year 5660 is outside the regex window: start year from DateTime1, no end year for a single day (no DateTime2).
    [DataRow("@#DHEBREW@ 15 TSH 5660", true, 1899, false, 0)]
    [DataRow("15 JUN 1900/01", true, 1900, true, 1900)]
    // ===== Group 2: non-standard forms, parsed correctly =====
    [DataRow("15.06.1900", true, 1900, true, 1900)]
    [DataRow("06.1900", true, 1900, true, 1900)]
    [DataRow("Juni 1900", true, 1900, true, 1900)]
    [DataRow("(06/1900)", true, 1900, true, 1900)]
    [DataRow("Vor 1900", true, 1900, true, 1900)]
    [DataRow("Ca 1900", true, 1900, true, 1900)]
    [DataRow("ABT 06.1900", true, 1900, true, 1900)]
    [DataRow("BEF 06.1900", true, 1900, true, 1900)]
    [DataRow("BET 10.1900 AND 1920", true, 1900, true, 1920)]
    [DataRow("ABOUT 1900", true, 1900, true, 1900)]
    [DataRow("15 JUNE 1900", true, 1900, true, 1900)]
    [DataRow("15 SEPT 1900", true, 1900, true, 1900)]
    // ===== Group 3: known GeneGenie bugs -- but the regex-first helper recovers the correct year(s) =====
    [DataRow("BEFORE 1900", true, 1900, true, 1900)]
    [DataRow("15 Juni 1900", true, 1900, true, 1900)]
    [DataRow("15. JUN 1900", true, 1900, true, 1900)]
    // Regex-first rescues the year GeneGenie mis-parsed as 15.
    [DataRow("15/6/1900", true, 1900, true, 1900)]
    // Regex-first rescues the start year (GeneGenie's DateTime says 1920).
    [DataRow("1900-1920", true, 1900, true, 1920)]
    [DataRow("1900 - 1920", true, 1900, true, 1920)]
    [DataRow("BF JUN 1900", true, 1900, true, 1900)]
    [DataRow("1900  OR 1920", true, 1900, true, 1920)]
    [DataRow("NN NNN 1900", true, 1900, true, 1900)]
    // ===== Group 4: data-less garbage / blind text (no year to recover) =====
    [DataRow("NN NNN NNNN", false, 0, false, 0)]
    [DataRow("(lorem)", false, 0, false, 0)]
    [DataRow("(lorem ipsum)", false, 0, false, 0)]
    public void TryGetYear_returns_expected(string input, bool year1Found, int year1, bool year2Found, int year2)
    {
        var date = Parse(input);

        Assert.AreEqual(year1Found, date.TryGetYear1(out var y1), "TryGetYear1 return value");
        if (year1Found)
            Assert.AreEqual(year1, y1, "year1");

        Assert.AreEqual(year2Found, date.TryGetYear2(out var y2), "TryGetYear2 return value");
        if (year2Found)
            Assert.AreEqual(year2, y2, "year2");
    }

    [TestMethod]
    public void TryGetYear_on_null_date_returns_false()
    {
        GedcomDate? date = null;
        Assert.IsFalse(date!.TryGetYear1(out var y1));
        Assert.IsNull(y1);
        Assert.IsFalse(date!.TryGetYear2(out var y2));
        Assert.IsNull(y2);
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Parses <paramref name="input"/> the way GeneGenie does when it reads a GEDCOM file.
    /// </summary>
    private static GedcomDate Parse(string input)
    {
        var date = new GedcomDate();
        date.ParseDateString(input);
        return date;
    }

    #endregion
}
