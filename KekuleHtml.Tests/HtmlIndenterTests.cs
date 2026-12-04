// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
namespace KekuleHtml.Tests;

/// <summary>
/// Guards that <see cref="HtmlIndenter"/> changes nothing but the whitespace in front of the lines, and leaves alone
/// whatever a browser reads as text, not as markup.
/// </summary>
[TestClass]
public sealed class HtmlIndenterTests
{
    #region Tests

    [TestMethod]
    public void Elements_are_indented_by_their_nesting()
    {
        AssertFormats("""
            <div>
            <p>text</p>
            <ul>
            <li>one</li>
            <li>two</li>
            </ul>
            </div>
            """, """
            <div>
                <p>text</p>
                <ul>
                    <li>one</li>
                    <li>two</li>
                </ul>
            </div>
            """);
    }

    [TestMethod]
    public void Old_indentation_is_replaced()
    {
        AssertFormats("""
                <div>
              <p>text</p>
                    </div>
            """, """
            <div>
                <p>text</p>
            </div>
            """);
    }

    [TestMethod]
    public void The_root_element_does_not_indent_the_document()
    {
        AssertFormats("""
            <!DOCTYPE html>
            <html lang="en">
            <head>
            <title>Title</title>
            </head>
            <body>
            <p>text</p>
            </body>
            </html>
            """, """
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <title>Title</title>
            </head>
            <body>
                <p>text</p>
            </body>
            </html>
            """);
    }

    [TestMethod]
    public void Elements_without_an_end_tag_open_no_level()
    {
        AssertFormats("""
            <head>
            <meta charset="utf-8"/>
            <link rel="stylesheet" href="a.css">
            <p>one<br>two<br/>three</p>
            <title>Title</title>
            </head>
            """, """
            <head>
                <meta charset="utf-8"/>
                <link rel="stylesheet" href="a.css">
                <p>one<br>two<br/>three</p>
                <title>Title</title>
            </head>
            """);
    }

    [TestMethod]
    public void The_further_lines_of_a_tag_are_indented_one_level_more()
    {
        AssertFormats("""
            <div>
            <rect
            x="1"
            y="2">
            text
            </rect>
            <line
                  x1="1"
            x2="2"/>
            <p>after</p>
            </div>
            """, """
            <div>
                <rect
                    x="1"
                    y="2">
                    text
                </rect>
                <line
                    x1="1"
                    x2="2"/>
                <p>after</p>
            </div>
            """);
    }

    [TestMethod]
    public void A_comment_is_no_markup_and_its_further_lines_are_indented_one_level_more()
    {
        AssertFormats("""
            <head>
            <!-- one <b> and it's
                 two -->
            <title>Title</title>
            </head>
            """, """
            <head>
                <!-- one <b> and it's
                    two -->
                <title>Title</title>
            </head>
            """);
    }

    [TestMethod]
    public void The_content_of_script_style_and_textarea_stays_as_it_is()
    {
        AssertFormats("""
            <body>
            <script>
            if (a < b) {
                run("<div>");
            }
            </script>
            <style>
            p
            {
                color: red;
            }
            </style>
            <textarea>
              keep
            </textarea>
            <p>after</p>
            </body>
            """, """
            <body>
                <script>
            if (a < b) {
                run("<div>");
            }
                </script>
                <style>
            p
            {
                color: red;
            }
                </style>
                <textarea>
              keep
            </textarea>
                <p>after</p>
            </body>
            """);
    }

    [TestMethod]
    public void A_script_without_content_is_closed_in_its_line()
    {
        AssertFormats("""
            <head>
            <script src="a.js"
            integrity="abc"></script>
            <title>Title</title>
            </head>
            """, """
            <head>
                <script src="a.js"
                    integrity="abc"></script>
                <title>Title</title>
            </head>
            """);
    }

    [TestMethod]
    public void A_line_break_in_an_attribute_value_is_kept()
    {
        AssertFormats("""
            <p title="one
              two">text</p>
            """, """
            <p title="one
              two">text</p>
            """);
    }

    [TestMethod]
    public void An_end_tag_without_a_start_tag_is_ignored()
    {
        AssertFormats("""
            <div>
            </a>
            <p>text</p>
            </div>
            <p>after</p>
            """, """
            <div>
                </a>
                <p>text</p>
            </div>
            <p>after</p>
            """);
    }

    [TestMethod]
    public void An_end_tag_closes_the_elements_inside_which_were_left_open()
    {
        AssertFormats("""
            <div>
            <span>
            <p>text</p>
            </div>
            <p>after</p>
            """, """
            <div>
                <span>
                    <p>text</p>
            </div>
            <p>after</p>
            """);
    }

    [TestMethod]
    public void Line_endings_stay_as_they_are()
    {
        Assert.AreEqual("<div>\r\n    <p>text</p>\n\r\n    <p>more</p>\r\n</div>\n", HtmlIndenter.Format("<div>\r\n<p>text</p>\n\r\n<p>more</p>\r\n</div>\n"));
    }

    [TestMethod]
    public void A_second_pass_changes_nothing()
    {
        var once = HtmlIndenter.Format("<div>\n<script>\nx\n</script>\n<p\na=\"b\">t</p>\n<!-- c\nd -->\n</div>\n");

        Assert.AreEqual(once, HtmlIndenter.Format(once));
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Compares without regard to the line endings of this source file, which differ between the platforms.
    /// </summary>
    private static void AssertFormats(string html, string expected)
    {
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), HtmlIndenter.Format(html).ReplaceLineEndings("\n"));
    }

    #endregion
}
