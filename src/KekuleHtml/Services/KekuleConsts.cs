// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
namespace KekuleHtml;

/// <summary>
/// Shared defaults, limits and constants for the Kekule list generation, used by both the console application and the UI so they stay in sync.
/// They are grouped in a nested class per topic.
/// </summary>
public static class KekuleConsts
{
    #region Program name

    /// <summary>
    /// The name of the program. The report names it as its generator, and it is what the program calls itself towards the GitHub API,
    /// which rejects requests without a user agent.
    /// </summary>
    public const string ProgramName = "KekuleHtml";

    #endregion

    #region File extensions

    /// <summary>
    /// The file extensions of GEDCOM files.
    /// </summary>
    public static class FileExtensions
    {
        /// <summary>
        /// Primary GEDCOM file extension (including the leading dot).
        /// </summary>
        public const string Gedcom = ".ged";

        /// <summary>
        /// Alternative GEDCOM file extension (including the leading dot).
        /// </summary>
        public const string GedcomAlternative = ".gedcom";
    }

    #endregion

    #region GitHub

    /// <summary>
    /// The addresses of the project on GitHub.
    /// </summary>
    public static class GitHub
    {
        /// <summary>
        /// The repository of the project.
        /// </summary>
        public const string RepositoryUrl = "https://github.com/LondonRain/KekuleHtml";

        /// <summary>
        /// The downloads of the latest release, always redirects to the current one.
        /// </summary>
        public const string LatestReleaseUrl = RepositoryUrl + "/releases/latest";

        /// <summary>
        /// The latest release as JSON, without drafts and pre-releases. Needs no login, 60 requests per hour are allowed for each IP address.
        /// </summary>
        public const string LatestReleaseApiUrl = "https://api.github.com/repos/LondonRain/KekuleHtml/releases/latest";
    }

    #endregion

    #region Parameters

    /// <summary>
    /// The defaults and limits of the report generation.
    /// </summary>
    public static class Parameters
    {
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

        /// <summary>
        /// Largest diameter of a circle on the migration map, in pixels.
        /// </summary>
        public const int MaxCircleDiameter = 100;

        /// <summary>
        /// The births are only a small part of all events, so at the same scale the circles of the birthplaces would turn out
        /// small and hard to tell apart. Therefore every event beyond the first counts this many times for the size of a circle
        /// while the map shows the birthplaces only.
        /// </summary>
        public const int BirthCircleScale = 3;
    }

    #endregion

    #region Symbols

    /// <summary>
    /// The symbols which mark the events of a person, and the space which keeps a symbol together with its date.
    /// </summary>
    public static class Symbols
    {
        /// <summary>
        /// A no-break space (U+00A0), so a symbol never ends up alone at the end of a line, away from its date.
        /// </summary>
        public const char NoBreakSpace = '\u00A0';

        /// <summary>
        /// The dot between the details of a person (U+00B7). A no-break space in front of it keeps it from starting a line.
        /// </summary>
        public const char MiddleDot = '\u00B7';

        /// <summary>
        /// The genealogical symbol of a birth, an asterisk.
        /// </summary>
        public const string Birth = "*";

        /// <summary>
        /// The genealogical symbol of a baptism, a double tilde (U+2248).
        /// </summary>
        public const string Baptism = "≈";

        /// <summary>
        /// The symbol of a religious event like a confirmation or a bar mitzvah, a four pointed star (U+2726). No genealogical standard.
        /// </summary>
        public const string Religious = "✦";

        /// <summary>
        /// The genealogical symbol of an engagement, a small circle (U+26AC).
        /// </summary>
        public const string Engagement = "⚬";

        /// <summary>
        /// The genealogical symbol of a marriage, two interlocked rings (U+26AD).
        /// </summary>
        public const string Marriage = "⚭";

        /// <summary>
        /// The genealogical symbol of a divorce, two separated rings (U+26AE).
        /// </summary>
        public const string Divorce = "⚮";

        /// <summary>
        /// The symbol of a residence, a house (U+2302).
        /// </summary>
        public const string Residence = "⌂";

        /// <summary>
        /// The symbol of an education or graduation, a graduation cap (U+1F393). The variation selector (U+FE0E) asks for text instead of a colourful emoji.
        /// </summary>
        public const string Education = "\U0001F393\uFE0E";

        /// <summary>
        /// The symbol of an act of law like a naturalisation or a marriage licence, the section sign (U+00A7). No genealogical standard.
        /// </summary>
        public const string Legal = "§";

        /// <summary>
        /// The symbol of an event the file describes itself, a bullet (U+2022).
        /// </summary>
        public const string FreeEvent = "•";

        /// <summary>
        /// The symbol of an emigration, an arrow away (U+2192).
        /// </summary>
        public const string Emigration = "→";

        /// <summary>
        /// The symbol of an immigration, an arrow back (U+2190).
        /// </summary>
        public const string Immigration = "←";

        /// <summary>
        /// The symbol of an occupation and of a retirement, hammer and pick (U+2692). The variation selector (U+FE0E) asks for text instead of a colourful emoji.
        /// </summary>
        public const string Occupation = "\u2692\uFE0E";

        /// <summary>
        /// The genealogical symbol of a death, a dagger (U+2020).
        /// </summary>
        public const string Death = "†";

        /// <summary>
        /// The genealogical symbol of a burial, a coffin (U+26B0). The variation selector (U+FE0E) asks for text instead of a colourful emoji.
        /// </summary>
        public const string Burial = "\u26B0\uFE0E";

        /// <summary>
        /// The genealogical symbol of a cremation, a funeral urn (U+26B1). The variation selector (U+FE0E) asks for text instead of a colourful emoji.
        /// </summary>
        public const string Cremation = "\u26B1\uFE0E";
    }

    #endregion

    #region Mary Hill colours

    /// <summary>
    /// The hex colours of the four Mary Hill grandparent lines. Reached through MaryHillColourExtensions.ToHex().
    /// </summary>
    /// <remarks>
    /// <para>
    /// These values are verified for distinguishability under red-green colour vision deficiency (deuteranopia and
    /// protanopia, roughly 99% of all cases). MaryHillPaletteTests fails if an edit breaks that, so run the tests afterwards.
    /// </para>
    /// <para>
    /// <see cref="Green"/> is deliberately teal rather than a pure green. Red-green deficiency knocks out the red-green axis of colour
    /// perception while leaving the blue-yellow axis intact, so a green carrying a blue component stays distinguishable,
    /// whereas a pure green around 135 degrees collapses onto red.
    /// </para>
    /// <para>
    /// Green value from Paul Tol, "Colour Schemes" (SRON/EPS/TN/09-002), scheme "Vibrant", colour "teal",
    /// https://sronpersonalpages.nl/~pault/
    /// </para>
    /// </remarks>
    public static class MaryHillColours
    {
        /// <summary>
        /// The colour of <see cref="MaryHillColour.Blue"/>.
        /// </summary>
        public const string Blue = "#133fb9";

        /// <summary>
        /// The colour of <see cref="MaryHillColour.Green"/>, a teal, see above.
        /// </summary>
        public const string Green = "#009988";

        /// <summary>
        /// The colour of <see cref="MaryHillColour.Red"/>.
        /// </summary>
        public const string Red = "#be2323";

        /// <summary>
        /// The colour of <see cref="MaryHillColour.Yellow"/>.
        /// </summary>
        public const string Yellow = "#f5af00";
    }

    #endregion
}
