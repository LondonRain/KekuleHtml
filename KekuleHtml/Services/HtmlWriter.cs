// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace KekuleHtml;

/// <summary>
/// Writes the final HTML file.
/// </summary>
public static class HtmlWriter
{
    #region CSS

    /// <summary>
    /// Generates the CSS rules that depend on the four Mary-Hill line colours from the single colour source (<see cref="MaryHillColourExtensions"/>),
    /// so the hex values live in exactly one place. Injected into <c>report.css</c> in place of its <c>MARYHILL_COLOURS</c> placeholder.
    /// </summary>
    private static string BuildColourCss()
    {
        var sb = new StringBuilder();

        foreach (var (name, colour) in new[]
        {
            ("blue", MaryHillColour.Blue),
            ("green", MaryHillColour.Green),
            ("red", MaryHillColour.Red),
            ("yellow", MaryHillColour.Yellow)
        })
        {
            var hex = colour.ToHex();

            sb.AppendLine($$"""
            .person.{{name}}
            {
                border-color: {{hex}};
            }
            .legendColor.{{name}}
            {
                background: {{hex}};
            }
            """);
        }

        return sb.ToString();
    }

    #endregion

    #region Write

    /// <summary>
    /// Writes the whole report for <paramref name="rootPerson"/> into the html file <paramref name="fileName"/>.
    /// Sections without data, the timeline, the map or the research focus, are left out together with their entries in the table of contents.
    /// </summary>
    public static void Write(
        string fileName,
        GedcomIndividualRecord rootPerson,
        FamilyTree familyTree,
        IEnumerable<MigrationCluster> migrationClusters,
        IEnumerable<ResearchFocusCard> researchFocusCards)
    {
        var html = new StringBuilder();

        html.AppendLine($"""
        <!DOCTYPE html>
        <html lang="{Resources.HtmlLangCode}">
        <head>
        <meta charset="utf-8"/>
        <meta name="generator" content="KekuleHtml {AppOptions.Version}"/>
        <meta name="kekulehtml:url" content="https://github.com/LondonRain/KekuleHtml"/>
        <meta name="kekulehtml:version" content="{AppOptions.Version}"/>
        <meta name="kekulehtml:generated" content="{DateTime.Now.ToString("s")}"/>
        <title>{Resources.HtmlTitle}</title>
        """);

        // the external libraries come first, as the scripts below need them
        html.AppendLine(AssetHelper.Read("externals.html"));

        WriteScript(html, AssetHelper.Read("external-fallback.js"));

        html.AppendLine("<style>");
        html.AppendLine(AssetHelper.Read("report.css", new Dictionary<string, string> { ["MARYHILL_COLOURS"] = BuildColourCss() }));
        html.AppendLine("</style>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");

        // prints a single section via its print button. written before all sections, as the map registers its print preparation there.
        WriteScript(html, AssetHelper.Read("print.js"));

        // the main heading carries the print button for the whole document, which does just what ctrl+p does
        WriteSectionHeading(html, "h1", string.Format(Resources.HtmlHeadingKekuleListFor, rootPerson.GetFormattedName()));

        WriteTableOfContents(html, familyTree, HasTimeline(familyTree), migrationClusters.Any(), researchFocusCards.Any());

        WriteTimelineSvg(html, familyTree);

        WriteMigrationMap(html, familyTree, migrationClusters);

        WriteResearchFocus(html, researchFocusCards);

        // all generations in one wrapper, so the whole list can be printed at once. it has no entry in the table of contents.
        html.AppendLine("<section id=\"ancestorList\">");

        WriteSectionHeading(html, "h2", Resources.HtmlHeadingAncestorList);

        foreach (var generation in familyTree.Generations)
        {
            html.AppendLine($"<section id=\"gen{generation.GenerationNumber}\" style=\"--kekule-number-digits: {GetNumberColumnDigits(generation)};\">");

            // h3 as nested in the ancestor list; it keeps the look of an h2, see .sectionHeading h3
            WriteSectionHeading(html, "h3", $"{generation.ExternalName}: {generation.Description}");

            WriteStatistics(html, generation);

            foreach (var person in generation.Persons)
                WritePerson(html, person);

            html.AppendLine("</section>");
        }

        html.AppendLine("</section>");

        html.AppendLine("""
        </body>
        </html>
        """);

        // the indentation of the lines above does not count, the indenter sets it by the nesting of the elements
        File.WriteAllText(fileName, HtmlIndenter.Format(html.ToString()), Encoding.UTF8);
    }

