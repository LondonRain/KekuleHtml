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
    /// The confirmation of the person.
    /// </summary>
    /// <remarks>
    /// Protestant: mostly at about 14, the young person affirms the faith of the infant baptism and becomes a full member of the
    /// congregation. CONF is the GEDCOM tag for a confirmation of any denomination, Ahnenblatt uses it for this one.
    /// </remarks>
    Confirmation,

    /// <summary>
    /// The Catholic confirmation ("Firmung") of the person.
    /// </summary>
    /// <remarks>
    /// Catholic: a sacrament, mostly for teenagers and given by a bishop, which completes the baptism with the gift of the
    /// Holy Spirit.
    /// </remarks>
    CatholicConfirmation,

    /// <summary>
    /// The first communion of the person.
    /// </summary>
    /// <remarks>
    /// Catholic: the first time a child receives the Eucharist, mostly at about nine.
    /// </remarks>
    FirstCommunion,

    /// <summary>
    /// The bar mitzvah of the person.
    /// </summary>
    /// <remarks>
    /// Jewish: at 13 a boy comes of age religiously and is bound by the commandments from then on.
    /// </remarks>
    BarMitzvah,

    /// <summary>
    /// The bat mitzvah of the person.
    /// </summary>
    /// <remarks>
    /// Jewish: the same coming of age for a girl, at 12.
    /// </remarks>
    BatMitzvah,

    /// <summary>
    /// A marriage of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Marriage,

    /// <summary>
    /// A divorce of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Divorce,

    /// <summary>
    /// A residence or census of the person, either of the person alone or of a family in which the person is a spouse.
    /// </summary>
    Residence,

    /// <summary>
    /// An emigration of the person.
    /// </summary>
    Emigration,

    /// <summary>
    /// An immigration of the person.
    /// </summary>
    Immigration,

    /// <summary>
    /// An occupation of the person.
    /// </summary>
    Occupation,

    /// <summary>
    /// The death of the person.
    /// </summary>
    Death,

    /// <summary>
    /// The burial of the person.
    /// </summary>
    Burial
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
    /// The year of the event, or the first year of a residence or occupation.
    /// </summary>
    public required int YearFrom { get; init; }

    /// <summary>
    /// The last year of a residence or occupation, <see langword="null"/> for a single year.
    /// </summary>
    public int? YearTo { get; init; }

    /// <summary>
    /// What is told about the event behind its year, e.g. the name of an occupation or the kind of a marriage.
    /// Taken as is, so it has to be escaped for HTML. <see langword="null"/> for nothing.
    /// </summary>
    public string? Detail { get; init; }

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