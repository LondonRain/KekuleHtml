// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using GeneGenie.Gedcom.Parser;
using System.Diagnostics.CodeAnalysis;

namespace KekuleHtml;

/// <summary>
/// Handles parsing of Gedcom files via GeneGenie.
/// </summary>
public sealed class GedcomAdapter
{
    #region Variables

    /// <summary>
    /// All families of the file, by their XRef id.
    /// </summary>
    private readonly Dictionary<string, GedcomFamilyRecord> _Families;

    /// <summary>
    /// All individuals of the file, by their XRef id.
    /// </summary>
    private readonly Dictionary<string, GedcomIndividualRecord> _Individuals;

    #endregion

    #region Constructor

    /// <summary>
    /// Reads and parses the GEDCOM file <paramref name="fileName"/>.
    /// </summary>
    public GedcomAdapter(string fileName)
    {
        var reader = GedcomRecordReader.CreateReader(fileName);

        var database = reader.Database;
        _Families = database.Families.ToDictionary(f => f.XRefID);
        _Individuals = database.Individuals.ToDictionary(i => i.XRefID);

        // skip locations with no name or no coordinates and those where the name is not unique.
        Locations = database.Locations
            .Where(l => !string.IsNullOrWhiteSpace(l.Name) && MigrationCollector.HasCoordinate(l.Latitude, l.Longitude))
            .GroupBy(l => l.Name)
            .Where(g => g.Count() == 1)
            .ToDictionary(g => g.Key, g => g.Single());
    }

    #endregion

    #region Methods

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="path"/> has a supported GEDCOM extension.
    /// </summary>
    public static bool HasGedcomExtension([NotNullWhen(true)] string? path)
    {
        if (path is null)
            return false;

        var extension = Path.GetExtension(path);
        return extension.Equals(KekuleConsts.FileExtensions.Gedcom, StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(KekuleConsts.FileExtensions.GedcomAlternative, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Returns the message to show if <paramref name="path"/> is no file or has no supported GEDCOM extension, or <see langword="null"/> if neither is the case.
    /// The first stage of the error handling of the console and the UI: the causes which can be named are named,
    /// only what fails after that, while reading the file, is left to the general message.
    /// </summary>
    public static string? GetPathError(string path)
    {
        if (!File.Exists(path))
            return string.Format(CommonResources.ErrorFileNotFound, path);

        if (!HasGedcomExtension(path))
            return CommonResources.ErrorInvalidExtension;

        return null;
    }

    /// <summary>
    /// All individuals of the file, in no particular order.
    /// </summary>
    public IReadOnlyCollection<GedcomIndividualRecord> Individuals => _Individuals.Values;

    /// <summary>
    /// Returns the individuals which have a name, sorted by surname and then by full name, as offered for choosing the start person.
    /// </summary>
    public IReadOnlyList<GedcomIndividualRecord> GetSortedIndividuals()
    {
        return Individuals
            .Where(i => i.Names.Any())
            .OrderBy(i => i.GetName().Surname)
            .ThenBy(i => i.GetName().Name)
            .ToList();
    }

    /// <summary>
    /// Gets all the locations that have a valid coordinate and are uniquely identifiable by name.
    /// </summary>
    public Dictionary<string, GedcomLocationRecord> Locations { get; }

    /// <summary>
    /// Gets the father of <paramref name="person"/>, the husband of the first family the person is a child in, or <see langword="null"/> if unknown.
    /// </summary>
    public GedcomIndividualRecord? GetFather(GedcomIndividualRecord person)
    {
        var family = GetParentFamily(person);

        if (family == null || string.IsNullOrWhiteSpace(family.Husband))
            return null;

        return _Individuals.GetValueOrDefault(family.Husband);
    }

    /// <summary>
    /// Gets the mother of <paramref name="person"/>, the wife of the first family the person is a child in, or <see langword="null"/> if unknown.
    /// </summary>
    public GedcomIndividualRecord? GetMother(GedcomIndividualRecord person)
    {
        var family = GetParentFamily(person);

        if (family == null || string.IsNullOrWhiteSpace(family.Wife))
            return null;

        return _Individuals.GetValueOrDefault(family.Wife);
    }

    /// <summary>
    /// Gets the first family <paramref name="person"/> is a child in, or <see langword="null"/> if there is none.
    /// </summary>
    private GedcomFamilyRecord? GetParentFamily(GedcomIndividualRecord person)
    {
        var link = person.ChildIn.FirstOrDefault();

        if (link == null)
            return null;

        return _Families.GetValueOrDefault(link.Family);
    }

    /// <summary>
    /// Gets the family with the XRef id <paramref name="family"/>, or <see langword="null"/> if the file has none.
    /// </summary>
    internal GedcomFamilyRecord? GetFamily(string family)
    {
        return _Families.GetValueOrDefault(family);
    }

    #endregion
}