// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Diagnostics;

namespace KekuleHtml;

/// <summary>
/// One event of a <see cref="Person"/> as the GEDCOM file tells it. Its date and its place may both be missing.
/// </summary>
/// <remarks>
/// The ancestor list shows all of them. Those with a year and a place name are <see cref="MigrationPoint"/>s as well.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay}")]
public class PersonEvent
{
    /// <summary>
    /// The person the event belongs to. A family event appears once for each spouse.
    /// </summary>
    public required Person Person { get; init; }

    /// <inheritdoc cref="KekuleHtml.PointOrigin"/>
    public required PointOrigin PointOrigin { get; init; }

    /// <summary>
    /// What is told about the event besides date and place, e.g. the name of an occupation or the kind of a marriage.
    /// Taken as is, so it has to be escaped for HTML. <see langword="null"/> for nothing.
    /// </summary>
    public string? Detail { get; init; }

    /// <summary>
    /// The date as written in the GEDCOM file, <see langword="null"/> if there is none.
    /// </summary>
    public required GedcomDate? Date { get; init; }

    /// <summary>
    /// The place as written in the GEDCOM file, <see langword="null"/> if there is none.
    /// </summary>
    public required GedcomPlace? Place { get; init; }

    /// <summary>
    /// The text the debugger shows for this event.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public virtual string DebuggerDisplay => $"{Person.FormattedName}, {PointOrigin}, {Date?.DateString}, {Place?.Name}";
}
