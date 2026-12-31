// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
namespace KekuleHtml;

/// <summary>
/// A <see cref="PersonEvent"/> which puts its <see cref="Person"/> at a <see cref="PlaceName"/> in a certain <see cref="YearFrom"/>.
/// </summary>
/// <remarks>
/// It carries no coordinates, so places without a georeference still count towards the <see cref="ResearchFocusCard"/>s.
/// Only <seealso cref="MigrationPointWithCoordinates"/> is drawn on the map.
/// </remarks>
public class MigrationPoint : PersonEvent
{
    /// <summary>
    /// The name of the place as written in the GEDCOM file. Places are told apart by it, shown is the <see cref="PlaceShortName"/>.
    /// </summary>
    public required string PlaceName { get; init; }

    /// <summary>
    /// The name of the place as the report shows it, see <see cref="GedcomRecordExtensions.GetShortName"/>.
    /// </summary>
    public string PlaceShortName => Place.GetShortName() ?? PlaceName;

    /// <summary>
    /// The whole name of the place without its empty parts, see <see cref="GedcomRecordExtensions.GetLongName"/>.
    /// </summary>
    public string PlaceLongName => Place.GetLongName() ?? PlaceName;

    /// <summary>
    /// The year of the event, or the first year of a residence or occupation.
    /// </summary>
    public required int YearFrom { get; init; }

    /// <summary>
    /// The last year of a residence or occupation, <see langword="null"/> for a single year.
    /// </summary>
    public int? YearTo { get; init; }

    /// <summary>
    /// The text the debugger shows for this point.
    /// </summary>
    public override string DebuggerDisplay => $"{Person.Colour}, {Person.FormattedName}, {PointOrigin}, {YearFrom}-{YearTo}, {PlaceName}";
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