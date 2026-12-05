// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Globalization;

namespace KekuleHtml.Tests;

/// <summary>
/// <para>
/// Tests <see cref="GedcomDateLocalizer.TryLocalize(string?)"/>.
/// </para>
/// <para>
/// The input is the text of a date, so no GeneGenie parse is involved. The expectation <see langword="null"/> means "not understood": the caller then
/// keeps the text as written. The words follow the UI culture, the date parts the culture, so both are pinned.
/// All values are synthetic (years 1900/1920, 15th of June).
/// </para>
/// </summary>
[TestClass]
public sealed class GedcomDateLocalizerTests
{
    #region Localizing

    // Rows follow the groups and the order of the other date test classes (groups 1 to 4), then groups for what only this class covers.
    [TestMethod]
    // ===== Group 1: standard GEDCOM forms =====
    [DataRow("15 JUN 1900", "15.06.1900")]
    [DataRow("JUN 1900", "Juni 1900")]
    [DataRow("1900", "1900")]
    [DataRow("ABT 1900", "um 1900")]
    [DataRow("BEF 1900", "vor 1900")]
    [DataRow("AFT JUN 1900", "nach Juni 1900")]
    [DataRow("EST 1900", "geschätzt 1900")]
    [DataRow("CAL 1900", "errechnet 1900")]
    [DataRow("BET 1900 AND 1920", "zwischen 1900 und 1920")]
    [DataRow("FROM 1900 TO 1920", "von 1900 bis 1920")]
    [DataRow("FROM JUN 1900 TO 1920", "von Juni 1900 bis 1920")]
    [DataRow("FROM 1900", "ab 1900")]
    [DataRow("TO JUN 1920", "bis Juni 1920")]
    [DataRow("TO 1920", "bis 1920")]
    [DataRow("999", "999")]
    [DataRow("1000", "1000")]
    [DataRow("2199", "2199")]
    [DataRow("2200", "2200")]
    [DataRow("", null)]
    [DataRow("ABT 15 JUN 1900", "um 15.06.1900")]
    [DataRow("BEF 15 JUN 1900", "vor 15.06.1900")]
    [DataRow("AFT 15 JUN 1900", "nach 15.06.1900")]
    [DataRow("FROM 15 JUN 1900", "ab 15.06.1900")]
    [DataRow("TO 15 JUN 1920", "bis 15.06.1920")]
    [DataRow("BET 15 JUN 1900 AND 1920", "zwischen 15.06.1900 und 1920")]
    [DataRow("BET JUN 1900 AND AUG 1920", "zwischen Juni 1900 und August 1920")]
    [DataRow("FROM JAN 1900 TO MAR 1900", "von Januar 1900 bis März 1900")]
    // Not translated: interpreted dates, phrases, dual dating and calendars (a calendar is not part of the text this works on).
    [DataRow("INT 15 JUN 1900 (lorem)", null)]
    [DataRow("INT 1900 (lorem 1920)", null)]
    [DataRow("JULIAN 15 JUN 1900", null)]
    [DataRow("@#DHEBREW@ 15 TSH 5660", null)]
    [DataRow("15 JUN 1900/01", null)]
    // ===== Group 2: non-standard forms =====
    [DataRow("15.06.1900", "15.06.1900")]
    [DataRow("06.1900", "Juni 1900")]
    [DataRow("Juni 1900", "Juni 1900")]
    [DataRow("(06/1900)", null)]
    [DataRow("Vor 1900", null)]
    [DataRow("Ca 1900", null)]
    [DataRow("ABT 06.1900", "um Juni 1900")]
    [DataRow("BEF 06.1900", "vor Juni 1900")]
    [DataRow("BET 10.1900 AND 1920", "zwischen Oktober 1900 und 1920")]
    [DataRow("ABOUT 1900", null)]
    [DataRow("15 JUNE 1900", "15.06.1900")]
    [DataRow("15 SEPT 1900", "15.09.1900")]
    // ===== Group 3: forms GeneGenie mis-parses (this class reads the text itself) =====
    [DataRow("BEFORE 1900", null)]
    [DataRow("15 Juni 1900", "15.06.1900")]
    [DataRow("15. JUN 1900", "15.06.1900")]
    [DataRow("15/6/1900", null)]
    [DataRow("1900-1920", null)]
    [DataRow("1900 - 1920", null)]
    [DataRow("BF JUN 1900", null)]
    [DataRow("1900  OR 1920", null)]
    [DataRow("NN NNN 1900", null)]
    // ===== Group 4: data-less garbage / blind text =====
    [DataRow("NN NNN NNNN", null)]
    [DataRow("(lorem)", null)]
    [DataRow("(lorem ipsum)", null)]
    // ===== Group 5: German spellings, letter case and dots =====
    [DataRow("15 Mai 1900", "15.05.1900")]
    [DataRow("15 Mär 1900", "15.03.1900")]
    [DataRow("15 Mrz 1900", "15.03.1900")]
    [DataRow("15 Maerz 1900", "15.03.1900")]
    [DataRow("15 März 1900", "15.03.1900")]
    [DataRow("15 Okt 1900", "15.10.1900")]
    [DataRow("15 Dez. 1900", "15.12.1900")]
    [DataRow("15. Jan 1900", "15.01.1900")]
    [DataRow("Dezember 1900", "Dezember 1900")]
    [DataRow("MAI 1900", "Mai 1900")]
    [DataRow("15 mai 1900", "15.05.1900")]
    [DataRow("abt 1900", "um 1900")]
    [DataRow("ABT 15 Mai 1900", "um 15.05.1900")]
    [DataRow("BET 1900 AND Okt 1920", "zwischen 1900 und Oktober 1920")]
    // ===== Group 6: numeric forms and valid dates (the first number is always the day) =====
    [DataRow("15.6.1900", "15.06.1900")]
    [DataRow("6.1900", "Juni 1900")]
    [DataRow("29 FEB 1904", "29.02.1904")]
    [DataRow("29 FEB 1900", null)]
    [DataRow("31 FEB 1900", null)]
    [DataRow("0 JUN 1900", null)]
    [DataRow("32 JAN 1900", null)]
    [DataRow("15.13.1900", null)]
    [DataRow("13.1900", null)]
    [DataRow("00.1900", null)]
    [DataRow("1 JAN 000", null)]
    // ===== Group 7: all or nothing =====
    [DataRow("ABT 15 Juno 1900", null)]
    [DataRow("BET 1900", null)]
    [DataRow("BET 1900 AND", null)]
    [DataRow("BET 1900 AND 1920 AND 1930", null)]
    [DataRow("FROM 1900 TO", null)]
    [DataRow("TO", null)]
    [DataRow("ABT", null)]
    [DataRow("ABT BEF 1900", null)]
    [DataRow("  ABT 1900  ", "um 1900")]
    [DataRow("ABT  1900", "um 1900")]
    public void TryLocalize_returns_expected_german_text(string input, string? expected)
    {
        Assert.AreEqual(expected, GedcomDateLocalizer.TryLocalize(input));
    }

