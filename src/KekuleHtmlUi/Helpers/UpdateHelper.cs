// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using KekuleHtml;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace KekuleHtmlUi;

/// <summary>
/// Looks for a newer release of this program on GitHub.
/// </summary>
public static class UpdateHelper
{
    /// <summary>
    /// Returns the version of the latest release if it is newer than the running one, otherwise <see langword="null"/>.
    /// Throws if GitHub cannot be reached within ten seconds or answers with something unexpected.
    /// </summary>
    public static async Task<string?> GetNewerVersionAsync()
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(KekuleConsts.GitHub.UserAgent);

        var release = await client.GetFromJsonAsync<JsonElement>(KekuleConsts.GitHub.LatestReleaseApiUrl);

        // the tags are named like v2.2.1
        var latestVersion = release.GetProperty("tag_name").GetString()!.TrimStart('v');

        return ParseVersion(latestVersion) > ParseVersion(AppOptions.Version) ? latestVersion : null;
    }

    /// <summary>
    /// Parses <paramref name="text"/> and fills up missing parts with zeros.
    /// Some releases have four parts, and <see cref="Version"/> takes 2.2.0.0 for newer than 2.2.0.
    /// </summary>
    private static Version ParseVersion(string text)
    {
        var version = Version.Parse(text);
        return new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0));
    }
}
