// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Collections.Frozen;

namespace KekuleHtml;

/// <summary>
/// Aggregates the migration points and persons into research focus cards.
/// </summary>
public static class ResearchFocusBuilder
{
    #region Build

    /// <summary>
    /// Builds the research focus cards: one per Mary-Hill line plus a final "total" card.
    /// </summary>
    /// <remarks>
    /// Places are counted by <em>events</em> (a person can appear several times), surnames by <em>persons</em> (each person once).
    /// The total card carries only the key figures, since the detailed lists already appear on the four line cards.
    /// </remarks>
    public static IReadOnlyList<ResearchFocusCard> Build(FamilyTree familyTree, IEnumerable<MigrationPoint> points, int topListLength)
    {
        // "Ahnenschwund" duplicates would otherwise inflate person and surname counts.
        var persons = familyTree.AllPersons.Where(p => !p.IsDuplicate).ToList();

        // Build the cards for 4 the colour lines.
        var cards = new List<ResearchFocusCard>();

        foreach (var colour in Enum.GetValues<MaryHillColour>())
        {
            var linePersons = persons.Where(p => p.Colour == colour).ToList();
            var linePoints = points.Where(p => p.Person.Colour == colour).ToList();

            cards.Add(BuildCard(
                colour,
                GetSurnameForMaryHillLine(familyTree, colour),
                linePersons,
                linePoints,
                topListLength));
        }

        // Add total card over all lines: key figures only.
        cards.Add(BuildCard(null, null, persons, points, topListLength, true));

        return cards;
    }

    /// <summary>
    /// Builds the card of one line from its <paramref name="persons"/> and <paramref name="points"/>, with the <paramref name="topListLength"/> most frequent places and surnames.
    /// The card over all lines (<paramref name="isTotalCard"/>) gets the key figures only.
    /// </summary>
    private static ResearchFocusCard BuildCard(
        MaryHillColour? colour,
        string? surnameForMaryHillLine,
        IEnumerable<Person> persons,
        IEnumerable<MigrationPoint> points,
        int topListLength,
        bool isTotalCard = false)
    {
        List<CountedItem> topPlaces = [];
        List<CountedItem> topSurnames = [];

        if (!isTotalCard)
        {
            // different places may share a short name, so they are counted by the name as written in the file
            topPlaces = points.GroupBy(p => p.PlaceName)
                              .Select(g => new CountedItem(g.First().PlaceShortName, g.First().PlaceLongName, g.Count())) // events per place
                              .OrderByDescending(i => i.Count)
                              .ThenBy(i => i.Label)
                              .Take(topListLength)
                              .ToList();

            topSurnames = persons.Where(p => !IsUnknownSurname(p.Surname))
                                 .GroupBy(p => p.Surname)
                                 .Select(g => new CountedItem(g.Key, g.Key, g.Count())) // persons per surname
                                 .OrderByDescending(i => i.Count)
                                 .ThenBy(i => i.Label)
                                 .Take(topListLength)
                                 .ToList();
        }

        return new ResearchFocusCard
        {
            Colour = colour,
            AncestorName = surnameForMaryHillLine,
            PersonCount = persons.Count(),
            PlaceCount = points.Select(p => p.PlaceName).Distinct().Count(),
            SurnameCount = persons.Select(p => p.Surname).Where(s => !IsUnknownSurname(s)).Distinct().Count(),
            TopPlaces = topPlaces,
            TopSurnames = topSurnames
        };
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Gets the surname of the grandparent the line of <paramref name="colour"/> starts at, or <see langword="null"/> if that grandparent is unknown.
    /// </summary>
    private static string? GetSurnameForMaryHillLine(FamilyTree familyTree, MaryHillColour colour)
    {
        ulong kekuleNumber = colour switch
        {
            MaryHillColour.Blue => 4,
            MaryHillColour.Green => 5,
            MaryHillColour.Red => 6,
            MaryHillColour.Yellow => 7,
            _ => throw new InvalidOperationException($"Unexpected colour {colour}!")
        };

        var surname = familyTree.GetPerson(kekuleNumber)?.Surname;

        return string.IsNullOrWhiteSpace(surname) ? null : surname;
    }

    /// <summary>
    /// Placeholder surnames that stand for an unknown family name rather than a real one.
    /// GEDCOM has no official placeholder, but these are the widely documented conventions.
    /// </summary>
    /// <remarks>
    /// Values are stored already normalized (see <see cref="IsUnknownSurname(string?)"/>).
    /// </remarks>
    private static readonly FrozenSet<string> _UnknownSurnamePlaceholders = new[]
    {
        // Nomen Nescio
        "NN",
        // Last Name Unknown
        "LNU",
        // First Name Unknown
        "FNU",
        // Maiden Name Unknown
        "MNU",
        // Do Not Know
        "DNK",
        // Unknown
        "UNK",
        "UNKNOWN",
        "UNBEKANNT",
        "?",
        // from Kennedy gedcom example
        "(-----)",
        // our own Unknown resource that happens as a fallback when a person has no surname set
        Resources.NameUnknown.ToUpperInvariant(),
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="surname"/> does not denote a real family name:
    /// either it is empty/whitespace or it is one of the documented "unknown surname" placeholders.
    /// Matching is case-insensitive and ignores dots and spaces, so <c>N.N.</c>, <c>n. n.</c> and <c>NN</c> all match.
    /// </summary>
    private static bool IsUnknownSurname(string? surname)
    {
        if (string.IsNullOrWhiteSpace(surname))
            return true;

        var normalized = surname.Replace(".", string.Empty).Replace(" ", string.Empty).ToUpperInvariant();

        return _UnknownSurnamePlaceholders.Contains(normalized);
    }

    #endregion
}
