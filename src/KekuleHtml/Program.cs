// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text;

namespace KekuleHtml;

/// <summary>
/// The console program. The report itself is created by the <see cref="ReportGenerator"/>, which the UI uses as well.
/// </summary>
public static class Program
{
    /// <summary>
    /// Lists the persons of the GEDCOM file given in <paramref name="args"/>, lets the user choose the start person by number
    /// and writes the report next to the GEDCOM file.
    /// </summary>
    private static void Main(string[] args)
    {
        // the codepage of a windows console, like 850, has no dagger and would print it as ┼
        Console.OutputEncoding = Encoding.UTF8;

        // check params
        var options = CommandLineParser.Parse(args);

        // apply UI language; the FORCE_ENGLISH test build always wins (see Directory.Build.props)
#if FORCE_ENGLISH
        CultureHelper.ForceEnglish();
#else
        CultureHelper.Apply(options.Language);
#endif

        string? path = options.GedcomPath;
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine(Resources.ConsoleUsageGedcomPathRequired);
            return;
        }

        // an error ends the program with a message and an exit code, not with an unhandled exception.
        // first stage: a file which does not exist or is no GEDCOM file is named as such.
        var pathError = GedcomAdapter.GetPathError(path);
        if (pathError is not null)
        {
            Console.Error.WriteLine(pathError);
            Environment.ExitCode = 1;
            return;
        }

        // second stage: whatever fails while reading or writing, the step that failed decides the text.
        var errorMessage = CommonResources.ErrorReadingGedcom;

        try
        {
            var adapter = new GedcomAdapter(path);

            var people = adapter.GetSortedIndividuals();
            if (!string.IsNullOrWhiteSpace(options.FilterNames))
            {
                // apply command line filter to people list.
                people = people.Where(p => FilterHelper.Matches(p.GetFormattedNameWithDates(), options.FilterNames)).ToList();
            }

            for (var i = 0; i < people.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}: {people[i].GetFormattedNameWithDates()}");
            }

            // getting start person
            Console.WriteLine();
            Console.WriteLine(Resources.ConsolePromptSelectStartPerson);
            int userChoice;
            while (true)
            {
                string? input = Console.ReadLine();
                if (input is null)
                {
                    // EOF, e.g. when input is supplied via a pipeline
                    return;
                }

                if (int.TryParse(input, out userChoice) &&
                    userChoice >= 0 && userChoice <= people.Count)
                {
                    break;
                }

                Console.Write(Resources.ConsolePromptEnterValidNumber);
            }

            // die
            if (userChoice == 0)
                return;

            var rootPerson = people[userChoice - 1];

            errorMessage = CommonResources.ErrorGeneratingReport;

            // the awaiter throws the exception itself, .Result would wrap it in an AggregateException
            string outputPath = ReportGenerator.CreateAsync(rootPerson, options.MaxGenerations, path, adapter).GetAwaiter().GetResult();

            Console.WriteLine();
            Console.WriteLine(string.Format(Resources.ConsoleReportCreated, rootPerson.GetFormattedNameWithDates(), outputPath));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(string.Format(errorMessage, ExceptionHelper.GetMessageText(ex)));
            Environment.ExitCode = 1;
        }
    }
}