    /// <summary>
    /// Writes the heading line of a section: the heading itself, the section's own buttons, if any, and the print button every section has.
    /// Also used for the main heading, whose print button prints the whole document, as it is not inside a section.
    /// </summary>
    /// <param name="heading">Plain text, escaped here, as it goes into the heading as well as into the button's aria-label.</param>
    private static void WriteSectionHeading(StringBuilder html, string tag, string heading, string? buttons = null)
    {
        html.AppendLine("<div class=\"sectionHeading\">");
        html.AppendLine($"<{tag}>{HtmlHelper.Escape(heading)}</{tag}>");

        if (buttons != null)
            html.AppendLine(buttons);

        // the print button is the rightmost one in every section.
        // its visible label is the same everywhere, so a screen reader listing all buttons could not tell them apart:
        // the aria-label adds the heading. it starts with the visible label, so voice control ("click print") still finds the button.
        var ariaLabel = HtmlHelper.Escape($"{Resources.HtmlSectionPrint}: {heading}");

        html.AppendLine($"<button type=\"button\" class=\"iconButton printButton\" aria-label=\"{ariaLabel}\"><span class=\"iconLabel\">{Resources.HtmlSectionPrint}</span>");
        // the printer icon is drawn like the copy icon: strokes only, coloured via currentColor so hover can change it.
        // the sheets in the tray and in the output end at the housing as open paths, so nothing has to be covered up
        // and the icon stays correct on any background.
        html.AppendLine(AssetHelper.Read("print-icon.svg"));
        html.AppendLine("</button>");

        html.AppendLine("</div>");
    }

    /// <summary>
    /// Writes the table of contents: the sections that are rendered, then one entry per generation.
    /// </summary>
    private static void WriteTableOfContents(StringBuilder html, FamilyTree familyTree, bool hasTimeline, bool hasMigrationMap, bool hasResearchFocus)
    {
        html.AppendLine("<nav>");
        html.AppendLine($"<h2>{Resources.HtmlHeadingTableOfContents}</h2>");
        html.AppendLine("<ul>");

        // dashboard sections first, in document order; only linked when actually rendered
        if (hasTimeline)
            html.AppendLine($"<li><a href=\"#timeline\">{Resources.HtmlHeadingTimeline}</a></li>");

        if (hasMigrationMap)
            html.AppendLine($"<li><a href=\"#migration\">{Resources.HtmlHeadingMigrationMap}</a></li>");

        if (hasResearchFocus)
            html.AppendLine($"<li><a href=\"#placesAndNames\">{Resources.HtmlHeadingResearchFocus}</a></li>");

        foreach (var generation in familyTree.Generations)
            html.AppendLine($"<li><a href=\"#gen{generation.GenerationNumber}\">{generation.ExternalName}</a></li>");

        html.AppendLine("</ul>");
        html.AppendLine("</nav>");
    }