    // The words come from the UI culture: German input is understood in an English report as well.
    [TestMethod]
    [DataRow("15 JUN 1900", "6/15/1900")]
    [DataRow("JUN 1900", "June 1900")]
    [DataRow("1900", "1900")]
    [DataRow("ABT 1900", "about 1900")]
    [DataRow("CAL 1900", "calculated 1900")]
    [DataRow("EST 1900", "estimated 1900")]
    [DataRow("BEF 15 JUN 1900", "before 6/15/1900")]
    [DataRow("AFT JUN 1900", "after June 1900")]
    [DataRow("FROM 1900", "from 1900")]
    [DataRow("TO 1920", "until 1920")]
    [DataRow("FROM 1900 TO 1920", "from 1900 to 1920")]
    [DataRow("BET 1900 AND 1920", "between 1900 and 1920")]
    [DataRow("ABT 06.1900", "about June 1900")]
    [DataRow("15 Mai 1900", "5/15/1900")]
    [DataRow("Vor 1900", null)]
    public void TryLocalize_returns_expected_english_text(string input, string? expected)
    {
        PinCulture("en-US");

        Assert.AreEqual(expected, GedcomDateLocalizer.TryLocalize(input));
    }

    [TestMethod]
    public void TryLocalize_null_returns_null()
    {
        Assert.IsNull(GedcomDateLocalizer.TryLocalize(null));
    }

    #endregion

    #region Resources

    private static readonly string[] _QualifierKeys =
    [
        nameof(Resources.GedcomQualifierAbout),
        nameof(Resources.GedcomQualifierCalculated),
        nameof(Resources.GedcomQualifierEstimated),
        nameof(Resources.GedcomQualifierBefore),
        nameof(Resources.GedcomQualifierAfter),
        nameof(Resources.GedcomQualifierFrom),
        nameof(Resources.GedcomQualifierTo),
        nameof(Resources.GedcomQualifierFromTo),
        nameof(Resources.GedcomQualifierBetween),
    ];

    // The qualifier texts must exist in German and in English (the neutral resource), be translated and keep the dates in order ({0} before {1}).
    [TestMethod]
    public void Qualifier_resources_exist_in_german_and_english()
    {
        foreach (var key in _QualifierKeys)
        {
            var german = Resources.ResourceManager.GetString(key, new CultureInfo("de"));
            var english = Resources.ResourceManager.GetString(key, new CultureInfo("en"));

            Assert.IsNotNull(german, $"{key} (de)");
            Assert.IsNotNull(english, $"{key} (en)");
            Assert.AreNotEqual(english, german, $"{key} is not translated");

            foreach (var text in new[] { german, english })
            {
                StringAssert.Contains(text, "{0}", $"{key}: {text}");

                if (key is nameof(Resources.GedcomQualifierFromTo) or nameof(Resources.GedcomQualifierBetween))
                    Assert.IsLessThan(text.IndexOf("{1}", StringComparison.Ordinal), text.IndexOf("{0}", StringComparison.Ordinal), $"{key}: {text}");
            }
        }
    }

    #endregion

    #region Helpers

    [TestInitialize]
    public void PinGerman() => PinCulture("de-DE");

    private static void PinCulture(string name)
    {
        CultureInfo.CurrentCulture = new CultureInfo(name);
        CultureInfo.CurrentUICulture = new CultureInfo(name);
    }

    #endregion
}
