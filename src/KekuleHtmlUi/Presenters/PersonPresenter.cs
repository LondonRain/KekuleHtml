// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using KekuleHtml;
using System.Diagnostics;

namespace KekuleHtmlUi;

/// <summary>
/// Represents a person from the GEDCOM file, as displayed and selected in the combobox.
/// </summary>
[DebuggerDisplay("{DisplayName}")]
public class PersonPresenter(GedcomIndividualRecord person)
{
    /// <summary>
    /// The individual from the GEDCOM file.
    /// </summary>
    public GedcomIndividualRecord Person { get; init; } = person;

    /// <summary>
    /// Display name, e.g. "Max Mustermann (* 1900 - †1980)".
    /// </summary>
    public string DisplayName
    {
        get => Person.GetFormattedNameWithDates();
    }

    /// <summary>
    /// The <see cref="DisplayName"/>, which the combobox shows and filters by.
    /// </summary>
    public override string ToString() => DisplayName;
}
