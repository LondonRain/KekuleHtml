// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text;

namespace KekuleHtml;

/// <summary>
/// Provides helper methods for writing html.
/// </summary>
public static class HtmlHelper
{
    /// <summary>
    /// Escapes <paramref name="value"/> for text and for quoted attributes. Only the characters with a meaning in html become entities,
    /// all others are written as they are, the report is utf-8. The no-break space is an entity as well: in the source it cannot be told from a plain space.
    /// </summary>
    public static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        var escaped = new StringBuilder(value.Length);

        foreach (var c in value)
        {
            switch (c)
            {
                case '&':
                    escaped.Append("&amp;");
                    break;
                case '<':
                    escaped.Append("&lt;");
                    break;
                case '>':
                    escaped.Append("&gt;");
                    break;
                case '"':
                    escaped.Append("&quot;");
                    break;
                case '\'':
                    escaped.Append("&#39;");
                    break;
                case KekuleConsts.Symbols.NoBreakSpace:
                    escaped.Append("&nbsp;");
                    break;
                default:
                    escaped.Append(c);
                    break;
            }
        }

        return escaped.ToString();
    }
}
