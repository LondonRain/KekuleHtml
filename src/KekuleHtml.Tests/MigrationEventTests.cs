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
        "✦\u00A01901 Konfirmation, ✦\u00A01902 Firmung")]
    [DataRow("1 FCOM\n2 DATE 1901\n2 PLAC A\n1 BARM\n2 DATE 1902\n2 PLAC A\n1 BASM\n2 DATE 1903\n2 PLAC A", "",
        "✦\u00A01901 Erstkommunion, ✦\u00A01902 Bar Mizwa, ✦\u00A01903 Bat Mizwa")]
    [DataRow("1 ORDN\n2 DATE 1903\n2 PLAC A\n1 BLES\n2 DATE 1902\n2 PLAC A\n1 CHRA\n2 DATE 1901\n2 PLAC A", "",
        "✦\u00A01901 Erwachsenentaufe, ✦\u00A01902 Segnung, ✦\u00A01903 Ordination")]
    // ===== free events tell their text and their TYPE, those of the family as well =====
    [DataRow("1 EVEN Name erteilt\n2 TYPE Namensrecht\n2 DATE 1901\n2 PLAC A\n1 EVEN Goldhochzeit\n2 DATE 1902\n2 PLAC A\n1 EVEN\n2 TYPE Jugendweihe\n2 DATE 1903\n2 PLAC A",
        "1 EVEN Umzug\n2 DATE 1904\n2 PLAC A",
        "•\u00A01901 Name erteilt (Namensrecht), •\u00A01902 Goldhochzeit, •\u00A01903 Jugendweihe, •\u00A01904 Umzug")]
    // ===== education, acts of law and the other events of a life =====
    [DataRow("1 EDUC Volksschule\n2 DATE FROM 1896 TO 1904\n2 PLAC A\n1 GRAD\n2 DATE 1910\n2 PLAC A\n1 EDUC\n2 DATE 1911\n2 PLAC A\n1 RETI\n2 DATE 1955\n2 PLAC A", "",
        "\U0001F393\uFE0E\u00A01896 - 1904 Volksschule, \U0001F393\uFE0E\u00A01910 Abschluss, \U0001F393\uFE0E\u00A01911 Ausbildung, ⚒︎\u00A01955 Ruhestand")]
    [DataRow("1 NATU\n2 DATE 1925\n2 PLAC A\n1 ADOP\n2 DATE 1926\n2 PLAC A",
        "1 ENGA\n2 DATE 1919\n2 PLAC A\n1 MARB\n2 DATE 1920\n2 PLAC A\n1 MARL\n2 DATE 1921\n2 PLAC A\n1 MARC\n2 DATE 1922\n2 PLAC A\n1 MARS\n2 DATE 1923\n2 PLAC A\n1 DIVF\n2 DATE 1930\n2 PLAC A\n1 ANUL\n2 DATE 1931\n2 PLAC A",
        "⚬\u00A01919 Verlobung, §\u00A01920 Aufgebot, §\u00A01921 Heiratserlaubnis, §\u00A01922 Ehevertrag, §\u00A01923 Ehevergleich, §\u00A01925 Einbürgerung, §\u00A01926 Adoption, §\u00A01930 Scheidungsantrag, §\u00A01931 Annullierung")]
    [DataRow("1 PROB\n2 DATE 1971\n2 PLAC A\n1 CREM\n2 DATE 1970\n2 PLAC A\n1 BURI\n2 DATE 1970\n2 PLAC A\n1 DEAT\n2 DATE 1970\n2 PLAC A\n1 WILL\n2 DATE 1960\n2 PLAC A", "",
        "§\u00A01960 Testament, †\u00A01970, ⚰︎\u00A01970, \u26B1\uFE0E\u00A01970, §\u00A01971 Nachlass")]
    // ===== every marriage and divorce of the family counts, a marriage tells its kind =====
    [DataRow("", "1 MARR\n2 TYPE CIVIL\n2 DATE 1920\n2 PLAC A\n1 MARR\n2 TYPE RELI\n2 DATE 1920\n2 PLAC A\n1 MARR\n2 DATE 1921\n2 PLAC A",
        "⚭\u00A01920 standesamtlich, ⚭\u00A01920 kirchlich, ⚭\u00A01921")]
    [DataRow("", "1 DIV\n2 DATE 1930\n2 PLAC A", "⚮\u00A01930")]
    // ===== the civil marriage of MacFamilyTree, noted a second time as a marriage which says nothing else =====
    [DataRow("", "1 MRCI\n2 DATE 1900\n2 PLAC A\n1 MARR\n2 DATE 1900\n2 PLAC A\n1 MARR\n2 TYPE RELI\n2 DATE 1900\n2 PLAC A\n1 MARR\n2 DATE 1901\n2 PLAC A",
        "⚭\u00A01900 standesamtlich, ⚭\u00A01900 kirchlich, ⚭\u00A01901")]
    // ===== residences and censuses of the person and the family are one span =====
    [DataRow("1 RESI\n2 DATE 1910\n2 PLAC A\n1 CENS\n2 DATE 1900\n2 PLAC A", "1 RESI\n2 DATE 1925\n2 PLAC A\n1 CENS\n2 DATE 1930\n2 PLAC A",
        "⌂\u00A01900 - 1930")]
    // ===== wandering, work and the order of all entries =====
    [DataRow("1 BURI\n2 DATE 1970\n2 PLAC A\n1 OCCU Müller & <Sohn>\n2 DATE FROM 1910 TO 1915\n2 PLAC A\n1 IMMI\n2 DATE 1906\n2 PLAC A\n1 EMIG\n2 DATE 1905\n2 PLAC A\n1 DEAT\n2 DATE 1969\n2 PLAC A\n1 BIRT\n2 DATE 1890\n2 PLAC A", "",
        "*\u00A01890, →\u00A01905 Auswanderung, ←\u00A01906 Einwanderung, ⚒︎\u00A01910 - 1915 Müller &amp; &lt;Sohn&gt;, †\u00A01969, ⚰︎\u00A01970")]
    public async Task The_popup_tells_these_events(string individualEvents, string familyEvents, string expected)
    {
        var adapter = await UnitTestHelper.ReadAdapterAsync(individualEvents, familyEvents);
        var familyTree = UnitTestHelper.CreateFamilyTree(adapter.Individuals.Single());
        var collector = new MigrationCollector(adapter);
        var points = collector.GetMigrationPoints(collector.GetPersonEvents(familyTree));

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