    /// <summary>
    /// Writes the timeline as an svg: one row per generation, with a grey bar from the first birth to the last death
    /// and a blue bar for the median lifespan, each linked to its generation. Skipped if <see cref="HasTimeline"/> fails.
    /// </summary>
    private static void WriteTimelineSvg(StringBuilder html, FamilyTree familyTree)
    {
        if (!HasTimeline(familyTree))
            return;

        var maxGeneration = familyTree.Generations.Last().GenerationNumber;

        const int leftMargin = 120;
        const int rightMargin = 20;
        const int topMargin = 20;
        const int rowHeight = 26;

        const int chartWidth = 1200;

        var chartHeight = topMargin + ((maxGeneration + 1) * rowHeight) + 40;

        double Scale(int year)
        {
            return leftMargin + (year - familyTree.MinYear) * (chartWidth - leftMargin - rightMargin) / (double)(familyTree.MaxYear - familyTree.MinYear);
        }

        html.AppendLine("<section id=\"timeline\">");
        WriteSectionHeading(html, "h2", Resources.HtmlHeadingTimeline);

        // the viewBox changes nothing on screen, but lets the print stylesheet scale the chart down to the width of the page
        html.AppendLine($"<svg class=\"timeline\" width=\"{chartWidth}\" height=\"{chartHeight}\" viewBox=\"0 0 {chartWidth} {chartHeight}\" xmlns=\"http://www.w3.org/2000/svg\">");

        // --- background lines (every 50 years)

        for (var year = familyTree.MinYear; year <= familyTree.MaxYear; year += 50)
        {
            var x = Scale(year);

            html.AppendLine($"""
            <line
                x1="{x:F0}"
                y1="0"
                x2="{x:F0}"
                y2="{chartHeight - 25}"
                stroke="#e5e7eb"
                stroke-width="1"/>
            """);

            html.AppendLine($"""
            <text
                x="{x:F0}"
                y="{chartHeight - 5}"
                text-anchor="middle">
                {year}
            </text>
            """);
        }

        // --- generations

        foreach (var generation in familyTree.Generations.OrderByDescending(x => x.GenerationNumber))
        {
            var row = maxGeneration - generation.GenerationNumber;

            var y = topMargin + row * rowHeight;

            html.AppendLine($"""
            <text
                x="5"
                y="{y + 10}">
                {generation.ShortName}: {generation.Description}
            </text>
            """);

            // outer bar: whole generation

            int? logicalMaxYear = generation.DeathMaxYear;
            int currentYear = DateTime.Today.Year;

            if (generation.MightStillBeLiving)
            {
                // draw bar up to today if someone might still be alive
                logicalMaxYear = currentYear;
            }
            else if (!logicalMaxYear.HasValue)
            {
                // for older generations that miss a death year, use last birth year for it
                logicalMaxYear = generation.BirthMaxYear;
            }

            // the link around the bars exists only if there is an outer bar: a generation without a birth year has none
            var hasLink = false;

            if (generation.BirthMinYear.HasValue && logicalMaxYear.HasValue)
            {
                var x1 = Scale(generation.BirthMinYear.Value);

                var x2 = Scale(logicalMaxYear.Value);

                html.AppendLine($"<a href=\"#gen{generation.GenerationNumber}\">");
                hasLink = true;

                html.AppendLine($"""
                <rect
                    x="{x1:F0}"
                    y="{y}"
                    width="{Math.Max(1, x2 - x1):F0}"
                    height="12"
                    fill="#d1d5db">
                    <title>{generation.Description}&#10;{string.Format(Resources.HtmlTimelinePeriod, generation.BirthMinYear, logicalMaxYear)}</title>
                </rect>
                """);
            }

            // inner bar: median
            if (generation.BirthMedianYear.HasValue && generation.DeathMedianYear.HasValue)
            {
                var medianX1 = Scale(generation.BirthMedianYear.Value);

                var medianX2 = Scale(generation.DeathMedianYear.Value);

                html.AppendLine($"""
                <rect
                    x="{medianX1:F0}"
                    y="{y}"
                    width="{Math.Max(1, medianX2 - medianX1):F0}"
                    height="12"
                    fill="#2563eb">
                    <title>{generation.Description}&#10;{Resources.HtmlTimelineMedianLifespan}&#10;{generation.BirthMedianYear}-{generation.DeathMedianYear}</title>
                </rect>
                """);
            }

            if (hasLink)
                html.AppendLine("</a>");
        }

        html.AppendLine("</svg>");
        html.AppendLine("</section>");
    }

