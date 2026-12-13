// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Diagnostics;
using System.Text;

namespace KekuleHtml;

/// <summary>
/// A cluster of several <see cref="MigrationPoints"/>.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay}")]
public sealed class MigrationCluster
{
    #region Properties

    /// <summary>
    /// The events at this place in this line, sorted by person and year.
    /// </summary>
    public required IReadOnlyList<MigrationPoint> MigrationPoints { get; init; }

    /// <inheritdoc cref="MigrationPointWithCoordinates.Latitude"/>
    public required double Latitude { get; init; }

    /// <inheritdoc cref="MigrationPointWithCoordinates.Longitude"/>
    public required double Longitude { get; init; }

    /// <summary>
    /// The line all events of the cluster belong to. The same place appears once per line.
    /// </summary>
    public required MaryHillColour MaryHillColour { get; init; }

    /// <summary>
    /// The number of events, which sets the size of the circle on the map.
    /// </summary>
    public required int Count { get; init; }

    /// <summary>
    /// The earliest year of all events, which sets the opacity of the circle on the map.
    /// </summary>
    public required int MinYear { get; init; }

    /// <summary>
    /// The latest year of all events, including the last years of residences.
    /// </summary>
    public required int MaxYear { get; init; }

    /// <summary>
    /// The name of the place as written in the GEDCOM file, taken from the first event.
    /// </summary>
    public required string PlaceName { get; init; }

    #endregion

    #region Display

    /// <summary>
    /// Detailed HTML about events in this cluster to display in tooltip. What comes from the GEDCOM file is escaped, the markup is not.
    /// </summary>
    public string DescriptionHtml
    {
        get
        {
            var sbOuter = new StringBuilder();

            if (MigrationPoints.Any())
            {
                sbOuter.Append("<ul>");

                foreach (var pointsOfPerson in MigrationPoints.GroupBy(p => p.Person))
                    sbOuter.Append(DescribePerson(pointsOfPerson.Key, pointsOfPerson));

                sbOuter.Append("</ul>");
            }

            return sbOuter.ToString();
        }
    }

    /// <summary>
    /// The list item of the popup for <paramref name="person"/>: the name followed by the entries of the <paramref name="points"/>,
    /// like "Doe, Jane: * 1890, ⚭ 1915 (civil), † 1969".
    /// </summary>
    private static string DescribePerson(Person person, IEnumerable<MigrationPoint> points)
    {
        var entries = new List<string>();

        // the vocabularies decide which entry comes first, not the order of the points: one kind of event after the other
        foreach (var kind in EventVocabulary.All)
        {
            // adds nothing if the person has no event of this kind at this place
            entries.AddRange(DescribeEvents(kind, points));
        }

        // the name comes from the gedcom file, the markup around it is ours
        return $"<li>{HtmlHelper.Escape(person.FormattedName)}: {string.Join(", ", entries)}</li>";
    }

    /// <summary>
    /// The entries of the popup for those of the <paramref name="points"/> of a person which are of the <paramref name="kind"/>.
    /// </summary>
    private static IEnumerable<string> DescribeEvents(EventVocabulary kind, IEnumerable<MigrationPoint> points)
    {
        // the points of this kind, the earliest first
        var ofKind = points.Where(p => p.PointOrigin == kind.Origin).OrderBy(p => p.YearFrom).ToList();

        // residences and censuses would crowd the popup, so they make one entry from the first to the last year.
        // a point which lasts several years counts with its last year as well.
        if (ofKind.Count > 0 && kind.MergesYears)
            return [DescribeEvent(kind.Symbol, ofKind[0].YearFrom, ofKind.Max(p => Math.Max(p.YearFrom, p.YearTo ?? p.YearFrom)), detail: null)];

        // every other event gets an entry of its own, e.g. a civil and a religious marriage of the same year
        return ofKind.Select(p => DescribeEvent(kind.Symbol, p.YearFrom, p.YearTo, p.Detail));
    }

    /// <summary>
    /// One entry of the popup like "⚭ 1905 (civil)": the <paramref name="symbol"/>, the year or years and the <paramref name="detail"/>, if there is one.
    /// </summary>
    private static string DescribeEvent(string symbol, int yearFrom, int? yearTo, string? detail)
    {
        // a span of years only with a second year which differs from the first
        var years = yearTo.HasValue && yearTo != yearFrom ? $"{yearFrom} - {yearTo}" : $"{yearFrom}";

        // no parentheses without a detail. it may come from the gedcom file like the name of an occupation, so it is escaped.
        return detail == null ? $"{symbol} {years}" : $"{symbol} {years} ({HtmlHelper.Escape(detail)})";
    }

    /// <summary>
    /// The text the debugger shows for this cluster.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string DebuggerDisplay => $"{PlaceName}, Count: {Count}, {MaryHillColour}, {MinYear}-{MaxYear}";

    #endregion
}