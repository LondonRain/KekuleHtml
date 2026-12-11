// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Globalization;
using System.Text;

namespace KekuleHtml.Tests;

/// <summary>
/// <para>
/// Tests the one rule that the baptism stands in for missing details of the birth, everywhere it is applied: the dates
/// next to a name (<see cref="GedcomRecordExtensions.GetFormattedDates"/>), the statistics of a generation
/// (<see cref="FamilyTree.CreateFamilyTree"/>) and the points of the map and the research focus
/// (<see cref="MigrationCollector.GetMigrationPoints"/>).
/// </para>
/// <para>
/// Every case is a made-up GEDCOM file with a single person, read the same way as a real one. The date format depends
/// on the culture, so both cultures are pinned to de-DE.
/// </para>
/// </summary>
[TestClass]
public sealed class BaptismFallbackTests
{
    #region Setup

    /// <summary>
    /// Pins culture and UI culture to German before each test.
    /// </summary>
    [TestInitialize]
    public void PinCulture()
    {
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
    }

    #endregion

    #region Tests

    // Which event counts as the baptism: CHR, else BAPM. The christening of an adult (CHRA) and a blessing (BLES) are none.
    [TestMethod]
    [DataRow("1 CHR\n2 DATE 1901", "1901")]
    [DataRow("1 BAPM\n2 DATE 1902", "1902")]
    [DataRow("1 CHR\n2 DATE 1901\n1 BAPM\n2 DATE 1902", "1901")]
    [DataRow("1 BAPM\n2 DATE 1902\n1 CHR\n2 DATE 1901", "1901")]
    [DataRow("1 CHRA\n2 DATE 1920", null)]
    [DataRow("1 BLES\n2 DATE 1901", null)]
    public async Task The_christening_counts_before_the_baptism(string events, string? expectedYear)
    {
        var person = await ReadPersonAsync(events);

        var year = person.GetBaptism()?.Date.DateString;

        Assert.AreEqual(expectedYear, year);
    }

    // "~" marks a date of baptism, it only shows without a date of birth. A no-break space follows each symbol.
    [TestMethod]
    [DataRow("1 BIRT\n2 DATE 1 FEB 1900\n1 CHR\n2 DATE 3 FEB 1900", "* 01.02.1900")]
    [DataRow("1 CHR\n2 DATE 3 FEB 1900", "~ 03.02.1900")]
    [DataRow("1 BIRT\n2 PLAC Alpha\n1 BAPM\n2 DATE 3 FEB 1900", "~ 03.02.1900")]
    [DataRow("1 CHR\n2 DATE 3 FEB 1900\n1 DEAT\n2 DATE 4 MAR 1970", "~ 03.02.1900 – † 04.03.1970")]
    [DataRow("1 CHR\n2 PLAC Beta\n1 DEAT\n2 DATE 4 MAR 1970", "† 04.03.1970")]
    public async Task The_date_of_baptism_stands_in_for_a_missing_date_of_birth(string events, string expected)
    {
        var person = await ReadPersonAsync(events);

        Assert.AreEqual(expected, person.GetFormattedDates());
    }

    [TestMethod]
    [DataRow("1 BIRT\n2 DATE 1900\n1 CHR\n2 DATE 1901", 1900)]
    [DataRow("1 CHR\n2 DATE 1901", 1901)]
    [DataRow("1 BIRT\n2 PLAC Alpha\n1 BAPM\n2 DATE 1902", 1902)]
    [DataRow("1 CHR\n2 PLAC Beta", null)]
    public async Task The_statistics_count_the_year_of_baptism_without_a_year_of_birth(string events, int? expected)
    {
        var familyTree = CreateFamilyTree(await ReadPersonAsync(events));

        Assert.AreEqual(expected, familyTree.Generations.Single().BirthMinYear);
    }