    /// <summary>
    /// Writes the migration map: the legend with a button per line, the container of the Leaflet map and its data as json for <c>map.js</c>.
    /// Skipped if there are no <paramref name="migrationClusters"/>.
    /// </summary>
    private static void WriteMigrationMap(StringBuilder html, FamilyTree familyTree, IEnumerable<MigrationCluster> migrationClusters)
    {
        if (!migrationClusters.Any())
            return;

        // --- Legend

        // note: the anchor id lives on the <section>; the Leaflet container div below keeps the separate id "migrationMap", so the two must not be merged.
        html.AppendLine("<section id=\"migration\">");
        WriteSectionHeading(html, "h2", Resources.HtmlHeadingMigrationMap);

        // the four family branches, each starting at one grandparent (kekule numbers 4 to 7)
        var branches = new[]
        {
            (Colour: MaryHillColour.Blue, Surname: familyTree.GetPerson(4)?.Surname),
            (Colour: MaryHillColour.Green, Surname: familyTree.GetPerson(5)?.Surname),
            (Colour: MaryHillColour.Red, Surname: familyTree.GetPerson(6)?.Surname),
            (Colour: MaryHillColour.Yellow, Surname: familyTree.GetPerson(7)?.Surname)
        };

        // only branches with places on the map can be shown or hidden
        var shownColours = migrationClusters.Select(c => c.MaryHillColour).ToHashSet();

        html.AppendLine("<div class=\"migrationLegend\">");

        foreach (var branch in branches)
        {
            var name = GetColourName(branch.Colour);
            var dot = $"<span class=\"legendColor {name}\"></span>";
            var surname = HtmlHelper.Escape(branch.Surname);

            // a branch that can be switched becomes a button. the title also names a button whose grandparent is unknown,
            // which shows nothing but its colour dot.
            if (shownColours.Contains(branch.Colour))
            {
                html.AppendLine($"""
                    <button type="button" class="legendItem" data-colour="{name}" aria-pressed="true" title="{HtmlHelper.Escape(Resources.HtmlMapToggleBranches)}">
                        {dot}
                        {surname}
                    </button>
                """);
            }
            else
            {
                html.AppendLine($"""
                    <div class="legendItem">
                        {dot}
                        {surname}
                    </div>
                """);
            }
        }

        html.AppendLine("</div>");

        // --- Map

        html.AppendLine("""
        <div id="migrationMap"></div>
        """);

        // the layers in the order of the legend, each listed in the layer control with the legend's dot and surname.
        // leaflet inserts the label as html, hence the surname is escaped for html.
        var branchData = branches
            .Where(b => shownColours.Contains(b.Colour))
            .Select(b =>
            {
                var name = GetColourName(b.Colour);

                return new
                {
                    colour = name,
                    label = $"<span class=\"legendColor {name}\"></span> {HtmlHelper.Escape(b.Surname)}"
                };
            })
            .ToList();

        var clusterData = new List<object>();

        // draw the small circles on top
        foreach (var cluster in migrationClusters.OrderByDescending(c => c.Count))
        {
            var opacity = GetOpacity(cluster);

            // for circleMarkers this are pixels. so the circle size stays the same, independent of the current zoom level.
            // the formula is somehow arbitrary to get a balance between small and big sized circles while retaining visibility of the
            // tiniest ones and not drawing the largest ones too big, still preserving distinguishability between different sizes.
            // diameter is capped at 100 pixels, smallest possible circles are 14 pixels.
            var radius = Math.Round(Math.Min(3.0 + 4.2 * Math.Sqrt(cluster.Count), 50.0));

            var latitude = cluster.Latitude;
            var longitude = cluster.Longitude;

            // slightly offset overlaying points (only when needed)
            const double offset = 0.002;
            if (migrationClusters.Any(c => c != cluster &&
                                           Math.Abs(c.Latitude - cluster.Latitude) <= offset &&
                                           Math.Abs(c.Longitude - cluster.Longitude) <= offset))
            {
                switch (cluster.MaryHillColour)
                {
                    case MaryHillColour.Blue:
                        latitude += offset;
                        break;
                    case MaryHillColour.Green:
                        latitude -= offset;
                        break;
                    case MaryHillColour.Red:
                        longitude += offset;
                        break;
                    case MaryHillColour.Yellow:
                        longitude -= offset;
                        break;
                    default:
                        throw new InvalidOperationException($"Unexpected colour {cluster.MaryHillColour}!");
                }
            }

            // the popup is read twice: the json below carries it into the script, then map.js inserts it as html.
            // place and person names come straight from the gedcom file, so they are escaped for that second step here,
            // and in DescriptionHtml. quotes or line breaks in them are left to the json.
            var popup = string.Concat(
                $"{HtmlHelper.Escape(cluster.PlaceName)}<br/>",
                $"{string.Format(Resources.HtmlPopupEvents, cluster.Count)}<br/>",
                $"{string.Format(Resources.HtmlPopupPeriod, cluster.MinYear, cluster.MaxYear)}<br/><br/>",
                "<details>",
                $"<summary>{Resources.HtmlPopupDetails}</summary>",
                cluster.DescriptionHtml,
                "</details>");

            clusterData.Add(new
            {
                colour = GetColourName(cluster.MaryHillColour),
                hex = cluster.MaryHillColour.ToHex(),
                latitude,
                longitude,
                radius,
                opacity,
                popup
            });
        }

        // everything the map shows, read by map.js. the browser does not run this element, and the serializer escapes
        // every character which could end it early, so no name from the gedcom file can break out of it.
        var data = new
        {
            toggleTitle = Resources.HtmlMapToggleBranches,
            branches = branchData,
            clusters = clusterData
        };

        html.AppendLine("<script type=\"application/json\" id=\"migrationData\">");
        html.AppendLine(JsonSerializer.Serialize(data, _JsonOptions));
        html.AppendLine("</script>");

        WriteScript(html, AssetHelper.Read("map.js"));
        html.AppendLine("</section>");

        double GetOpacity(MigrationCluster cluster)
        {
            // newest years are the darkest
            const double maxOpacity = 0.8;
            const double minOpacity = 0.1;
            const double scalableOpacity = maxOpacity - minOpacity;

            // calculate colour fade per Mary-Hill colour
            var minYear = migrationClusters.Where(c => c.MaryHillColour == cluster.MaryHillColour).Min(c => c.MinYear);
            var maxYear = migrationClusters.Where(c => c.MaryHillColour == cluster.MaryHillColour).Max(c => c.MinYear);
            int yearRange = maxYear - minYear;

            if (minYear == maxYear)
            {
                return maxOpacity;
            }
            else
            {
                double yearsSinceMinYear = cluster.MinYear - minYear;
                double opacity = Math.Round(yearsSinceMinYear / yearRange * scalableOpacity + minOpacity, 2);
                return opacity;
            }
        }
    }

