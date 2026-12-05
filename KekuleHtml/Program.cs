// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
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
        // check params
        var options = CommandLineParser.Parse(args);

        // apply UI language; the FORCE_ENGLISH test build always wins (see Directory.Build.props)
#if FORCE_ENGLISH
        CultureHelper.ForceEnglish();
#else
        CultureHelper.Apply(options.Language);
#endif

        string? path = options.GedcomPath;
        if (!GedcomAdapter.IsValidPath(path))
        {
            Console.WriteLine(Resources.ConsoleUsageGedcomPathRequired);
            return;
        }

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

        string outputPath = ReportGenerator.CreateAsync(rootPerson, options.MaxGenerations, path, adapter).Result;

        Console.WriteLine();
        Console.WriteLine(string.Format(Resources.ConsoleReportCreated, rootPerson.GetFormattedNameWithDates(), outputPath));
    }
}