// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim

namespace KekuleHtml.Tests;

/// <summary>
/// <para>
/// Tests which events of a GEDCOM file reach the map (<see cref="MigrationCollector.GetMigrationPoints"/>) and how a popup tells them
/// (<see cref="MigrationCluster.DescriptionHtml"/>), and that the burial stands in for a missing date of death.
/// </para>
/// <para>
/// Every case is a made-up GEDCOM file with a single person and one family, read the same way as a real one. The labels and the date
/// format depend on the culture, so both cultures are pinned to de-DE.
/// </para>
/// </summary>
[TestClass]
public sealed class MigrationEventTests
{
    #region Setup

    /// <summary>
    /// Pins culture and UI culture to German before each test.
    /// </summary>
    [TestInitialize]
    public void PinCulture() => UnitTestHelper.PinCulture();

    #endregion

    #region Tests

    // The entries behind the name in a popup which holds all events of the person. Every event needs a year and a place.
    // A no-break space follows each symbol, which the html writes as an entity.
    [TestMethod]
    // ===== religious events share a symbol, Firmung is the freely defined event of Ahnenblatt =====
    [DataRow("1 CONF\n2 DATE 1901\n2 PLAC A\n1 EVEN\n2 TYPE Firmung\n2 DATE 1902\n2 PLAC A", "",
        "✦\u00A01901 (Konfirmation), ✦\u00A01902 (Firmung)")]
    [DataRow("1 FCOM\n2 DATE 1901\n2 PLAC A\n1 BARM\n2 DATE 1902\n2 PLAC A\n1 BASM\n2 DATE 1903\n2 PLAC A", "",
        "✦\u00A01901 (Erstkommunion), ✦\u00A01902 (Bar Mizwa), ✦\u00A01903 (Bat Mizwa)")]
    [DataRow("1 EVEN\n2 TYPE Jugendweihe\n2 DATE 1901\n2 PLAC A", "", "")]
    // ===== every marriage and divorce of the family counts, a marriage tells its kind =====
    [DataRow("", "1 MARR\n2 TYPE CIVIL\n2 DATE 1920\n2 PLAC A\n1 MARR\n2 TYPE RELI\n2 DATE 1920\n2 PLAC A\n1 MARR\n2 DATE 1921\n2 PLAC A",
        "⚭\u00A01920 (standesamtlich), ⚭\u00A01920 (kirchlich), ⚭\u00A01921")]
    [DataRow("", "1 DIV\n2 DATE 1930\n2 PLAC A", "⚮\u00A01930")]
    // ===== residences and censuses of the person and the family are one span =====
    [DataRow("1 RESI\n2 DATE 1910\n2 PLAC A\n1 CENS\n2 DATE 1900\n2 PLAC A", "1 RESI\n2 DATE 1925\n2 PLAC A\n1 CENS\n2 DATE 1930\n2 PLAC A",
        "⌂\u00A01900 - 1930")]
    // ===== wandering, work and the order of all entries =====
    [DataRow("1 BURI\n2 DATE 1970\n2 PLAC A\n1 OCCU Müller & <Sohn>\n2 DATE FROM 1910 TO 1915\n2 PLAC A\n1 IMMI\n2 DATE 1906\n2 PLAC A\n1 EMIG\n2 DATE 1905\n2 PLAC A\n1 DEAT\n2 DATE 1969\n2 PLAC A\n1 BIRT\n2 DATE 1890\n2 PLAC A", "",
        "*\u00A01890, →\u00A01905 (Auswanderung), ←\u00A01906 (Einwanderung), ⚒︎\u00A01910 - 1915 Müller &amp; &lt;Sohn&gt;, †\u00A01969, ⚰︎\u00A01970")]
    public async Task The_popup_tells_these_events(string individualEvents, string familyEvents, string expected)
    {
        var adapter = await UnitTestHelper.ReadAdapterAsync(individualEvents, familyEvents);
        var familyTree = UnitTestHelper.CreateFamilyTree(adapter.Individuals.Single());
        var points = new MigrationCollector(adapter).GetMigrationPoints(familyTree);

        var cluster = new MigrationCluster
        {
            MigrationPoints = points,
            Latitude = 0,
            Longitude = 0,
            MaryHillColour = MaryHillColour.Blue,
            Count = points.Count,
            MinYear = 0,
            MaxYear = 0,
            PlaceShortName = "A"
        };

        var description = points.Count == 0 ? string.Empty : $"<ul><li>Test, Anna: {expected.Replace("\u00A0", "&nbsp;")}</li></ul>";

        Assert.AreEqual(description, cluster.DescriptionHtml);
        Assert.AreEqual(expected.Length == 0, points.Count == 0);
    }

    // The coffin marks a date of burial, it only shows without a date of death. The statistics count the same year.
    // A no-break space follows the symbol.
    [TestMethod]
    [DataRow("1 DEAT\n2 DATE 4 MAR 1970\n1 BURI\n2 DATE 8 MAR 1970", "†\u00A004.03.1970", 1970)]
    [DataRow("1 BURI\n2 DATE 8 MAR 1971", "⚰︎\u00A008.03.1971", 1971)]
    [DataRow("1 DEAT Y\n1 BURI\n2 DATE 8 MAR 1972", "⚰︎\u00A008.03.1972", 1972)]
    [DataRow("1 BURI\n2 PLAC A", "", null)]
    public async Task The_burial_stands_in_for_a_missing_date_of_death(string individualEvents, string expected, int? expectedYear)
    {
        var adapter = await UnitTestHelper.ReadAdapterAsync(individualEvents);
        var familyTree = UnitTestHelper.CreateFamilyTree(adapter.Individuals.Single());

        Assert.AreEqual(expected, familyTree.AllPersons.Single().GedcomRecord.GetFormattedDates());
        Assert.AreEqual(expectedYear, familyTree.Generations.Single().DeathMinYear);
    }

    #endregion
}
