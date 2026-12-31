// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;

namespace KekuleHtml;

/// <summary>
/// Creates the report from a loaded GEDCOM file, for the console program as well as for the UI.
/// </summary>
public static class ReportGenerator
{
    /// <summary>
    /// Creates the report for the ancestors of <paramref name="rootPerson"/> up to <paramref name="maxGenerations"/> generations
    /// and writes it into the folder of <paramref name="gedcomPath"/>, named after the start person, see <see cref="ReportFileNameHelper"/>.
    /// Runs on a background thread.
    /// </summary>
    /// <returns>The path of the written report.</returns>
    public static Task<string> CreateAsync(GedcomIndividualRecord rootPerson, int maxGenerations, string gedcomPath, GedcomAdapter adapter)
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
            var personEvents = migrationCollector.GetPersonEvents(familyTree);
            var migrationPoints = migrationCollector.GetMigrationPoints(personEvents);
            var migrationClusters = MigrationCollector.BuildMigrationClusters(migrationPoints);

            // creating research focus cards
            var researchFocusCards = ResearchFocusBuilder.Build(familyTree, migrationPoints, KekuleConsts.Parameters.TopListLength);

            // both once more with the births only, for the switch which restricts map and cards to the birthplaces
            var birthPoints = MigrationCollector.SelectBirthplaces(migrationPoints);
            var birthClusters = MigrationCollector.BuildMigrationClusters(birthPoints);
            var birthFocusCards = ResearchFocusBuilder.Build(familyTree, birthPoints, KekuleConsts.Parameters.TopListLength);

            // create HTML report
            var fileName = ReportFileNameHelper.Create(rootPerson);
            var outputPath = Path.Combine(Path.GetDirectoryName(gedcomPath)!, fileName);
            HtmlWriter.Write(outputPath, rootPerson, familyTree, migrationClusters, birthClusters, researchFocusCards, birthFocusCards, personEvents);

            return outputPath;
        });
    }
}