    /// <summary>
    /// Writes the research focus: the totals, a card per line with its top places and surnames, and the plain-text copy for the clipboard.
    /// Skipped if there are no <paramref name="cards"/>.
    /// </summary>
    private static void WriteResearchFocus(StringBuilder html, IEnumerable<ResearchFocusCard> cards)
    {
        if (!cards.Any())
            return;

        // Size the (shared) name column to the longest place/surname label so it fits without truncation on wide cards
        // On narrow ones the bar's minmax minimum wins and the name truncates.
        var maxLabelLength = cards
            .SelectMany(c => c.TopPlaces.Concat(c.TopSurnames))
            .Select(i => i.Label.Length)
            .DefaultIfEmpty(0)
            .Max();

        // ~0.45em per character (relative to the bar font) plus a little padding; capped in CSS
        var nameColEm = (maxLabelLength * 0.45 + 0.4).ToString("F1", CultureInfo.InvariantCulture);

        html.AppendLine($"<section id=\"placesAndNames\" style=\"--name-col: {nameColEm}em\">");

        // the copy button exists in this section only. like the print button it shows nothing but its icon until hovered.
        // Both icon states live in the markup and are swapped via CSS, so the script needs no icon knowledge.
        // The rear sheet is an open path rather than a second filled rectangle: nothing has to be covered up,
        // which keeps the icon correct on any background. currentColor lets hover and success colour it.
        WriteSectionHeading(html, "h2", Resources.HtmlHeadingResearchFocus, $"""
        <button type="button" id="focusCopyButton" class="iconButton"><span class="iconLabel">{Resources.HtmlFocusCopy}</span>
        {AssetHelper.Read("copy-icon.svg")}
        {AssetHelper.Read("copy-done-icon.svg")}
        </button>
        """);

        // the plain-text twin of this section, kept off-screen and handed to the clipboard on click
        html.AppendLine(
            "<textarea id=\"focusCopySource\" class=\"copySource\" readonly tabindex=\"-1\" aria-hidden=\"true\">" +
            HtmlHelper.Escape(BuildResearchFocusText(cards)) +
            "</textarea>");

        // --- Totals

        // aggregate "total" as a thin strip on top, styled like the map legend
        var total = cards.SingleOrDefault(c => c.IsTotal);
        if (total != null)
        {
            html.AppendLine("<div class=\"focusTotal\">");
            html.AppendLine($"<span class=\"focusTotalLabel\">{Resources.HtmlFocusTotal}</span>");
            html.AppendLine(GetTotals(total));
            html.AppendLine("</div>");
        }

        // --- 4 Cards

        // two cards per line
        html.AppendLine("<div class=\"focusGrid\">");

        foreach (var card in cards.Where(c => !c.IsTotal))
        {
            var colour = card.Colour!.Value.ToHex();

            // header like the map legend: coloured dot + the line's ancestor surname (just the dot if that grandparent is unknown)
            html.AppendLine("<div class=\"focusCard\">");
            html.AppendLine($"<div class=\"focusHeader\"><span class=\"focusDot\" style=\"background:{colour}\"></span>{HtmlHelper.Escape(card.AncestorName)}</div>");

            // totals header (per card)
            html.AppendLine("<div class=\"totalsRow\">");
            html.AppendLine(GetTotals(card));
            html.AppendLine("</div>");

            html.AppendLine("<div class=\"focusList\">");

            // Top places 📍
            html.AppendLine($"<h3>\U0001F4CD {Resources.HtmlFocusTopPlaces}</h3>");
            WriteBars(html, card.TopPlaces, colour);

            // Top Surnames 👥
            html.AppendLine($"<h3>\U0001F465 {Resources.HtmlFocusTopSurnames}</h3>");
            WriteBars(html, card.TopSurnames, colour);

            html.AppendLine("</div>");
            html.AppendLine("</div>");
        }

        html.AppendLine("</div>");
        html.AppendLine("</section>");

        // own script block: the one above belongs to the map and is written before this section
        WriteScript(html, AssetHelper.Read("copy.js"));

        // totals in list order: 📍 places, 👥 surnames, 👤 persons
        static string GetTotals(ResearchFocusCard card) => string.Concat(
            $"<span>\U0001F4CD {Resources.HtmlFocusPlaces} {card.PlaceCount}</span>",
            $"<span>\U0001F465 {Resources.HtmlFocusSurnames} {card.SurnameCount}</span>",
            $"<span>\U0001F464 {Resources.HtmlFocusPersons} {card.PersonCount}</span>");

        static void WriteBars(StringBuilder html, IReadOnlyList<CountedItem> items, string colour)
        {
            if (items.Count == 0)
                return;

            // scale each list to its own maximum, so the top entry always fills the bar
            var max = items.Max(i => i.Count);

            foreach (var item in items)
            {
                // keep a minimum width so a single event/person stays visible
                var percent = max == 0 ? 0 : Math.Max(4, (int)Math.Round(item.Count / (double)max * 100));

                // truncated in a narrow column; the full name is kept in the tooltip
                var label = HtmlHelper.Escape(item.Label);

                html.AppendLine(
                    "<div class=\"barRow\">" +
                    $"<span class=\"barLabel\" title=\"{label}\">{label}</span>" +
                    $"<span class=\"barTrack\"><span class=\"barFill\" style=\"width:{percent}%;background:{colour}\"></span></span>" +
                    $"<span class=\"barValue\">{item.Count}</span>" +
                    "</div>");
            }
        }
    }

