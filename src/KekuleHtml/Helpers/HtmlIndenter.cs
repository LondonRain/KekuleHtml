// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text;

namespace KekuleHtml;

/// <summary>
/// Indents generated html by the nesting of its elements, so the code which writes it needs no indentation of its own.
/// Only the whitespace in front of a line changes. The content of <c>script</c>, <c>style</c>, <c>textarea</c> and <c>pre</c>
/// stays as it is, a browser would show or run it differently otherwise.
/// </summary>
public static class HtmlIndenter
{
    #region Variables

    /// <summary>
    /// The number of spaces for one level of nesting.
    /// </summary>
    private const int INDENT_SIZE = 4;

    /// <summary>
    /// The elements whose content is text, not markup.
    /// </summary>
    private static readonly HashSet<string> _RawElements = ["script", "style", "textarea", "pre"];

    /// <summary>
    /// The elements which have no end tag, whether the writer closes them (<c>&lt;br/&gt;</c>) or not (<c>&lt;br&gt;</c>).
    /// </summary>
    private static readonly HashSet<string> _VoidElements = ["area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr"];

    #endregion

    #region Methods

    /// <summary>
    /// Indents each line of <paramref name="html"/> by the number of elements which are open at its start. A line which starts with an end tag
    /// is indented like the start tag it closes, the further lines of a tag (its attributes) or of a comment by one level more.
    /// The line endings stay as they are. Markup which is not balanced does no harm: an end tag without a start tag is ignored,
    /// an element which is never closed ends with the end tag of the one around it.
    /// </summary>
    public static string Format(string html)
    {
        var output = new StringBuilder(html.Length);

        // the elements which are open at the current position, the innermost last.
        // a list and not just a counter: an end tag looks up its start tag by name, so a stray end tag or an element which was never closed cannot shift the rest.
        var open = new List<string>();

        // the position in the input. everything before it has been copied to the output.
        var i = 0;

        // whether the next character is the first one of a line, where the old indentation is replaced by the one for the current nesting
        var atLineStart = true;

        // the input is walked once, from its start to its end. each pass handles one piece: the start of a line, a line break, a character of text or a whole tag.
        while (i < html.Length)
        {
            if (atLineStart)
            {
                atLineStart = false;

                // the old indentation is dropped, the new one depends on the nesting at this point.
                // an end tag at the start of a line has to step out before it is written, see GetLineLevel
                SkipBlanks(html, ref i);
                AppendIndent(output, html, i, GetLineLevel(html, i, open));

                continue;
            }

            var c = html[i];

            if (c == '\n')
            {
                // the line break is copied as it is. a carriage return in front of it was copied with the text, so \r\n stays \r\n and a lone \n stays a lone \n
                output.Append(c);
                i++;
                atLineStart = true;
            }
            else if (!IsTagStart(html, i))
            {
                // text, which is copied as it is. a less-than sign which starts no tag counts as text, too.
                output.Append(c);
                i++;
            }
            else
            {
                var start = i;

                // the whole tag, comment or declaration is copied in one go, as it may run over several lines. i is behind it afterwards.
                // its further lines are indented one level more than the nesting at its start, which is the number of open elements.
                AppendTag(output, html, ref i, open.Count + 1);

                var isEndTag = html[start + 1] == '/';
                var name = ReadName(html, start + (isEndTag ? 2 : 1));

                // a comment or a declaration like the doctype has no name and does not change the nesting
                if (name.Length == 0)
                    continue;

                if (isEndTag)
                {
                    // an end tag closes the innermost open element of its name, and with it everything which was left open inside.
                    // without an open element of this name it closes nothing and is ignored.
                    var index = open.LastIndexOf(name);

                    if (index >= 0)
                        open.RemoveRange(index, open.Count - index);
                }
                else if (html[i - 2] != '/' && !_VoidElements.Contains(name))
                {
                    // a start tag opens a level, unless its slash in front of the closing bracket (<br/>) or its kind (<br>) says it has no content.
                    // the root element does not indent the document: head and body start at the left edge, as usual.
                    if (name != "html")
                        open.Add(name);

                    // the content of these elements is text, not markup, and is copied as it is up to the end tag.
                    // if that tag starts a line of its own, it is not written yet and the next pass indents it like a tag.
                    if (_RawElements.Contains(name))
                        atLineStart = AppendRawContent(output, html, ref i, name);
                }
            }
        }

        return output.ToString();
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The level a line which starts at <paramref name="i"/> is indented to: the number of open elements, or for an end tag the number of those around the element it closes.
    /// </summary>
    private static int GetLineLevel(string html, int i, List<string> open)
    {
        if (html.AsSpan(i).StartsWith("</"))
        {
            // the end tag stands level with its start tag, which is the open element it is going to close
            var index = open.LastIndexOf(ReadName(html, i + 2));

            if (index >= 0)
                return index;
        }

        return open.Count;
    }

    /// <summary>
    /// A less-than sign starts a tag only in front of a name, a slash or an exclamation mark, otherwise it is text.
    /// </summary>
    private static bool IsTagStart(string html, int i)
    {
        return html[i] == '<' && i + 1 < html.Length && (char.IsAsciiLetter(html[i + 1]) || html[i + 1] is '/' or '!');
    }

    /// <summary>
    /// Copies the tag, comment or declaration which starts at <paramref name="i"/> and moves <paramref name="i"/> behind it.
    /// Its further lines are indented to <paramref name="level"/>, unless they belong to the value of an attribute.
    /// </summary>
    private static void AppendTag(StringBuilder output, string html, ref int i, int level)
    {
        var isComment = string.CompareOrdinal(html, i, "<!--", 0, 4) == 0;

        // the quote which opened the current attribute value, or nothing. a bracket inside the quotes does not end the tag,
        // and a line break inside them belongs to the value and is left alone.
        var quote = '\0';

        while (i < html.Length)
        {
            var c = html[i++];

            output.Append(c);

            if (isComment)
            {
                // a comment ends at "-->", a quote in its text is none
                if (c == '>' && html[i - 2] == '-' && html[i - 3] == '-')
                    return;
            }
            else if (quote != '\0')
            {
                // inside an attribute value only the same quote ends it
                if (c == quote)
                    quote = '\0';
            }
            else if (c is '"' or '\'')
            {
                quote = c;
            }
            else if (c == '>')
            {
                return;
            }

            // a line break between the attributes: the next line gets the indentation of a continued tag
            if (c == '\n' && quote == '\0')
            {
                SkipBlanks(html, ref i);
                AppendIndent(output, html, i, level);
            }
        }
    }

    /// <summary>
    /// Copies the content of the element <paramref name="name"/>, which starts at <paramref name="i"/>, up to its end tag as it is.
    /// The whitespace in front of the end tag counts as content for a textarea and for pre, not for a script or a stylesheet:
    /// their end tag is left to the caller, which indents it, if it stands in a line of its own (and then the result is <see langword="true"/>).
    /// </summary>
    private static bool AppendRawContent(StringBuilder output, string html, ref int i, string name)
    {
        // the end tag of an element is the first one of its name, as the content of a raw element cannot contain markup.
        // without one, the rest of the input is its content.
        var end = html.IndexOf($"</{name}", i, StringComparison.OrdinalIgnoreCase);

        if (end < 0)
            end = html.Length;

        if (name is "script" or "style")
        {
            // is there nothing but whitespace between the start of the line and the end tag? then the tag starts a line of its own
            var lineStart = html.LastIndexOf('\n', end - 1) + 1;

            if (html.AsSpan(lineStart, end - lineStart).IsWhiteSpace())
            {
                // the content stops at the line break in front of the line, and the tag is written like any other one
                output.Append(html, i, lineStart - i);
                i = lineStart;

                return true;
            }
        }

        output.Append(html, i, end - i);
        i = end;

        return false;
    }

    /// <summary>
    /// Moves <paramref name="i"/> over the spaces and tabs it points at.
    /// </summary>
    private static void SkipBlanks(string html, ref int i)
    {
        while (i < html.Length && html[i] is ' ' or '\t')
            i++;
    }

    /// <summary>
    /// Writes the indentation for the line which starts at <paramref name="i"/>, but not for a blank line, which stays free of trailing whitespace.
    /// </summary>
    private static void AppendIndent(StringBuilder output, string html, int i, int level)
    {
        if (i < html.Length && html[i] is not ('\r' or '\n'))
            output.Append(' ', level * INDENT_SIZE);
    }

    /// <summary>
    /// The lowercase name which starts at <paramref name="start"/>, empty for a comment or a declaration.
    /// </summary>
    private static string ReadName(string html, int start)
    {
        var end = start;

        while (end < html.Length && (char.IsAsciiLetterOrDigit(html[end]) || html[end] is '-' or ':'))
            end++;

        return html[start..end].ToLowerInvariant();
    }

    #endregion
}
