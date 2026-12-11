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
    /// Detailed HTML about events in this cluster to display in tooltip. The person names in it are escaped, the markup is not.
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
                {
                    var sbInner = new StringBuilder();

                    // --- Name

                    // the name comes from the gedcom file, the markup around it is ours
                    sbInner.Append($"{HtmlHelper.Escape(pointsOfPerson.Key.FormattedName)}: ");

                    // --- Birth

                    // don't know whether multiple birth entries would be allowed. but better ignore others than simply crash.
                    var birth = pointsOfPerson.FirstOrDefault(p => p.PointOrigin == PointOrigin.Birth);

                    if (birth != null)
                        sbInner.Append($"{KekuleConsts.Symbols.Birth} {birth.YearFrom}, ");

                    // --- Baptism

                    var baptism = pointsOfPerson.FirstOrDefault(p => p.PointOrigin == PointOrigin.Baptism);

                    if (baptism != null)
                        sbInner.Append($"{KekuleConsts.Symbols.Baptism} {baptism.YearFrom}, ");

                    // --- Marriage

                    var marriages = pointsOfPerson.Where(p => p.PointOrigin == PointOrigin.Marriage).ToList();

                    if (marriages.Count > 0)
                    {
                        sbInner.Append($"{KekuleConsts.Symbols.Marriage} ");

                        foreach (var marriage in marriages)
                            sbInner.Append($"{marriage.YearFrom}, ");
                    }

                    // --- Residence

                    var residences = pointsOfPerson.Where(p => p.PointOrigin == PointOrigin.Residence).ToList();

                    if (residences.Count > 0)
                    {
                        var allYears = residences.Select(r => r.YearFrom).Concat(residences.Select(r => r.YearTo).OfType<int>()).ToList();

                        if (allYears.Count > 0)
                        {
                            int minYear = allYears.Min();
                            int? maxYear = allYears.Max();

                            if (maxYear.HasValue && maxYear != minYear)
                                sbInner.Append($"{KekuleConsts.Symbols.Residence} {minYear} - {maxYear}, ");
                            else
                                sbInner.Append($"{KekuleConsts.Symbols.Residence} {minYear}, ");
                        }
                    }

                    // --- Death

                    // don't know whether multiple death entries would be allowed. but better ignore others than simply crash.
                    var death = pointsOfPerson.FirstOrDefault(p => p.PointOrigin == PointOrigin.Death);

                    if (death != null)
                        sbInner.Append($"{KekuleConsts.Symbols.Death} {death.YearFrom}, ");

                    sbOuter.Append($"<li>{sbInner.ToString().TrimEnd().TrimEnd(',')}</li>");
                }

                sbOuter.Append("</ul>");
            }

            return sbOuter.ToString();
        }
    }

    /// <summary>
    /// The text the debugger shows for this cluster.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string DebuggerDisplay => $"{PlaceName}, Count: {Count}, {MaryHillColour}, {MinYear}-{MaxYear}";

    #endregion
}