    /// <summary>
    /// Builds the plain-text twin of the research-focus section, ready to be put on the clipboard.
    /// </summary>
    private static string BuildResearchFocusText(IEnumerable<ResearchFocusCard> cards)
    {
        var text = new StringBuilder();

        text.AppendLine(Resources.HtmlHeadingResearchFocus);

        var total = cards.SingleOrDefault(c => c.IsTotal);
        if (total != null)
            text.AppendLine(GetHeadline(Resources.HtmlFocusTotal, total));

        foreach (var card in cards.Where(c => !c.IsTotal))
        {
            text.AppendLine();
            text.AppendLine(GetHeadline(card.AncestorName, card));

            AppendRanking(text, $"\U0001F4CD {Resources.HtmlFocusTopPlaces}", card.TopPlaces);
            AppendRanking(text, $"\U0001F465 {Resources.HtmlFocusTopSurnames}", card.TopSurnames);
        }

        return text.ToString().TrimEnd();

        // the card's headline, e.g. "KENNEDY - places 7, family names 2, persons 9" (each with its emoji).
        // Falls back to the bare figures when that grandparent is unknown, just like the card shows only its colour dot then.
        static string GetHeadline(string? name, ResearchFocusCard card)
        {
            var figures = string.Join(
                ", ",
                $"\U0001F4CD {Resources.HtmlFocusPlaces} {card.PlaceCount}",
                $"\U0001F465 {Resources.HtmlFocusSurnames} {card.SurnameCount}",
                $"\U0001F464 {Resources.HtmlFocusPersons} {card.PersonCount}");

            return string.IsNullOrEmpty(name)
                ? figures
                : $"{name} – {figures}";
        }

        // an empty ranking is skipped entirely, heading included - the HTML omits it as well.
        // the heading needs no colon: its emoji already sets it apart from the indented entries below.
        static void AppendRanking(StringBuilder text, string heading, IReadOnlyList<CountedItem> items)
        {
            if (items.Count == 0)
                return;

            text.AppendLine(heading);

            foreach (var item in items)
                text.AppendLine($"  {item.Label} ({item.Count})");
        }
    }

