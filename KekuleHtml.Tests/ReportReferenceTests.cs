// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace KekuleHtml.Tests;

/// <summary>
/// <para>
/// Guards the names which the generated HTML file, its scripts and its links have to agree on. A script that looks up an id
/// nobody wrote, or a link to a section that is not rendered, fails silently in the browser: the map stays empty, the button does nothing.
/// </para>
/// <para>
/// The tests generate a real report from a small made-up family tree in which every section appears, so they hold no matter
/// whether the scripts live in <see cref="HtmlWriter"/> or in files of their own.
/// </para>
/// </summary>
[TestClass]
public sealed partial class ReportReferenceTests
{
    /// <summary>
    /// The place of every birth in <see cref="_Gedcom"/> except Anna's. It has coordinates, so the migration map is rendered.
    /// </summary>
    private const string PLACE = """
2 PLAC Alpha
3 MAP
4 LATI N10.0
4 LONG E10.0
""";

    /// <summary>
    /// A place name full of characters which break a script that is put together by hand: both kinds of quotes, a backslash,
    /// an ampersand and the end of a script element. The umlaut has to arrive as it is, without an entity or an escape sequence.
    /// </summary>
    private const string AWKWARD_NAME = "O'Brien \"Quoted\" & Back\\Slash Zürich </script><b>";

    /// <summary>
    /// The place of Anna's birth, named <see cref="AWKWARD_NAME"/>.
    /// </summary>
    private const string AWKWARD_PLACE = $"""
2 PLAC {AWKWARD_NAME}
3 MAP
4 LATI N20.0
4 LONG E20.0
""";

    /// <summary>
    /// A made-up family tree of three generations, so all sections of the report appear.
    /// Kekule numbers: 1 Anna, 2 Bert, 3 Clara, 4 Dieter, 5 Emma, 6 Franz, 7 Gerda.
    /// </summary>
    private static readonly string _Gedcom = $$"""
0 HEAD
1 GEDC
2 VERS 5.5.1
2 FORM LINEAGE-LINKED
1 CHAR UTF-8
0 @I1@ INDI
1 NAME Anna /Test/
1 BIRT
2 DATE 1 JAN 1950
{{AWKWARD_PLACE}}
1 FAMC @F1@
0 @I2@ INDI
1 NAME Bert /Test/
1 BIRT
2 DATE 1 JAN 1920
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1990
1 FAMS @F1@
1 FAMC @F2@
0 @I3@ INDI
1 NAME Clara /Muster/
1 BIRT
2 DATE 1 JAN 1925
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1995
1 FAMS @F1@
1 FAMC @F3@
0 @I4@ INDI
1 NAME Dieter /Test/
1 BIRT
2 DATE 1 JAN 1890
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1960
1 FAMS @F2@
0 @I5@ INDI
1 NAME Emma /Alt/
1 BIRT
2 DATE 1 JAN 1895
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1965
1 FAMS @F2@
0 @I6@ INDI
1 NAME Franz /Muster/
1 BIRT
2 DATE 1 JAN 1893
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1970
1 FAMS @F3@
0 @I7@ INDI
1 NAME Gerda /Neu/
1 BIRT
2 DATE 1 JAN 1898
{{PLACE}}
1 DEAT
2 DATE 1 JAN 1975
1 FAMS @F3@
0 @F1@ FAM
1 HUSB @I2@
1 WIFE @I3@
1 CHIL @I1@
0 @F2@ FAM
1 HUSB @I4@
1 WIFE @I5@
1 CHIL @I2@
0 @F3@ FAM
1 HUSB @I6@
1 WIFE @I7@
1 CHIL @I3@
0 TRLR
""";

    private static string _Html = string.Empty;

    #region Setup

    /// <summary>
    /// Generates the report once for all tests of this class.
    /// </summary>
    [ClassInitialize]
    public static async Task GenerateReport(TestContext context)
    {
        // the texts of the report depend on the culture, which has to be the same on every machine.
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;

        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        CultureInfo.CurrentUICulture = new CultureInfo("en-US");

        var directory = Directory.CreateTempSubdirectory("kekulehtml-tests-");

        try
        {
            var gedcomPath = Path.Combine(directory.FullName, "test.ged");
            await File.WriteAllTextAsync(gedcomPath, _Gedcom, new UTF8Encoding(false), context.CancellationToken);

            var adapter = new GedcomAdapter(gedcomPath);

            // Anna is the only one who is not a spouse in any family.
            var rootPerson = adapter.Individuals.Single(i => !i.SpouseIn.Any());

            var outputPath = await Program.CreateKekuleHtmlAsync(rootPerson, 10, gedcomPath, adapter);

            _Html = await File.ReadAllTextAsync(outputPath, context.CancellationToken);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = uiCulture;

            directory.Delete(true);
        }
    }

    #endregion

    #region Tests

