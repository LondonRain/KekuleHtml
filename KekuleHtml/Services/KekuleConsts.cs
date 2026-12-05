// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
namespace KekuleHtml;

/// <summary>
/// Shared defaults, limits and constants for the Kekule list generation, used by both the console application and the UI so they stay in sync.
/// </summary>
public static class KekuleConsts
{
    #region File extensions

    /// <summary>
    /// Primary GEDCOM file extension (including the leading dot).
    /// </summary>
    public const string GedcomExtension = ".ged";

    /// <summary>
    /// Alternative GEDCOM file extension (including the leading dot).
    /// </summary>
    public const string GedcomExtensionAlternative = ".gedcom";

    #endregion

    #region Parameters

    /// <summary>
    /// Default number of generations to traverse (excluding the proband, i.e. G1..G{value}).
    /// </summary>
    public const int DefaultMaxGenerations = 20;

    /// <summary>
    /// Smallest sensible number of generations (allow to visualize one person's history).
    /// </summary>
    public const int MinGenerations = 0;

    /// <summary>
    /// Highest number of generations that can be represented with the Kekule number's data
    /// type (<see cref="ulong"/>): generation 63's largest Kekule number is 2^64-1 = ulong.MaxValue.
    /// </summary>
    public const int MaxGenerations = 63;

    /// <summary>
    /// Number of entries shown in each "research focus" top list (top places / top surnames).
    /// </summary>
    public const int TopListLength = 5;

    #endregion

    #region Symbols

    /// <summary>
    /// A no-break space (U+00A0), so a symbol never ends up alone at the end of a line, away from its date.
    /// </summary>
    public const char NoBreakSpace = '\u00A0';

    #endregion

    #region Mary Hill colours

    /* Hex colours of the four Mary Hill grandparent lines. Reached through MaryHillColourExtensions.ToHex().
     * 
     * These values are verified for distinguishability under red-green colour vision deficiency (deuteranopia and
     * protanopia, roughly 99% of all cases). MaryHillPaletteTests fails if an edit breaks that, so run the tests afterwards.
     * 
     * GreenHex is deliberately teal rather than a pure green. Red-green deficiency knocks out the red-green axis of colour
     * perception while leaving the blue-yellow axis intact, so a green carrying a blue component stays distinguishable,
     * whereas a pure green around 135 degrees collapses onto red.
     * 
     * Green value from Paul Tol, "Colour Schemes" (SRON/EPS/TN/09-002), scheme "Vibrant", colour "teal",
     * https://sronpersonalpages.nl/~pault/
     */

    /// <summary>
    /// The colour of <see cref="MaryHillColour.Blue"/>.
    /// </summary>
    public const string BlueHex = "#133fb9";

    /// <summary>
    /// The colour of <see cref="MaryHillColour.Green"/>, a teal, see above.
    /// </summary>
    public const string GreenHex = "#009988";

    /// <summary>
    /// The colour of <see cref="MaryHillColour.Red"/>.
    /// </summary>
    public const string RedHex = "#be2323";

    /// <summary>
    /// The colour of <see cref="MaryHillColour.Yellow"/>.
    /// </summary>
    public const string YellowHex = "#f5af00";

    #endregion
}
