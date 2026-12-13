// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Globalization;
using System.Text;

namespace KekuleHtml.Tests;

/// <summary>
/// What several test classes need: the culture a test runs in and a made-up GEDCOM file, read the same way as a real one.
/// </summary>
internal static class UnitTestHelper
{
    /// <summary>
    /// Pins culture and UI culture to <paramref name="name"/>. The date format and the translated words depend on them, so this makes
    /// the expected strings of a test deterministic.
    /// </summary>
    public static void PinCulture(string name = "de-DE")
    {
        CultureInfo.CurrentCulture = new CultureInfo(name);
        CultureInfo.CurrentUICulture = new CultureInfo(name);
    }

    /// <summary>
    /// Reads a GEDCOM file with a single person, who has the GEDCOM lines <paramref name="individualEvents"/> and is a spouse in a family
    /// with the lines <paramref name="familyEvents"/>.
    /// </summary>
    public static async Task<GedcomAdapter> ReadAdapterAsync(string individualEvents, string familyEvents = "")
    {
        var gedcom = $"""
            0 HEAD
            1 GEDC
            2 VERS 5.5.1
            2 FORM LINEAGE-LINKED
            1 CHAR UTF-8
            0 @I1@ INDI
            1 NAME Anna /Test/
            1 FAMS @F1@
            {individualEvents}
            0 @F1@ FAM
            1 WIFE @I1@
            {familyEvents}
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

    /// <summary>
    /// The family tree which consists of <paramref name="person"/> alone, as the proband.
    /// </summary>
    public static FamilyTree CreateFamilyTree(GedcomIndividualRecord person)
    {
        return FamilyTree.CreateFamilyTree([new Person { KekuleNumber = 1, GedcomRecord = person, Colour = MaryHillColour.Blue }]);
    }
}
