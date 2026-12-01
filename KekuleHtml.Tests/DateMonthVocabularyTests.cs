// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using KekuleHtml.Helpers;

namespace KekuleHtml.Tests;

/// <summary>
/// Tests the month vocabularies of <see cref="DateMonthVocabulary"/>, so a further input language can be added without breaking the others.
/// </summary>
[TestClass]
public sealed class DateMonthVocabularyTests
{
    [TestMethod]
    public void Every_vocabulary_covers_all_twelve_months()
    {
        foreach (var vocabulary in DateMonthVocabulary.All)
        {
            var months = vocabulary.Entries.Select(entry => entry.Month).Distinct().Order().ToList();

            CollectionAssert.AreEqual(Enumerable.Range(1, 12).ToList(), months, vocabulary.Name);
        }
    }

    [TestMethod]
    public void A_spelling_never_means_different_months_in_different_vocabularies()
    {
        var conflicts = DateMonthVocabulary.All
            .SelectMany(vocabulary => vocabulary.Entries)
            .GroupBy(entry => entry.Spelling, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Select(entry => entry.Month).Distinct().Count() > 1)
            .Select(group => group.Key)
            .ToList();

        Assert.AreEqual(0, conflicts.Count, string.Join(", ", conflicts));
    }

    [TestMethod]
    [DataRow("JAN", 1)]
    [DataRow("jan", 1)]
    [DataRow("Mai", 5)]
    [DataRow("MAY", 5)]
    [DataRow("Mär", 3)]
    [DataRow("MÄR", 3)]
    [DataRow("Maerz", 3)]
    [DataRow("Mrz", 3)]
    [DataRow("Sept", 9)]
    [DataRow("Okt", 10)]
    [DataRow("OCT", 10)]
    [DataRow("Dez", 12)]
    [DataRow("DEC", 12)]
    public void TryGetMonth_finds_the_month_of_every_language_ignoring_case(string spelling, int expectedMonth)
    {
        Assert.IsTrue(DateMonthVocabulary.TryGetMonth(spelling, out var month));
        Assert.AreEqual(expectedMonth, month);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("Juno")]
    [DataRow("Mars")]
    [DataRow("Jänner")]
    [DataRow("NNN")]
    public void TryGetMonth_rejects_unknown_spellings(string spelling)
    {
        Assert.IsFalse(DateMonthVocabulary.TryGetMonth(spelling, out _));
    }
}
