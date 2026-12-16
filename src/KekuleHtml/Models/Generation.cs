// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Diagnostics;

namespace KekuleHtml;

/// <summary>
/// One generation holding all its <see cref="Person"/>s.
/// </summary>
[DebuggerDisplay("{Description}, GenerationNumber: {GenerationNumber}, Count: {Count}")]
public sealed class Generation
{
    #region Properties

    /// <summary>
    /// The number of the generation, counted from the proband (G0).
    /// </summary>
    public required int GenerationNumber { get; init; }

    /// <summary>
    /// The short label of the generation, e.g. <c>G3</c>, as shown in the timeline.
    /// </summary>
    public string ShortName => $"G{GenerationNumber}";

    /// <summary>
    /// The localised name of the generation, e.g. "Generation 3", as shown in the headings and the table of contents.
    /// </summary>
    public string ExternalName => string.Format(Resources.GenerationExternalName, GenerationNumber);

    /// <summary>
    /// The localised relationship to the proband, e.g. "Grandparents".
    /// </summary>
    public string Description
    {
        get
        {
            if (GenerationNumber == 0)
                return Resources.GenerationProband;
            else if (GenerationNumber == 1)
                return Resources.GenerationParents;
            else if (GenerationNumber == 2)
                return Resources.GenerationGrandparents;
            else if (GenerationNumber == 3)
                return Resources.GenerationGreatGrandparents;
            else
                return string.Format(Resources.GenerationNthGreatGrandparents, GenerationNumber - 2);
        }
    }

    /// <summary>
    /// The persons of the generation, in the order of their Kekule numbers.
    /// </summary>
    public required IReadOnlyList<Person> Persons { get; init; }

    /// <summary>
    /// Number of people in the generation
    /// </summary>
    public int Count => Persons.Count;

    #endregion

    #region Statistics

    /// <summary>
    /// The earliest year of birth in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? BirthMinYear { get; init; }

    /// <summary>
    /// The latest year of birth in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? BirthMaxYear { get; init; }

    /// <summary>
    /// The rounded average year of birth in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? BirthAverageYear { get; init; }

    /// <summary>
    /// The median year of birth in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? BirthMedianYear { get; init; }

    /// <summary>
    /// The earliest year of death in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? DeathMinYear { get; init; }

    /// <summary>
    /// The latest year of death in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? DeathMaxYear { get; init; }

    /// <summary>
    /// The rounded average year of death in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? DeathAverageYear { get; init; }

    /// <summary>
    /// The median year of death in the generation, <see langword="null"/> if nobody has one.
    /// </summary>
    public int? DeathMedianYear { get; init; }

    /// <summary>
    /// Whether generation contains people that did not die already and aren't older than 110 years.
    /// </summary>
    /// <remarks>
    /// If there is at least one of those persons assume that generation could still be alive.
    /// </remarks>
    public bool MightStillBeLiving { get; init; }

    /// <summary>
    /// The year the bar of the generation ends in the timeline: the current year if the generation <see cref="MightStillBeLiving"/>,
    /// otherwise the latest year of death, or the latest year of birth if nobody has a year of death.
    /// <see langword="null"/> if nobody has a year of birth, as the generation has no bar then.
    /// </summary>
    public int? EndYear { get; init; }

    #endregion
}