    // The expected points read "origin year place", "[birthplace]" marks those which the switch for birthplaces shows.
    [TestMethod]
    // ===== the birth is a point: the baptism is an event of its own =====
    [DataRow("1 BIRT\n2 DATE 1900\n2 PLAC Alpha",
        "Birth 1900 Alpha [birthplace]")]
    [DataRow("1 BIRT\n2 DATE 1900\n2 PLAC Alpha\n1 CHR\n2 DATE 1901\n2 PLAC Beta",
        "Birth 1900 Alpha [birthplace] | Baptism 1901 Beta")]
    [DataRow("1 BIRT\n2 DATE 1900\n2 PLAC Alpha\n1 CHR\n2 DATE 1900\n2 PLAC Alpha",
        "Birth 1900 Alpha [birthplace] | Baptism 1900 Alpha")]
    [DataRow("1 BIRT\n2 DATE 1900\n2 PLAC Alpha\n1 CHR\n2 PLAC Beta",
        "Birth 1900 Alpha [birthplace]")]
    // ===== the birth is no point, because its place or its year is missing: the baptism takes its place as a whole =====
    [DataRow("1 CHR\n2 DATE 1901\n2 PLAC Beta",
        "Baptism 1901 Beta [birthplace]")]
    [DataRow("1 BIRT\n2 DATE 1900\n1 CHR\n2 DATE 1901\n2 PLAC Beta",
        "Baptism 1901 Beta [birthplace]")]
    [DataRow("1 BIRT\n2 PLAC Alpha\n1 CHR\n2 DATE 1901\n2 PLAC Beta",
        "Baptism 1901 Beta [birthplace]")]
    // ===== the baptism is no point either: nothing takes the place of the birth =====
    [DataRow("1 BIRT\n2 DATE 1900\n1 CHR\n2 PLAC Beta", "")]
    [DataRow("1 BIRT\n2 PLAC Alpha\n1 CHR\n2 DATE 1901", "")]
    [DataRow("1 CHR\n2 PLAC Beta", "")]
    [DataRow("1 BIRT\n2 PLAC Alpha", "")]
    public async Task The_baptism_adds_these_points_to_the_map(string events, string expected)
    {
        var familyTree = CreateFamilyTree(await ReadPersonAsync(events));
        var collector = new MigrationCollector(await ReadAdapterAsync(events));

        var points = collector.GetMigrationPoints(familyTree);
        var birthplaces = MigrationCollector.SelectBirthplaces(points);

        var described = points.Select(p => $"{p.PointOrigin} {p.YearFrom} {p.PlaceName}{(birthplaces.Contains(p) ? " [birthplace]" : string.Empty)}");

        Assert.AreEqual(expected, string.Join(" | ", described));
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The family tree which consists of <paramref name="person"/> alone, as the proband.
    /// </summary>
    private static FamilyTree CreateFamilyTree(GedcomIndividualRecord person)
    {
        return FamilyTree.CreateFamilyTree([new Person { KekuleNumber = 1, GedcomRecord = person, Colour = MaryHillColour.Blue }]);
    }

    /// <summary>
    /// The person with the GEDCOM lines <paramref name="events"/>.
    /// </summary>
    private static async Task<GedcomIndividualRecord> ReadPersonAsync(string events) => (await ReadAdapterAsync(events)).Individuals.Single();

    /// <summary>
    /// Reads a GEDCOM file with a single person, who has the GEDCOM lines <paramref name="events"/>.
    /// </summary>
    private static async Task<GedcomAdapter> ReadAdapterAsync(string events)
    {
        var gedcom = $"""
            0 HEAD
            1 GEDC
            2 VERS 5.5.1
            2 FORM LINEAGE-LINKED
            1 CHAR UTF-8
            0 @I1@ INDI
            1 NAME Anna /Test/
            {events}
            0 TRLR
            """;

        var directory = Directory.CreateTempSubdirectory("kekulehtml-tests-");

        try
        {
            var path = Path.Combine(directory.FullName, "test.ged");
            await File.WriteAllTextAsync(path, gedcom, new UTF8Encoding(false));

            return new GedcomAdapter(path);
        }
        finally
        {
            directory.Delete(true);
        }
    }

    #endregion
}
