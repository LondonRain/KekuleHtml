// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Globalization;
using System.Reflection;

namespace KekuleHtml;

/// <summary>
/// Command-line / startup options shared by the console application and the UI.
/// Parsed via <see cref="CommandLineParser"/>.
/// </summary>
public sealed class AppOptions
{
    /// <summary>
    /// The GEDCOM file to load (first positional argument), or <see langword="null"/> if none was given.
    /// </summary>
    public string? GedcomPath { get; init; }

    /// <summary>
    /// Optional name filter (<c>-filterNames</c>), or <see langword="null"/> when none was given.
    /// </summary>
    /// <remarks>
    /// In the console the printed name list is filtered by this value.
    /// In the UI it pre-fills the SuggestionComboBox filter on the first load.
    /// </remarks>
    public string? FilterNames { get; init; }

    /// <summary>
    /// Number of generations to traverse (excluding the proband). Defaults to <see cref="KekuleConsts.Parameters.DefaultMaxGenerations"/>.
    /// </summary>
    public int MaxGenerations { get; init; } = KekuleConsts.Parameters.DefaultMaxGenerations;

    /// <summary>
    /// UI language/culture, or <see langword="null"/> when no valid <c>-lang</c> was given - in that case the current system culture is kept.
    /// Applied via <see cref="KekuleHtml.CultureHelper.Apply(CultureInfo?)"/>.
    /// </summary>
    public CultureInfo? Language { get; init; }

    /// <summary>
    /// Version comes from the single, central value in Directory.Build.props.
    /// </summary>
    public static string Version { get; } = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "?";
}
