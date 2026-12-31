// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Diagnostics;
using System.Numerics;

namespace KekuleHtml;

/// <summary>
/// Colour coding by Mary Hill.
/// See <see href="http://www.genrootsorganizer.com/p/13-steps.html"/>.
/// </summary>
public enum MaryHillColour
{
    /// <summary>
    /// The line of the father's father (Kekule number 4). The proband and the father are blue as well.
    /// </summary>
    Blue,

    /// <summary>
    /// The line of the father's mother (Kekule number 5).
    /// </summary>
    Green,

    /// <summary>
    /// The line of the mother's father (Kekule number 6). The mother is red as well.
    /// </summary>
    Red,

    /// <summary>
    /// The line of the mother's mother (Kekule number 7).
    /// </summary>
    Yellow
}

/// <summary>
/// One entry of the Kekule list: an individual from the GEDCOM file at one Kekule number.
/// An individual reached on several paths ("Ahnenschwund") has one entry per Kekule number.
/// </summary>
[DebuggerDisplay("KekuleNumber: {KekuleNumber}, Name: {FormattedName}")]
public sealed class Person
{
    /// <summary>
    /// The Kekule number of this entry: 1 for the proband, 2n for the father and 2n + 1 for the mother of n.
    /// </summary>
    public required ulong KekuleNumber { get; init; }

    /// <summary>
    /// The individual from the GEDCOM file.
    /// </summary>
    public required GedcomIndividualRecord GedcomRecord { get; init; }

    /// <inheritdoc cref="GedcomRecordExtensions.GetFormattedName(GedcomIndividualRecord)"/>
    public string FormattedName => GedcomRecord.GetFormattedName();

    /// <inheritdoc cref="GedcomRecordExtensions.GetFormattedDates(GedcomIndividualRecord)"/>
    public string FormattedDates => GedcomRecord.GetFormattedDates();

    /// <inheritdoc cref="GedcomRecordExtensions.GetFormattedNameWithDates(GedcomIndividualRecord)"/>
    public string FormattedNameWithDates => GedcomRecord.GetFormattedNameWithDates();

    /// <summary>
    /// The surname as written in the GEDCOM file, or the localised "unknown" if the individual has no name.
    /// </summary>
    public string Surname => GedcomRecord.GetName()?.Surname ?? Resources.NameUnknown;

    /// <inheritdoc cref="MaryHillColour"/>
    public required MaryHillColour Colour { get; init; }

    /// <inheritdoc cref="GenerationOf(ulong)"/>
    public int Generation => GenerationOf(KekuleNumber);

    /// <summary>
    /// Determines the generation (G0 = proband) from a <paramref name="kekuleNumber"/>.
    /// </summary>
    public static int GenerationOf(ulong kekuleNumber) => BitOperations.Log2(kekuleNumber);

    /// <summary>
    /// The Kekule number where this individual first appeared. Only set for duplicates.
    /// Set while traversing whenever the same individual is reached again ("Ahnenschwund").
    /// </summary>
    public ulong? FirstOccurrence { get; set; }

    /// <summary>
    /// Whether person was already found before. Not <see langword="true"/> for first match.
    /// </summary>
    public bool IsDuplicate => FirstOccurrence.HasValue;

    /// <summary>
    /// All Kekule numbers at which this same individual appears (including this one), sorted ascending.
    /// Only contains more than one entry in case of "Ahnenschwund".
    /// Filled in once the whole tree has been traversed.
    /// </summary>
    public IReadOnlyList<ulong> Occurrences { get; set; } = [];

    /// <summary>
    /// Whether person has any duplicates. <see langword="true"/> for every person of the duplicate group.
    /// </summary>
    public bool HasDuplicates => Occurrences.Count > 1;
}