// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Diagnostics;

namespace KekuleHtml;

/// <summary>
/// The kind of event a <see cref="MigrationPoint"/> was taken from.
/// </summary>
public enum PointOrigin
{
    /// <summary>
    /// The birth of the person.
    /// </summary>
    Birth,

    /// <summary>
    /// The baptism of the person.
    /// </summary>
    Baptism,

    /// <summary>
    /// A marriage of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Marriage,

    /// <summary>
    /// The death of the person.
    /// </summary>
    Death,

    /// <summary>
    /// A residence of the person, either of the person alone or of a family in which the person is a spouse.
    /// </summary>
    Residence
}

/// <summary>
/// One entry in time of a <see cref="Person"/> being at a <see cref="PlaceName"/> at a certain <see cref="YearFrom"/>.
/// </summary>
/// <remarks>
/// The base type carries no coordinates so places without a georeference still count towards the <see cref="ResearchFocusCard"/>s.
/// Only <seealso cref="MigrationPointWithCoordinates"/> is drawn on the map.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay}")]
public class MigrationPoint
{
    /// <summary>
    /// The person the event belongs to. A family event appears once for each spouse.
    /// </summary>
    public required Person Person { get; init; }

    /// <inheritdoc cref="KekuleHtml.PointOrigin"/>
    public required PointOrigin PointOrigin { get; init; }

    /// <summary>
    /// The name of the place as written in the GEDCOM file.
    /// </summary>
    public required string PlaceName { get; init; }

    /// <summary>
    /// The year of the event, or the first year of a residence.
    /// </summary>
    public required int YearFrom { get; init; }

    /// <summary>
    /// The last year of a residence, <see langword="null"/> for a single year.
    /// </summary>
    public int? YearTo { get; init; }

    /// <summary>
    /// The text the debugger shows for this point.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string DebuggerDisplay => $"{Person.Colour}, {Person.FormattedName}, {PointOrigin}, {YearFrom}-{YearTo}, {PlaceName}";
}

/// <summary>
/// A <see cref="MigrationPoint"/> that has an additional georeference and can be drawn on the migration map.
/// </summary>
public sealed class MigrationPointWithCoordinates : MigrationPoint
{
    /// <summary>
    /// The latitude in decimal degrees, negative in the southern hemisphere.
    /// </summary>
    public required double Latitude { get; init; }

    /// <summary>
    /// The longitude in decimal degrees, negative west of Greenwich.
    /// </summary>
    public required double Longitude { get; init; }
}