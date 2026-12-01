// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using KekuleHtml.Extensions;
using KekuleHtml.Models;
using KekuleHtml.Properties;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;

namespace KekuleHtml.Services;

/// <summary>
/// Writes the final HTML file.
/// </summary>
public static class HtmlWriter
{
    #region CSS

    // internal, so the unit tests can check the versions and hashes of the external libraries.
    internal const string CSS = """
<link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css"
     integrity="sha256-p4NxAoJBhIIN+hmNHrzRCf9tD/miZyoHS5obTRR9BMY="
     crossorigin=""/>
<link rel="stylesheet" href="https://unpkg.com/leaflet.fullscreen@5.3.3/dist/Control.FullScreen.css"
     integrity="sha256-00uVBwpUWoFTANYpjnprD2T1iCX7RowwV4hz+XLYpMw="
     crossorigin=""/>
 <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"
     integrity="sha256-20nQCchB9co0qIjJZRGuk2/Z9VM+kNiyxNV1lvTlZBo="
     crossorigin=""></script>
<script src="https://unpkg.com/leaflet.fullscreen@5.3.3/dist/Control.FullScreen.umd.js"
     integrity="sha256-76nJS+hRncotlJSYGPCYqK1sdV0PH6ZgvifqNus3K/w="
     crossorigin=""></script>
<script>
// "save page as -> complete" in chrome/firefox stores the files above next to the page, but keeps integrity and
// crossorigin. a page opened via file:// cannot make cors requests, so both attributes block these local copies
// and the map breaks. load them again without the two attributes. the cdn urls of the generated page never start
// with file: and stay protected by their hash.
document.querySelectorAll('link[integrity], script[integrity]').forEach(function(blocked)
{
    const url = blocked.href || blocked.src;
    if (!url.startsWith('file:'))
        return;

    // document.write keeps the order, so both scripts have run before the map script.
    // note: no quote directly after src= or href=, the unit tests would take this for another external file.
    document.write(blocked.tagName === 'LINK'
        ? '<link rel="stylesheet" href=' + JSON.stringify(url) + '>'
        : '<script src=' + JSON.stringify(url) + '><\/script>');

    // otherwise a copy saved again would keep the blocked tag as well.
    blocked.remove();
});
</script>
<style>
body {
    /* the font of every system's own user interface (Segoe UI on windows, San Francisco on apple devices, Roboto on android),
       so nothing has to be loaded. the only place naming a font: everything else inherits it, see below. */
    font-family: system-ui, -apple-system, "Segoe UI", Roboto, sans-serif;
    margin: 2rem auto;
    max-width: 1200px;
    line-height: 1.4;
    /* enable background printing. makes sure that Mary-Hill colour legend circles will always be printed. */
    -webkit-print-color-adjust:exact !important;
    print-color-adjust:exact !important;
}
/* buttons do not take the page's font by default, and leaflet sets its own for the whole map (popups, attribution, layer control).
   leaflet's zoom buttons and the popup's close button keep their own, they set it for those glyphs on purpose. */
button,
.leaflet-container
{
    font-family: inherit;
}
/* general styling */
h1 {
    margin-bottom: 1rem;
}
h2 {
    margin-top: 2rem;
}

/* table of contents */
nav {
    margin-bottom: 2rem;
}
nav ul {
    columns: 3;
    padding-left: 1rem;
}
nav li {
    margin-bottom: 0.25rem;
}
/* make sure that links won't be ugly when printed and visited */
a {
    text-decoration: none;
    color: blue;
}
a:hover {
    text-decoration: underline;
}

/* generational information */
.stats {
    margin-bottom: 1rem;
    color: #555;
}
.label {
    display: inline-block;
    width: 100px;
}
/* when printing avoid page breaks within the listing of one generation */
section {
    page-break-inside: avoid;
}
/* the wrapper around all generations is far longer than a page, so it has to be allowed to break */
#ancestorList {
    page-break-inside: auto;
}

/* single person entries */
.person {
    padding: 4px 8px;
    margin: 2px 0;
    border-left: 8px solid;
}
/* Mary-Hill line colours are generated from a single source, see BuildColourCss() */
/*__MARYHILL_COLOURS__*/
.number {
    display: inline-block;
    /* room for as many digits as set on the enclosing <section> (see GetNumberColumnDigits), plus a gap before the name.
       1ch is the width of a zero in the font actually used, and tabular figures make every digit just as wide,
       so the column fits in whatever font the system provides. */
    width: calc(var(--kekule-number-digits, 10) * 1ch + 0.5em);
    font-weight: bold;
    font-variant-numeric: tabular-nums;
}
.dates {
    color: #555;
}
.duplicate-note {
    color: #888;
    font-style: italic;
}

/* styling of the timeline svg region */
.timeline {
    margin-bottom: 2rem;
    border: 1px solid #ddd;
    background: white;
}
.timeline text {
    font-size: 11px;
}

/* styling of the map */
#migrationMap
{
    width: 100%;
    height: 700px;
    margin-bottom: 2rem;
    border: 1px solid #ddd;
}
/* while the map is prepared for printing on its own, the section takes the size of an A4 landscape page, so leaflet lays out
   exactly what goes on paper. a css pixel is 1/96 inch when printed: A4 landscape is 1123 x 794 px, less 0.5in browser margins
   (48px, firefox's default; chrome's are smaller) that leaves 1027 x 698 px, less the body margin (32px) and a little slack.
   other paper sizes can be fitted via the scaling of the print dialog.
   the map gets whatever height the legend leaves, so a legend wrapping onto two lines cannot push it onto a second page.
   fixed pixels on purpose: leaflet measures the container on screen, and the print layout has to keep that very size. */
#migration.mapPrint
{
    display: flex;
    flex-direction: column;
    height: 660px;
}
/* not printed anyway (see the print rules), and it must not take room from the map while leaflet measures it */
#migration.mapPrint > .sectionHeading
{
    display: none;
}
#migration.mapPrint #migrationMap
{
    flex: 1;
    min-height: 0;

    width: 1020px;
    height: auto;
    margin: 0 auto;
}
.migrationLegend
{
    display: flex;
    flex-wrap: wrap;
    gap: 1rem;
    margin-bottom: 1rem;
    padding: 0.75rem;

    border: 1px solid #ddd;
    border-radius: 6px;

    background: #fafafa;
}
.legendItem
{
    display: flex;
    align-items: center;
    gap: 0.5rem;

    font-size: 0.95rem;
}
.legendColor
{
    width: 16px;
    height: 16px;

    border-radius: 50%;

    border: 1px solid #666;

    display: inline-block;
}
/* .legendColor.blue/.green/.red/.yellow backgrounds are generated, see BuildColourCss() */
/* a branch with places on the map can be shown or hidden via its legend entry. the button looks just like the other entries,
   the negative margin gives the hover background some room without moving anything. */
button.legendItem
{
    margin: -0.15rem -0.4rem;
    padding: 0.15rem 0.4rem;

    border: none;
    border-radius: 4px;

    background: none;
    color: inherit;
    line-height: inherit;

    cursor: pointer;
}
button.legendItem:hover
{
    background: #eee;
}
button.legendItem[aria-pressed="false"]
{
    opacity: 0.4;
}
/* the layer control lists the branches just like the legend */
.leaflet-control-layers
{
    font-size: 0.95rem;
}
.leaflet-control-layers .legendColor
{
    vertical-align: middle;
}
/* leaflet draws the collapsed layer control larger than the zoom buttons. it gets their size here (leaflet-bar a),
   with or without the touch layout. */
.leaflet-control-layers-toggle
{
    width: 26px;
    height: 26px;
    background-size: 18px 18px;
}
.leaflet-touch .leaflet-control-layers-toggle
{
    width: 30px;
    height: 30px;
    background-size: 20px 20px;
}

/* research focus dashboard */

/* every section heading shares its line with the section's buttons, so the buttons need no line of their own */
.sectionHeading
{
    display: flex;
    align-items: center;
    gap: 0.25rem;

    /* the bottom margin an h2 would contribute itself (browser default 0.83em at 1.5rem font size).
       it lives here because the heading inside this flex row has none - flex items do not collapse margins,
       so leaving it on the heading would make this row taller and push the buttons below the heading's centre. */
    margin: 2rem 0 calc(0.83 * 1.5rem);
}
.sectionHeading h1,
.sectionHeading h2,
.sectionHeading h3
{
    /* margins moved to the flex container above, so the buttons stay on the heading's centre line.
       the auto margin pushes the buttons to the far right of the line, flush with the content below;
       together with the gap the padding keeps the former 1rem distance between heading and buttons. */
    margin: 0 auto 0 0;
    padding-right: 0.75rem;
}
/* the generations are nested in the ancestor list and therefore h3, but keep the size they had as h2 */
.sectionHeading h3
{
    font-size: 1.5em;
}
/* the line of the main heading, the only one directly in the body: the margins of the h1 itself
   (browser default 0.67em at 2rem font size on top, 1rem below as set for h1 above) */
body > .sectionHeading
{
    margin: calc(0.67 * 2rem) 0 1rem;
}

/* the interactive controls of the document: flat icons, no frame, no background of their own */
.iconButton
{
    /* anchors the absolutely positioned label */
    position: relative;

    flex: none;

    display: inline-flex;
    align-items: center;
    justify-content: center;

    width: 2rem;
    height: 2rem;
    padding: 0;

    border: none;
    border-radius: 50%;

    background: none;

    color: #555;

    cursor: pointer;

    transition: background 0.15s ease, color 0.15s ease;
}
/* no outline reset: the browser's focus ring follows the border-radius on its own */
.iconButton:hover
{
    background: #f0f0f0;
    color: #222;
}
.icon
{
    width: 1.25rem;
    height: 1.25rem;
}
/* the label is taken out of the flow entirely, so neither the icon nor the heading moves when it appears */
.iconLabel
{
    position: absolute;
    right: 100%;
    margin-right: 0.4rem;

    /* the label of the rightmost button slides over its neighbour, so it brings its own background */
    z-index: 1;
    padding: 0 0.25rem;
    border-radius: 3px;
    background: white;

    opacity: 0;
    transform: translateX(0.35rem);

    white-space: nowrap;
    pointer-events: none;

    color: inherit;
    font-size: 0.95rem;

    transition: opacity 0.15s ease, transform 0.15s ease;
}
.iconButton:hover .iconLabel,
.iconButton:focus-visible .iconLabel
{
    opacity: 1;
    transform: translateX(0);
}
/* copy success: the icon becomes a check mark and turns green for a second */
.copyIconDone
{
    display: none;
}
.iconButton.copied
{
    color: #2E7D32;
}
.iconButton.copied .copyIconCopy
{
    display: none;
}
.iconButton.copied .copyIconDone
{
    display: block;
}
@media (prefers-reduced-motion: reduce)
{
    .iconLabel,
    .iconButton:hover .iconLabel,
    .iconButton:focus-visible .iconLabel
    {
        transform: none;
    }
}

/* holds the plain-text version of the whole section. it must stay selectable for the
   execCommand fallback, so it is moved off-screen rather than hidden with display:none. */
.copySource
{
    position: fixed;
    top: 0;
    left: -9999px;

    opacity: 0;
}

/* aggregate "total" as a thin strip on top, styled like the map legend */
.focusTotal
{
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 0.4rem 1.5rem;

    margin-bottom: 1rem;
    padding: 0.6rem 0.75rem;

    border: 1px solid #ddd;
    border-radius: 6px;

    background: #fafafa;

    color: #555;
    font-size: 0.95rem;
}
.focusTotalLabel
{
    color: inherit;
    font-weight: bold;
}
.focusGrid
{
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 1rem;
    margin-bottom: 2rem;
}
.focusCard
{
    padding: 0.6rem;

    border: 1px solid #ddd;
    border-radius: 6px;

    background: #fafafa;

    /* keep a card together when printing */
    page-break-inside: avoid;
}
.focusHeader
{
    display: flex;
    align-items: center;
    gap: 0.4rem;

    margin-bottom: 0.4rem;

    font-weight: bold;
    font-size: 1rem;
}
.focusDot
{
    flex: none;

    width: 14px;
    height: 14px;

    border-radius: 50%;
    border: 1px solid #666;

    display: inline-block;
}
.totalsRow
{
    display: flex;
    flex-wrap: wrap;
    gap: 0.15rem 0.6rem;

    margin-bottom: 0.4rem;
    padding-bottom: 0.4rem;

    border-bottom: 1px solid #e5e7eb;

    color: #555;
    font-size: 0.8rem;
}
.focusList h3
{
    margin: 0.5rem 0 0.25rem;
    font-size: 0.85rem;
}
.barRow
{
    display: grid;
    /* name column sized to the longest label (--name-col, set on the section), but the bar always
       keeps at least its minmax minimum; the name truncates if space runs short */
    grid-template-columns: minmax(0, var(--name-col, 9rem)) minmax(6rem, 1fr) 2rem;
    align-items: center;
    gap: 0.4rem;

    margin: 2px 0;
    font-size: 0.82rem;
}
.barLabel
{
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}
.barTrack
{
    height: 12px;
    overflow: hidden;

    background: #e5e7eb;
    border-radius: 3px;
}
.barFill
{
    display: block;
    height: 100%;
    min-width: 2px;

    border-radius: 3px;
}
.barValue
{
    text-align: right;
    color: #555;
    font-variant-numeric: tabular-nums;
}

/* the collapsible details with text about its persons. make sure that list with persons is condensed.
   the line-height must not go below 1, otherwise a person entry that is long enough to wrap overlaps its own next line. */
details
{
font-size: smaller;
line-height: 1.2;
}
details ul
{
margin-block-start: 0rem;
padding-left: 1rem;
}
/* the popup width follows its content up to maxWidth. beyond that lines wrap,
   so a single overlong name or place must not be able to spill out of the popup sideways. */
.leaflet-popup-content
{
overflow-wrap: anywhere;
}

/* controls are meaningless on paper */
@media print
{
    .iconButton,
    .copySource,
    .leaflet-control-zoom,
    .leaflet-control-zoom-fullscreen,
    .leaflet-control-layers
    {
        display: none;
    }

    /* a hidden branch is missing on the printed map, so its legend entry goes as well */
    button.legendItem[aria-pressed="false"]
    {
        display: none;
    }
}

/* printing a single section via its print button. the button's script marks the body, the section and - for a generation -
   the ancestor list around it. ctrl+p marks nothing, so it keeps printing the whole document as before. */
@media print
{
    @page landscape
    {
        size: landscape;
    }

    /* everything but the section. the main heading names the starting person and stays for the generations only (printTitle).
       it is the only heading line directly in the body, all others are inside their sections.
       the heading of the ancestor list and the one of the map are left out, the main heading says it all and the map wants the room. */
    body.printSection > *:not(.printTarget):not(.printTargetParent):not(.sectionHeading),
    body.printSection:not(.printTitle) > .sectionHeading,
    body.printSection .printTargetParent > *:not(.printTarget),
    body.printSection #ancestorList.printTarget > .sectionHeading,
    body.printSection #migration.printTarget > .sectionHeading
    {
        display: none;
    }

    /* the timeline and the map are wider than high, so they are printed in landscape.
       the page name sits on the body rather than on the section: firefox appends an empty page after a named element otherwise. */
    body.printSection:has(> #timeline.printTarget, > #migration.printTarget)
    {
        page: landscape;
    }

    /* the timeline keeps its fixed width on screen and is scaled down to the width of the page (see its viewBox) */
    body.printSection #timeline.printTarget .timeline
    {
        width: 100%;
        height: auto;
    }
}
</style>
</head>
<body>
""";

