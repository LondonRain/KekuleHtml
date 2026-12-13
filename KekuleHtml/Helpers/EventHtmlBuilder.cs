// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;

namespace KekuleHtml;

/// <summary>
/// Turns the <see cref="PersonEvent"/>s of a person into the html of their entries, like "⚭ 1915 (civil)", for the popups of the map
/// and the details of the ancestor list. Both come from here, so they agree on the order, on what is merged and on how an entry reads.
/// </summary>
internal static class EventHtmlBuilder
{
    #region Variables

    /// <summary>
    /// Stands for a month or day a date does not have, so that it counts as the end of its year or month.
    /// </summary>
    private const int UNKNOWN_PART = 99;

    #endregion

    #region Methods

    /// <summary>
    /// The entries of a popup for the <paramref name="events"/> of one person at one place: with years, without the place.
    /// </summary>
    public static IEnumerable<string> ForPopup(IEnumerable<PersonEvent> events) => Build(
        events,
        (kind, e) => GetYears(kind, e) is (var from, var to) ? FormatYears(from, to) : null,
        _ => null,
        new HashSet<PointOrigin>());

    /// <summary>
    /// The entries of the ancestor list for all <paramref name="events"/> of one person: with full dates and the places.
    /// The dates of the kinds in <paramref name="datedAbove"/> are left out.
    /// </summary>
    public static IEnumerable<string> ForList(IEnumerable<PersonEvent> events, IReadOnlySet<PointOrigin> datedAbove) => Build(
        events,
        (_, e) => GedcomRecordExtensions.FormatDate(e.Date),
        e => e.Place,
        datedAbove);

    #endregion

    #region Helpers

    /// <summary>
    /// Makes the entries of the <paramref name="events"/> of one person and puts them in order: birth and baptism first, death and
    /// burial last. In between the entries without a date come first, then the others by their date. Entries which tell nothing are left out.
    /// </summary>
    private static IEnumerable<string> Build(
        IEnumerable<PersonEvent> events,
        Func<EventVocabulary, PersonEvent, string?> describeDates,
        Func<PersonEvent, GedcomPlace?> selectPlace,
        IReadOnlySet<PointOrigin> datedAbove)
    {
        var entries = new List<(PointOrigin Origin, int DateKey, string? Html)>();

        // one kind after the other: the vocabularies give the order of the entries which have the same date or none
        foreach (var kind in EventVocabulary.All)
        {
            var ofKind = events.Where(e => e.PointOrigin == kind.Origin);

            // residences and censuses would crowd the entries, so those at one place make one of them
            if (kind.MergesYears)
            {
                entries.AddRange(ofKind
                    .GroupBy(e => selectPlace(e)?.Name)
                    .Select(g => BuildMerged(kind, g.ToList(), selectPlace(g.First()).GetShortName())));

                continue;
            }

            // every other event gets an entry of its own, e.g. a civil and a religious marriage of the same year
            entries.AddRange(ofKind.Select(e =>
            {
                var isDatedAbove = datedAbove.Contains(kind.Origin);
                var dates = isDatedAbove ? null : describeDates(kind, e);
                var html = BuildEntry(kind, dates, e.Detail, selectPlace(e).GetShortName(), isDatedAbove);

                return (kind.Origin, GetDateKey(e.Date), html);
            }));
        }

        // the ordering is stable, so entries of the same date keep the order of their kinds and of the file
        return entries
            .Where(e => e.Html != null)
            .OrderBy(e => GetRank(e.Origin))
            .ThenBy(e => e.DateKey)
            .Select(e => e.Html!);
    }

    /// <summary>
    /// One entry for all <paramref name="events"/> of a kind at a <paramref name="place"/>: from the first to the last year.
    /// </summary>
    private static (PointOrigin Origin, int DateKey, string? Html) BuildMerged(EventVocabulary kind, IReadOnlyList<PersonEvent> events, string? place)
    {
        var years = events.Select(e => GetYears(kind, e)).OfType<(int From, int To)>().ToList();

        // an event which lasts several years counts with its last year as well
        var dates = years.Count == 0 ? null : FormatYears(years.Min(y => y.From), years.Max(y => Math.Max(y.From, y.To)));

        var dateKey = events.Select(e => GetDateKey(e.Date)).Where(key => key > 0).DefaultIfEmpty(0).Min();

        return (kind.Origin, dateKey, BuildEntry(kind, dates, detail: null, place, isDatedAbove: false));
    }

    /// <summary>
    /// The html of one entry, like "⚭ 1915 (civil) in Bonn" or "⚒ 1920 Baker", <see langword="null"/> if there is nothing to tell.
    /// What comes from the GEDCOM file is escaped. <paramref name="isDatedAbove"/> says that the reader finds the date above,
    /// so it is left out of <paramref name="dates"/>.
    /// </summary>
    private static string? BuildEntry(EventVocabulary kind, string? dates, string? detail, string? place, bool isDatedAbove)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(dates))
            parts.Add(HtmlHelper.Escape(dates));

        // a detail is an addition in parentheses behind a date, unless it is what the entry is about, like the name of an occupation
        if (detail != null)
            parts.Add(kind.IsDetailSubject || parts.Count == 0 ? HtmlHelper.Escape(detail) : $"({HtmlHelper.Escape(detail)})");

        // "in" needs something in front of it: the date or the detail here, or the date above
        if (place != null)
            parts.Add(HtmlHelper.Escape(parts.Count > 0 || isDatedAbove ? string.Format(Resources.HtmlEventPlace, place) : place));

        if (parts.Count == 0)
            return null;

        // the symbol never stands alone at the end of a line
        var symbol = HtmlHelper.Escape($"{kind.Symbol}{KekuleConsts.Symbols.NoBreakSpace}");

        return symbol + string.Join(" ", parts);
    }

    /// <summary>
    /// The first and the last year of <paramref name="personEvent"/>, both the same unless events of the <paramref name="kind"/>
    /// may last. <see langword="null"/> without a year.
    /// </summary>
    private static (int From, int To)? GetYears(EventVocabulary kind, PersonEvent personEvent)
    {
        if (personEvent.Date?.TryGetYear1(out var from) != true)
            return null;

        var to = from;

        if (kind.HasPeriod && personEvent.Date.TryGetYear2(out var last))
            to = last;

        return (from!.Value, to!.Value);
    }

    /// <summary>
    /// A year, or a span of years only with a second year which differs from the first.
    /// </summary>
    private static string FormatYears(int from, int to) => from == to ? $"{from}" : $"{from} - {to}";

    /// <summary>
    /// Where the events of the <paramref name="origin"/> stand, no matter what their date is: a life starts with birth and baptism
    /// and ends with death and burial.
    /// </summary>
    private static int GetRank(PointOrigin origin) => origin switch
    {
        PointOrigin.Birth => 0,
        PointOrigin.Baptism => 1,
        PointOrigin.Death => 3,
        PointOrigin.Burial => 4,
        _ => 2
    };

    /// <summary>
    /// <paramref name="date"/> as a number to sort by: year, month and day. A range counts with its start, 0 without a date.
    /// </summary>
    private static int GetDateKey(GedcomDate? date)
    {
        if (GedcomDateLocalizer.GetSortKey(date?.DateString, UNKNOWN_PART) is int key)
            return key;

        // a spelling which is not understood still counts with its year
        return date?.TryGetYear1(out var year) == true ? (year!.Value * 10000) + (UNKNOWN_PART * 100) + UNKNOWN_PART : 0;
    }

    #endregion
}
