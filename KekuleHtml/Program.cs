using GeneGenie.Gedcom;
using KekuleHtml.Extensions;
using KekuleHtml.Helpers;
using KekuleHtml.Models;
using KekuleHtml.Properties;
using KekuleHtml.Services;

namespace KekuleHtml;

public static class Program
{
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

        var people = adapter.IndividualsSorted;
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

        string outputPath = CreateKekuleHtmlAsync(rootPerson, options.MaxGenerations, path, adapter).Result;

        Console.WriteLine();
        Console.WriteLine(string.Format(Resources.ConsoleReportCreated, rootPerson.GetFormattedNameWithDates(), outputPath));
    }

    public static Task<string> CreateKekuleHtmlAsync(GedcomIndividualRecord rootPerson, int maxGenerations, string gedcomPath, GedcomAdapter adapter)
    {
        return Task.Run(() =>
        {
            // creating gedcom reader
            var kekuleListBuilder = new KekuleListBuilder(adapter);

            // getting persons
            var persons = kekuleListBuilder.GetPersons(rootPerson, maxGenerations);

            // getting family tree
            var familyTree = FamilyTree.CreateFamilyTree(persons);

            // creating migration clusters
            var migrationCollector = new MigrationCollector(adapter);
            var migrationPoints = migrationCollector.GetMigrationPoints(familyTree);
            var migrationClusters = MigrationCollector.BuildMigrationClusters(migrationPoints);

            // creating research focus cards
            var researchFocusCards = ResearchFocusBuilder.Build(familyTree, migrationPoints, KekuleConsts.TopListLength);

            // create HTML report
            string fileName = "kekule.html";
            var outputPath = Path.Combine(Path.GetDirectoryName(gedcomPath)!, fileName);
            HtmlWriter.Write(outputPath, rootPerson, familyTree, migrationClusters, researchFocusCards);

            return outputPath;
        });
    }
}