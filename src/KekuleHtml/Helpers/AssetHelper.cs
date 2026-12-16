// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text.RegularExpressions;

namespace KekuleHtml;

/// <summary>
/// Reads the files of the Assets folder (stylesheet, scripts and icons), which the build embeds into the assembly and which the generated report is put together from.
/// </summary>
internal static partial class AssetHelper
{
    #region Methods

    /// <summary>
    /// Reads the embedded file <paramref name="fileName"/> (the name only, not its subfolder) without the line break at its end, as the report writes it line by line.
    /// Each placeholder in the file, written <c>/*__NAME__*/</c>, is replaced by the entry <c>NAME</c> of <paramref name="placeholders"/>.
    /// </summary>
    /// <remarks>
    /// The placeholders are replaced in a single pass, so a value which happens to look like another placeholder is left alone.
    /// This matters for values taken from the GEDCOM file. A placeholder without a value is an error, as it would end up in the report as it is.
    /// </remarks>
    public static string Read(string fileName, IReadOnlyDictionary<string, string>? placeholders = null)
    {
        using var stream = typeof(AssetHelper).Assembly.GetManifestResourceStream($"Assets.{fileName}") ?? throw new FileNotFoundException($"The asset {fileName} is not embedded.", fileName);

        using var reader = new StreamReader(stream);

        var text = reader.ReadToEnd().TrimEnd('\r', '\n');

        return PlaceholderRegex().Replace(text, match =>
        {
            if (placeholders is not null && placeholders.TryGetValue(match.Groups["name"].Value, out var value))
                return value;

            throw new InvalidOperationException($"The asset {fileName} has no value for the placeholder {match.Value}.");
        });
    }

    #endregion

    #region Helpers

    /// <summary>
    /// A placeholder in an asset, a comment like <c>/*__NAME__*/</c>.
    /// </summary>
    [GeneratedRegex(@"/\*__(?<name>[A-Z0-9_]+)__\*/")]
    private static partial Regex PlaceholderRegex();

    #endregion
}