    [TestMethod]
    public void Every_id_looked_up_by_the_scripts_exists_in_the_report()
    {
        var markupIds = ReadMarkupIds();

        // without these the sample tree does not render all sections and the test would prove nothing.
        Assert.Contains("migration", markupIds, "The sample tree has to render the migration map.");
        Assert.Contains("focusCopyButton", markupIds, "The sample tree has to render the research focus.");

        var lookedUp = ReadScriptIds();

        Assert.IsNotEmpty(lookedUp, "No id found in the scripts, the patterns probably no longer match.");

        var missing = lookedUp.Where(id => !markupIds.Contains(id)).ToList();

        Assert.IsEmpty(missing, $"Looked up by a script, but no element has this id:\n{string.Join("\n", missing)}");
    }

    [TestMethod]
    public void Every_anchor_link_points_to_an_existing_id()
    {
        var markupIds = ReadMarkupIds();

        var targets = AnchorRegex().Matches(ReadMarkup())
            .Select(m => m.Groups["id"].Value)
            .Distinct()
            .ToList();

        Assert.IsNotEmpty(targets, "No anchor link found, the pattern probably no longer matches.");

        var missing = targets.Where(id => !markupIds.Contains(id)).ToList();

        Assert.IsEmpty(missing, $"Linked via href=\"#...\", but no element has this id:\n{string.Join("\n", missing)}");
    }

    [TestMethod]
    public void The_map_data_is_json_which_no_place_name_can_break()
    {
        var match = MapDataRegex().Match(_Html);

        Assert.IsTrue(match.Success, "The report has no data block for the map.");

        // a name which ended the element early would cut the json off, and a quote would make it invalid.
        using var document = JsonDocument.Parse(match.Groups["json"].Value);

        var popups = document.RootElement.GetProperty("clusters").EnumerateArray()
            .Select(cluster => cluster.GetProperty("popup").GetString())
            .ToList();

        // map.js inserts the popup as html, so the name arrives escaped for that
        Assert.IsTrue(
            popups.Any(popup => popup!.StartsWith(HtmlHelper.Escape(AWKWARD_NAME) + "<br/>", StringComparison.Ordinal)),
            "The popup of the awkward place is missing or changed.");
    }

    [TestMethod]
    public void Characters_are_written_as_they_are_unless_html_needs_an_entity()
    {
        // the report is utf-8, so an umlaut needs no entity: neither in the markup nor in the data of the map.
        Assert.Contains("Zürich", ReadMarkup(), "The place name is missing in the markup.");
        Assert.Contains("Zürich", MapDataRegex().Match(_Html).Groups["json"].Value, "The place name is missing in the map data.");

        // what is still written as an entity either has a meaning in html or cannot be told from a plain character in the source.
        var allowed = new[] { "&amp;", "&lt;", "&gt;", "&quot;", "&#39;", "&nbsp;", "&#10;" };

        var others = EntityRegex().Matches(ReadMarkup())
            .Select(m => m.Value)
            .Distinct()
            .Where(entity => !allowed.Contains(entity))
            .ToList();

        Assert.IsEmpty(others, $"Written as an entity, though the character could stand as it is:\n{string.Join("\n", others)}");
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The report without the contents of its scripts and stylesheets, only their opening tags stay (the data block of the map
    /// carries an id): what the browser shows. A script may contain markup in a string, which does not count as an element.
    /// </summary>
    private static string ReadMarkup() => ScriptOrStyleRegex().Replace(_Html, "${open}");

    /// <summary>
    /// All ids which elements of the report carry.
    /// </summary>
    private static HashSet<string> ReadMarkupIds()
    {
        return IdRegex().Matches(ReadMarkup())
            .Select(m => m.Groups["id"].Value)
            .ToHashSet();
    }

    /// <summary>
    /// All ids which the inline scripts look up, directly or as the key of a section's print hook.
    /// </summary>
    private static List<string> ReadScriptIds()
    {
        return InlineScriptRegex().Matches(_Html)
            .SelectMany(script => LookupRegex().Matches(script.Groups["code"].Value))
            .Select(m => m.Groups["id"].Value)
            .Distinct()
            .ToList();
    }

    [GeneratedRegex(@"(?<open><(?:script|style)\b[^>]*>).*?</(?:script|style)>", RegexOptions.Singleline)]
    private static partial Regex ScriptOrStyleRegex();

    [GeneratedRegex(@"<script type=""application/json"" id=""migrationData"">(?<json>.*?)</script>", RegexOptions.Singleline)]
    private static partial Regex MapDataRegex();

    [GeneratedRegex(@"&#?\w+;")]
    private static partial Regex EntityRegex();

    [GeneratedRegex(@"\bid=""(?<id>[^""]+)""")]
    private static partial Regex IdRegex();

    [GeneratedRegex(@"\bhref=""#(?<id>[^""]+)""")]
    private static partial Regex AnchorRegex();

    [GeneratedRegex(@"<script>(?<code>.*?)</script>", RegexOptions.Singleline)]
    private static partial Regex InlineScriptRegex();

    [GeneratedRegex(@"getElementById\('(?<id>[^']+)'\)|L\.map\('(?<id>[^']+)'\)|closest\('#(?<id>[\w-]+)'\)|sectionPrintHooks\.(?<id>\w+)\s*=")]
    private static partial Regex LookupRegex();

    #endregion
}