    /// <summary>
    /// Gets the number of digits the column for the Kekule numbers of a whole generation has room for.
    /// </summary>
    /// <remarks>
    /// The CSS turns this into a width in <c>ch</c>, which fits in any font as the digits are tabular (see <c>.number</c>).
    /// The digit count of the largest number in the generation is snapped to a small set of tiers, so the name column of the
    /// earlier generations lines up while wide ones stop overlapping the name. 20 digits cover the maximum (generation 63, ulong.MaxValue).
    /// </remarks>
    private static int GetNumberColumnDigits(Generation generation)
    {
        var maxNumber = generation.Persons.Count == 0
            ? 0UL
            : generation.Persons.Max(person => person.KekuleNumber);

        var digits = maxNumber.ToString(CultureInfo.InvariantCulture).Length;

        return digits switch
        {
            <= 10 => 10,
            <= 13 => 13,
            <= 16 => 16,
            _ => 20,
        };
    }

    /// <summary>
    /// Writes the statistics of a <paramref name="generation"/>: the number of persons and how many are missing, and the ranges, averages and medians of the years.
    /// </summary>
    private static void WriteStatistics(StringBuilder html, Generation generation)
    {
        // ulong, as an int overflows from generation 31 on
        var theoreticalCount = (ulong)Math.Pow(2, generation.GenerationNumber);

        var missing = theoreticalCount - (ulong)generation.Count;

        html.AppendLine("<div class=\"stats\">");

        html.Append($"<span class=\"label\">{Resources.HtmlStatsPeople}</span>{generation.Count}");

        if (missing > 0)
            html.Append($" {string.Format(Resources.HtmlStatsMissing, missing)}");

        html.AppendLine("<br/>");

        if (generation.BirthMinYear.HasValue && generation.BirthMaxYear.HasValue)
            html.AppendLine($"<span class=\"label\">{Resources.HtmlStatsBirths}</span>{generation.BirthMinYear} - {generation.BirthMaxYear}<br/>");

        if (generation.DeathMinYear.HasValue && generation.DeathMaxYear.HasValue)
            html.AppendLine($"<span class=\"label\">{Resources.HtmlStatsDeaths}</span>{generation.DeathMinYear} - {generation.DeathMaxYear}<br/>");

        if (generation.BirthAverageYear.HasValue && generation.DeathAverageYear.HasValue)
            html.AppendLine($"<span class=\"label\">{Resources.HtmlStatsAverage}</span>{generation.BirthAverageYear} - {generation.DeathAverageYear}<br/>");

        if (generation.BirthMedianYear.HasValue && generation.DeathMedianYear.HasValue)
            html.AppendLine($"<span class=\"label\">{Resources.HtmlStatsMedian}</span>{generation.BirthMedianYear} - {generation.DeathMedianYear}<br/>");

        html.AppendLine("</div>");
    }

