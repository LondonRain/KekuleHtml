// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Globalization;
using System.Text;

namespace KekuleHtml;

/// <summary>
/// Builds the file name of the report from the start person, so the reports of different persons do not overwrite each other.
/// </summary>
internal static class ReportFileNameHelper
{
    /// <summary>
    /// Longest name taken into a file name. Windows allows 255 characters for a file name, but classically only 260 for the whole path.
    /// </summary>
    private const int MAX_NAME_LENGTH = 100;

    /// <summary>
    /// The file name for the report of <paramref name="person"/>, for example <c>kekule_Muster_Anna_1900.html</c>.
    /// The year is that of the birth, else that of the baptism.
    /// </summary>
    public static string Create(GedcomIndividualRecord person)
    {
        // without a name record the formatted name would be the localised word for "unknown", which is no name
        var name = person.GetName() == null ? null : person.GetFormattedName();
        person.TryGetBirthYear(out var year);

        return Create(name, year);
    }

    /// <summary>
    /// The file name for <paramref name="name"/> and <paramref name="year"/>. Letters, digits and hyphens of the name are kept,
    /// everything else becomes a single <c>_</c>. Without anything left of the name it is <c>kekule.html</c>, whatever the year.
    /// </summary>
    public static string Create(string? name, int? year)
    {
        var cleaned = Clean(name ?? string.Empty);

        if (cleaned.Length == 0)
            return "kekule.html";

        var suffix = year is null ? string.Empty : $"_{year.Value.ToString(CultureInfo.InvariantCulture)}";

        return $"kekule_{cleaned}{suffix}.html";
    }

    /// <summary>
    /// Reduces <paramref name="name"/> to the characters which are safe in a file name on every operating system, at most
    /// <see cref="MAX_NAME_LENGTH"/> of them. <see cref="Path.GetInvalidFileNameChars"/> is no help, outside Windows it forbids next to nothing.
    /// </summary>
    private static string Clean(string name)
    {
        var result = new StringBuilder();

        // composed, so a letter with an accent is one letter. runes, so the cut never splits a surrogate pair.
        foreach (var rune in name.Normalize().EnumerateRunes())
        {
            // the marks belong to letters of scripts which cannot compose them
            var isKept = Rune.IsLetterOrDigit(rune)
                || rune.Value == '-'
                || Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark;

            if (!isKept && (result.Length == 0 || result[^1] == '_'))
                continue;

            var next = isKept ? rune : new Rune('_');

            if (result.Length + next.Utf16SequenceLength > MAX_NAME_LENGTH)
                break;

            result.Append(next.ToString());
        }

        // a name of hyphens only, a common placeholder for an unknown name, counts as none
        return result.ToString().Trim('_', '-');
    }
}
