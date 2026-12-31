// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text;

namespace KekuleHtml;

/// <summary>
/// Provides helper methods for <see cref="Exception"/>s.
/// </summary>
public static class ExceptionHelper
{
    /// <summary>
    /// Builds a message text from an <paramref name="ex"/>, including the messages of all inner exceptions and all the stack traces.
    /// </summary>
    public static string GetMessageText(Exception ex)
    {
        var sb = new StringBuilder();

        Exception? current = ex;
        while (current != null)
        {
            sb.AppendLine(current.Message);
            sb.AppendLine(current.StackTrace);
            sb.AppendLine();
            current = current.InnerException;
        }

        return sb.ToString();
    }

    /// <summary>
    /// Builds a single line from the messages of <paramref name="ex"/> and all its inner exceptions, without the stack traces.
    /// A single line, so that a text block which is too small for it ends with an ellipsis instead of cutting off a whole line without a hint.
    /// </summary>
    public static string GetShortMessageText(Exception ex)
    {
        var messages = new List<string>();

        Exception? current = ex;
        while (current != null)
        {
            messages.Add(current.Message.ReplaceLineEndings(" "));
            current = current.InnerException;
        }

        return string.Join(' ', messages);
    }
}