    /// <summary>
    /// Writes one line of the ancestor list: the Kekule number, the name, the dates of the first occurrence and the links to the other occurrences.
    /// </summary>
    private static void WritePerson(StringBuilder html, Person entry)
    {
        var cssClass = entry.Colour.ToString().ToLowerInvariant();

        html.AppendLine($"<div class=\"person {cssClass}\" id=\"p_{entry.KekuleNumber}\">");

        html.AppendLine($"<span class=\"number\">{entry.KekuleNumber}</span>");

        html.Append(HtmlHelper.Escape(entry.FormattedName));

        // only the first occurrence carries the dates; later occurrences ("Ahnenschwund") just cross-link.
        if (!entry.IsDuplicate)
        {
            var dates = entry.FormattedDates;

            if (!string.IsNullOrWhiteSpace(dates))
                html.Append($" <span class=\"dates\">({HtmlHelper.Escape(dates)})</span>");
        }

        // cross-link every occurrence of the same individual to all the others ("Ahnenschwund").
        if (entry.HasDuplicates)
        {
            var links = string.Join(
                ", ",
                entry.Occurrences.Where(number => number != entry.KekuleNumber)
                                 .Select(number => $"<a href=\"#p_{number}\">{number}</a>"));

            html.Append($" <span class=\"duplicateNote\">{string.Format(Resources.HtmlDuplicateSeeNumber, links)}</span>");
        }

        html.AppendLine();
        html.AppendLine("</div>");
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The data block of the map is indented, so it stays readable in the page source. Characters are written as they are, the report is utf-8.
    /// Still escaped are those which could end the script element or break markup (less-than, greater-than, ampersand and quotes),
    /// and what this encoder cannot write as it is, like characters beyond the basic multilingual plane.
    /// </summary>
    private static readonly JsonSerializerOptions _JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    /// <summary>
    /// Writes <paramref name="script"/> into a script element of its own.
    /// </summary>
    private static void WriteScript(StringBuilder html, string script)
    {
        html.AppendLine("<script>");
        html.AppendLine(script);
        html.AppendLine("</script>");
    }

    /// <summary>
    /// A timeline can only be drawn with at least one generation and a known year range.
    /// The table of contents uses the same check so it never links to a section that was skipped.
    /// </summary>
    private static bool HasTimeline(FamilyTree familyTree) => familyTree.Generations.Count != 0 && familyTree.MinYear != 0 && familyTree.MaxYear != 0;

    /// <summary>
    /// The lowercase name of a colour, as used for the CSS classes and the map layers (e.g. <c>blue</c>).
    /// </summary>
    private static string GetColourName(MaryHillColour colour) => colour.ToString().ToLowerInvariant();

    #endregion
}