    /// <summary>
    /// Generates the CSS rules that depend on the four Mary-Hill line colours from the single colour source (<see cref="MaryHillColourExtensions"/>),
    /// so the hex values live in exactly one place. Injected into the static <see cref="CSS"/> block in place of the <c>__MARYHILL_COLOURS__</c> token.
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

            sb.AppendLine($".{name} {{ border-color: {hex}; }}");
            sb.AppendLine($".legendColor.{name} {{ background: {hex}; }}");
        }

        return sb.ToString();
    }

    /// <summary>
    /// The printer icon of the print buttons, drawn like the copy icon: strokes only, coloured via currentColor so hover can change it.
    /// The sheets in the tray and in the output end at the housing as open paths, so nothing has to be covered up and the icon
    /// stays correct on any background.
    /// </summary>
    private const string PRINT_ICON = """
<svg class="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
<path d="M7 9V4a1 1 0 0 1 1-1h8a1 1 0 0 1 1 1v5"/>
<path d="M7 18H5a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"/>
<path d="M7 14v6a1 1 0 0 0 1 1h8a1 1 0 0 0 1-1v-6z"/>
</svg>
""";

    /// <summary>
    /// Prints a single section via its print button. Written before all sections, as the map registers its print preparation here.
    /// </summary>
    private const string PRINT_SCRIPT = """
<script>
// the print button of a section marks the section and the body, the print stylesheet then hides everything else.
// ctrl+p marks nothing, so it keeps printing the whole document. so does the print button of the main heading,
// which is not inside any section.

// sections that have to prepare themselves for paper register here, keyed by their id:
// prepare(done) calls done() once the section is ready, restore() undoes the preparation after printing.
const sectionPrintHooks = {};

// the section currently being printed, null otherwise
let printedSection = null;

document.addEventListener('click', function(e)
{
    const button = e.target.closest('.printButton');

    // a second click while a section is still being prepared is ignored
    if (!button || printedSection)
        return;

    // the button of the main heading: the whole document, just like ctrl+p
    if (!button.closest('section'))
    {
        window.print();
        return;
    }

    printedSection = button.closest('section');
    printedSection.classList.add('printTarget');

    // a generation is nested in the ancestor list, which therefore has to stay visible itself
    printedSection.parentElement.closest('section')?.classList.add('printTargetParent');

    document.body.classList.add('printSection');

    // the main heading names the starting person, which only matters on printed generations
    if (printedSection.closest('#ancestorList'))
        document.body.classList.add('printTitle');

    const hooks = sectionPrintHooks[printedSection.id];

    if (hooks)
        hooks.prepare(function() { window.print(); });
    else
        window.print();
});

// fired after printing as well as after cancelling the dialog
window.addEventListener('afterprint', function()
{
    if (!printedSection)
        return;

    sectionPrintHooks[printedSection.id]?.restore();

    document.body.classList.remove('printSection', 'printTitle');
    printedSection.parentElement.closest('section')?.classList.remove('printTargetParent');
    printedSection.classList.remove('printTarget');

    printedSection = null;
});
</script>
""";

    #endregion

    #region Write

    public static void Write(
        string fileName,
        GedcomIndividualRecord rootPerson,
        FamilyTree familyTree,
        IEnumerable<MigrationCluster> migrationClusters,
        IEnumerable<ResearchFocusCard> researchFocusCards)
    {
        var html = new StringBuilder();

        var version = Assembly.GetEntryAssembly()!.GetName().Version!;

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

        html.AppendLine(CSS.Replace("/*__MARYHILL_COLOURS__*/", BuildColourCss()));

        html.AppendLine(PRINT_SCRIPT);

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

        File.WriteAllText(fileName, html.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Writes the heading line of a section: the heading itself, the section's own buttons, if any, and the print button every section has.
    /// Also used for the main heading, whose print button prints the whole document, as it is not inside a section.
    /// </summary>
    /// <param name="heading">Plain text, escaped here, as it goes into the heading as well as into the button's aria-label.</param>
    private static void WriteSectionHeading(StringBuilder html, string tag, string heading, string? buttons = null)
    {
        html.AppendLine("<div class=\"sectionHeading\">");
        html.AppendLine($"<{tag}>{EscapeHtml(heading)}</{tag}>");

        if (buttons != null)
            html.AppendLine(buttons);

        // the print button is the rightmost one in every section.
        // its visible label is the same everywhere, so a screen reader listing all buttons could not tell them apart:
        // the aria-label adds the heading. it starts with the visible label, so voice control ("click print") still finds the button.
        var ariaLabel = EscapeHtml($"{Resources.HtmlSectionPrint}: {heading}");

        html.AppendLine($"<button type=\"button\" class=\"iconButton printButton\" aria-label=\"{ariaLabel}\"><span class=\"iconLabel\">{Resources.HtmlSectionPrint}</span>");
        html.AppendLine(PRINT_ICON);
        html.AppendLine("</button>");

        html.AppendLine("</div>");
    }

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
                font-size="11"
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
                y="{y + 10}"
                font-size="12">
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

            if (generation.BirthMinYear.HasValue && logicalMaxYear.HasValue)
            {
                var x1 = Scale(generation.BirthMinYear.Value);

                var x2 = Scale(logicalMaxYear.Value);

                html.AppendLine($"<a href=\"#gen{generation.GenerationNumber}\">");

                html.AppendLine($"""
                <rect   
                    x="{x1:F0}"
                    y="{y}"
                    width="{Math.Max(1, x2 - x1):F0}"
                    height="12"
                    fill="#d1d5db">
                    <title>{generation.Description}&#10;{string.Format(Resources.HtmlTimelinePeriod, generation.BirthMinYear, generation.DeathMaxYear)}</title>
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

            html.AppendLine("</a>");
        }

        html.AppendLine("</svg>");
        html.AppendLine("</section>");
    }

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
            var label = $"<span class=\"legendColor {name}\"></span>\n        {EscapeHtml(branch.Surname)}";

            // a branch that can be switched becomes a button. the title also names a button whose grandparent is unknown,
            // which shows nothing but its colour dot.
            if (shownColours.Contains(branch.Colour))
            {
                html.AppendLine($"""
    <button type="button" class="legendItem" data-colour="{name}" aria-pressed="true" title="{EscapeHtml(Resources.HtmlMapToggleBranches)}">
        {label}
    </button>
""");
            }
            else
            {
                html.AppendLine($"""
    <div class="legendItem">
        {label}
    </div>
""");
            }
        }

        html.AppendLine("</div>");

        // --- Map

        html.AppendLine("""
<div id="migrationMap"></div>
""");

        html.AppendLine("<script>");

        html.AppendLine("""
// "save page as -> complete" in chrome/firefox stores the current dom, i.e. the finished map with everything
// leaflet put into and onto the container. this script then runs again in the saved copy and would build a
// second map on top. so always start from the container exactly as written above.
document.getElementById('migrationMap').outerHTML = '<div id="migrationMap"></div>';

const migrationMap = L.map('migrationMap');

migrationMap.addControl(new L.Control.FullScreen());

// kept, as printing waits for its tiles
const migrationTiles = L.tileLayer(
    'https://tile.openstreetmap.de/{z}/{x}/{y}.png',
    {
        maxZoom: 18,
        // the link names the licence of the map data. a new tab keeps the report open.
        attribution: '©️ <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noopener">OpenStreetMap</a>',
    })
    .addTo(migrationMap);

const bounds = [];

// one layer per family branch, keyed by its colour name, so a whole branch can be shown or hidden at once
const migrationLayers = {};

// all circles in the order they were added: the biggest first, so smaller ones of any colour lie on top of them
const migrationMarkers = [];

function addMigrationCluster(colour, latLng, style, html)
{
    // leaflet rewrites string popup contents on every update(), which would collapse the details again.
    // on the other hand an element is only detached and re-attached, so the open state survives.
    const content = document.createElement('div');
    content.innerHTML = html;

    const details = content.querySelector('details');

    const marker = L.circleMarker(latLng, style)
        .bindPopup(content, {minWidth: 240, maxWidth: 800});

    // the popup gets wider when the details are opened. re-run leaflet's layout so the tip stays on the
    // circle and the grown popup is panned back into view.
    details.addEventListener('toggle', function()
    {
        const focused = document.activeElement;

        marker.getPopup().update();

        // update() re-attaches the content node, which drops keyboard focus from the summary.
        if (focused && content.contains(focused))
        {
            focused.focus({preventScroll: true});
        }
    });

    // the details can also be closed by clicking any of its content, but not by clicking the summary,
    // which toggles on its own.
    details.addEventListener('click', function(e)
    {
        if (!e.target.closest('summary'))
        {
            details.open = false;
        }
    });

    // always start collapsed the next time this popup is opened.
    marker.on('popupclose', function() { details.open = false; });

    marker.addTo(migrationLayers[colour]);
    migrationMarkers.push(marker);
    bounds.push(latLng);
}
""");

        // the layers in the order of the legend, each listed in the layer control with the legend's dot and surname
        var overlays = new List<string>();

        foreach (var branch in branches.Where(b => shownColours.Contains(b.Colour)))
        {
            var name = GetColourName(branch.Colour);

            html.AppendLine($"migrationLayers.{name} = L.layerGroup().addTo(migrationMap);");

            // leaflet inserts the name as html, hence escaped for html first and then for the string literal
            overlays.Add($"    \"<span class=\\\"legendColor {name}\\\"></span> {EscapeJs(EscapeHtml(branch.Surname))}\": migrationLayers.{name}");
        }

        html.AppendLine($$"""

const migrationLayersControl = L.control.layers(
    null,
    {
{{string.Join(",\n", overlays)}}
    })
    .addTo(migrationMap);

// the icon of the collapsed control is a link without text, so its title is the name screen readers announce. leaflet's
// own is english only and cannot be set via an option. as a tooltip it never shows: hover and focus expand the control at once.
migrationLayersControl.getContainer().querySelector('.leaflet-control-layers-toggle').title = "{{EscapeJs(Resources.HtmlMapToggleBranches)}}";

""");

        // draw the small circles on top
        foreach (var cluster in migrationClusters.OrderByDescending(c => c.Count))
        {
            var colour = cluster.MaryHillColour.ToHex();

            var opacity = GetOpacity(cluster);
            var opacityText = opacity.ToString("F2", CultureInfo.InvariantCulture);

            // for circleMarkers this are pixels. so the circle size stays the same, independent of the current zoom level.
            // the formula is somehow arbitrary to get a balance between small and big sized circles while retaining visibility of the
            // tiniest ones and not drawing the largest ones too big, still preserving distinguishability between different sizes.
            // diameter is capped at 100 pixels, smallest possible circles are 14 pixels.
            var radius = Math.Round(Math.Min(3.0 + 4.2 * Math.Sqrt(cluster.Count), 50.0));
            var radiusText = radius.ToString("F1", CultureInfo.InvariantCulture);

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

            var latitudeText = latitude.ToString(CultureInfo.InvariantCulture);
            var longitudeText = longitude.ToString(CultureInfo.InvariantCulture);

            // the markup is emitted as a single javascript string literal, so it is escaped as a whole:
            // person names come straight from the gedcom file and may contain quotes or line breaks.
            var popup = EscapeJs(
                string.Concat(
                    $"{cluster.PlaceName}<br/>",
                    $"{string.Format(Resources.HtmlPopupEvents, cluster.Count)}<br/>",
                    $"{string.Format(Resources.HtmlPopupPeriod, cluster.MinYear, cluster.MaxYear)}<br/><br/>",
                    "<details>",
                    $"<summary>{Resources.HtmlPopupDetails}</summary>",
                    cluster.DescriptionHtml,
                    "</details>"));

            html.AppendLine($$"""
addMigrationCluster(
    "{{GetColourName(cluster.MaryHillColour)}}",
    [{{latitudeText}}, {{longitudeText}}],
    {
        radius: {{radiusText}},
        color: "{{colour}}",
        fillColor: "{{colour}}",
        fillOpacity: {{opacityText}},
        weight: 1
    },
    "{{popup}}");
""");
        }

        html.AppendLine("""
if (bounds.length > 0)
{
    migrationMap.fitBounds(
        bounds,
        {
            padding: [40, 40]
        });
}

// the legend switches the branches as well. the map is the only place that knows what is shown: the legend switches
// the layers there, and the layer control as well as the legend follow every change. the view stays where it is.
const migrationLegendButtons = document.querySelectorAll('.migrationLegend button[data-colour]');

function updateMigrationLegend()
{
    migrationLegendButtons.forEach(function(button)
    {
        button.setAttribute('aria-pressed', migrationMap.hasLayer(migrationLayers[button.dataset.colour]));
    });
}

migrationLegendButtons.forEach(function(button)
{
    button.addEventListener('click', function()
    {
        const layer = migrationLayers[button.dataset.colour];

        if (migrationMap.hasLayer(layer))
            migrationMap.removeLayer(layer);
        else
            migrationMap.addLayer(layer);
    });
});

migrationMap.on('overlayadd overlayremove', updateMigrationLegend);

// leaflet draws a branch as a whole: the first time once the map has its view (see fitBounds above) and again whenever it is
// shown again, then on top of all others. so its big circles would cover the small ones of the other branches.
// bring every circle on the map to the front once more in the original order, so the smallest end up on top again.
function sortMigrationMarkers()
{
    migrationMarkers.forEach(function(marker)
    {
        if (migrationMap.hasLayer(marker))
            marker.bringToFront();
    });
}

sortMigrationMarkers();

migrationMap.on('overlayadd', sortMigrationMarkers);

// "save page as -> complete" stores the legend as it was switched, but the map starts with all branches again
updateMigrationLegend();

// printing the map on its own: the area visible on screen is fitted onto a landscape page (see #migration.mapPrint).
// the area is kept rather than the zoom: the zoom follows the size of the paper, in or out. fitBounds never cuts off any of
// the visible area, so where the paper's aspect ratio differs from the screen's, the printout shows a little more around it.
sectionPrintHooks.migration =
{
    view: null,

    prepare: function(done)
    {
        const visible = migrationMap.getBounds();

        this.view =
        {
            center: migrationMap.getCenter(),
            zoom: migrationMap.getZoom(),
            zoomSnap: migrationMap.options.zoomSnap
        };

        document.getElementById('migration').classList.add('mapPrint');

        // quarter zoom steps let the area fill the paper more closely than whole steps would
        migrationMap.options.zoomSnap = 0.25;
        migrationMap.invalidateSize({ animate: false, pan: false });
        migrationMap.fitBounds(visible, { animate: false });

        whenMigrationTilesLoaded(done);
    },

    restore: function()
    {
        document.getElementById('migration').classList.remove('mapPrint');

        migrationMap.options.zoomSnap = this.view.zoomSnap;
        migrationMap.invalidateSize({ animate: false, pan: false });
        migrationMap.setView(this.view.center, this.view.zoom, { animate: false });
    }
};

// the print dialog takes its picture right away, so the tiles of the new area have to be there first.
// without a network they never arrive, hence the time limit: then the map is printed as far as it got.
function whenMigrationTilesLoaded(done)
{
    let finished = false;

    function finish()
    {
        if (finished)
            return;

        finished = true;

        clearTimeout(timeout);
        migrationTiles.off('load', finish);

        // loaded tiles still fade in (0.2s)
        setTimeout(done, 300);
    }

    const timeout = setTimeout(finish, 3000);

    migrationTiles.on('load', finish);

    // all tiles of the new area may already be cached, then no load event follows
    if (!migrationTiles.isLoading())
        finish();
}
""");

        html.AppendLine("</script>");
        html.AppendLine("</section>");

        double GetOpacity(MigrationCluster cluster)
        {
            // newest years are the darkest
            const double maxOpacity = 0.8;
            const double minOpacity = 0.1;
            const double scalableOpacity = maxOpacity - minOpacity;

            // calculate colour fade per MarryHill colour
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
<svg class="icon copyIconCopy" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
<rect x="8" y="8" width="13" height="13" rx="2"/>
<path d="M16 8V5a2 2 0 0 0-2-2H5a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h3"/>
</svg>
<svg class="icon copyIconDone" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
<path d="M4 12.5 9.5 18 20 6"/>
</svg>
</button>
""");

        // the plain-text twin of this section, kept off-screen and handed to the clipboard on click
        html.AppendLine(
            "<textarea id=\"focusCopySource\" class=\"copySource\" readonly tabindex=\"-1\" aria-hidden=\"true\">" +
            EscapeHtml(BuildResearchFocusText(cards)) +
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
            html.AppendLine($"<div class=\"focusHeader\"><span class=\"focusDot\" style=\"background:{colour}\"></span>{EscapeHtml(card.AncestorName)}</div>");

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
        html.AppendLine("<script>");
        html.AppendLine("""
const focusCopyButton = document.getElementById('focusCopyButton');
const focusCopySource = document.getElementById('focusCopySource');

focusCopyButton.addEventListener('click', function()
{
    if (navigator.clipboard && navigator.clipboard.writeText)
        navigator.clipboard.writeText(focusCopySource.value).then(showFocusCopied, copyFocusFallback);
    else
        copyFocusFallback();
});

// navigator.clipboard needs a secure context and can be refused for a page opened via file://,
// which is the normal case for this document. execCommand is deprecated but still works there
// as long as the call originates from a user gesture - the click on this button is one.
function copyFocusFallback()
{
    focusCopySource.select();

    if (document.execCommand('copy'))
        showFocusCopied();

    // a failure stays silent on purpose: nothing was copied, and nothing is reported
}

// the class alone switches the icon and its colour, see the copyIconDone rules
function showFocusCopied()
{
    focusCopyButton.classList.add('copied');

    setTimeout(function()
    {
        focusCopyButton.classList.remove('copied');
    }, 1000);
}
""");
        html.AppendLine("</script>");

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
                var label = EscapeHtml(item.Label);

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
    /// <remarks>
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

    private static void WriteStatistics(StringBuilder html, Generation generation)
    {
        var theoreticalCount = (int)Math.Pow(2, generation.GenerationNumber);

        var missing = Math.Max(0, theoreticalCount - generation.Count);

        html.AppendLine("<div class=\"stats\">");

        html.Append($"<div class=\"label\">{Resources.HtmlStatsPeople}</div>{generation.Count}");

        if (missing > 0)
            html.Append($" {string.Format(Resources.HtmlStatsMissing, missing)}");

        html.AppendLine("<br/>");

        if (generation.BirthMinYear.HasValue && generation.BirthMaxYear.HasValue)
            html.AppendLine($"<div class=\"label\">{Resources.HtmlStatsBirths}</div>{generation.BirthMinYear} - {generation.BirthMaxYear} <br/>");

        if (generation.DeathMinYear.HasValue && generation.DeathMaxYear.HasValue)
            html.AppendLine($"<div class=\"label\">{Resources.HtmlStatsDeaths}</div>{generation.DeathMinYear} - {generation.DeathMaxYear} <br/>");

        if (generation.BirthAverageYear.HasValue && generation.DeathAverageYear.HasValue)
            html.AppendLine($"<div class=\"label\">{Resources.HtmlStatsAverage}</div>{generation.BirthAverageYear} - {generation.DeathAverageYear} <br/>");

        if (generation.BirthMedianYear.HasValue && generation.DeathMedianYear.HasValue)
            html.AppendLine($"<div class=\"label\">{Resources.HtmlStatsMedian}</div>{generation.BirthMedianYear} - {generation.DeathMedianYear} <br/>");

        html.AppendLine("</div>");
    }

    private static void WritePerson(StringBuilder html, Person entry)
    {
        var cssClass = entry.Colour.ToString().ToLowerInvariant();

        html.AppendLine($"<div class=\"person {cssClass}\" id=\"p_{entry.KekuleNumber}\">");

        html.AppendLine($"<span class=\"number\">{entry.KekuleNumber}</span>");

        html.Append(EscapeHtml(entry.FormattedName));

        // only the first occurrence carries the dates; later occurrences ("Ahnenschwund") just cross-link.
        if (!entry.IsDuplicate)
        {
            var dates = entry.FormattedDates;

            if (!string.IsNullOrWhiteSpace(dates))
                html.Append($" <span class=\"dates\">({EscapeHtml(dates)})</span>");
        }

        // cross-link every occurrence of the same individual to all the others ("Ahnenschwund").
        if (entry.HasDuplicates)
        {
            var links = string.Join(
                ", ",
                entry.Occurrences.Where(number => number != entry.KekuleNumber)
                                 .Select(number => $"<a href=\"#p_{number}\">{number}</a>"));

            html.Append($" <span class=\"duplicate-note\">{string.Format(Resources.HtmlDuplicateSeeNumber, links)}</span>");
        }

        html.AppendLine();
        html.AppendLine("</div>");
    }

    #endregion

    #region Helpers

    /// <summary>
    /// A timeline can only be drawn with at least one generation and a known year range.
    /// The table of contents uses the same check so it never links to a section that was skipped.
    /// </summary>
    private static bool HasTimeline(FamilyTree familyTree) => familyTree.Generations.Count != 0 && familyTree.MinYear != 0 && familyTree.MaxYear != 0;

    /// <summary>
    /// The lowercase name of a colour, as used for the CSS classes and the map layers (e.g. <c>blue</c>).
    /// </summary>
    private static string GetColourName(MaryHillColour colour) => colour.ToString().ToLowerInvariant();

    private static string EscapeHtml(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return WebUtility.HtmlEncode(value);
    }

    private static string EscapeJs(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("'", "\\'")
            .Replace("\r", "")
            .Replace("\n", "");
    }

    #endregion
}