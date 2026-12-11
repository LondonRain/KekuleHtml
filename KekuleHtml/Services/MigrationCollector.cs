// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using System.Diagnostics;
using System.Globalization;

namespace KekuleHtml;

/// <summary>
/// Collects the events with a place and a year of the persons in a <see cref="FamilyTree"/> and groups those with coordinates into <see cref="MigrationCluster"/>s for the map.
/// </summary>
public class MigrationCollector(GedcomAdapter adapter)
{
    /// <summary>
    /// Finds the families of the persons and the location entries for places without coordinates.
    /// </summary>
    private readonly GedcomAdapter _Adapter = adapter;

    #region Points

    /// <summary>
    /// Gets the births, baptisms, deaths, residences and marriages of every person in <paramref name="familyTree"/>, each individual only once,
    /// sorted by line, year and place. Only events with a year and a place name count, those with coordinates are <see cref="MigrationPointWithCoordinates"/>.
    /// </summary>
    public IReadOnlyList<MigrationPoint> GetMigrationPoints(FamilyTree familyTree)
    {
        var points = new List<MigrationPoint>();

        foreach (var person in familyTree.AllPersons.Where(p => !p.IsDuplicate))
        {
            CollectBirth(points, person);
            CollectBaptism(points, person);
            CollectDeath(points, person);
            CollectResidence(points, person);
            CollectMarriage(points, person);
        }

        Debug.WriteLine($"Found {points.Count} {nameof(MigrationPoint)}s of which {points.OfType<MigrationPointWithCoordinates>().Count()} have coordinates.");

        return points.OrderBy(p => p.Person.Colour).ThenBy(p => p.YearFrom).ThenBy(p => p.PlaceName).ToList();
    }

    /// <summary>
    /// Gets those of <paramref name="points"/> which tell where the persons come from, i.e. their births.
    /// They are what the map and the research focus show with the switch for birthplaces turned on.
    /// </summary>
    /// <remarks>
    /// A birth is no point if its place or its year is missing. The baptism then takes its place as a whole, with its own place and its own year.
    /// Nothing is taken over from the birth.
    /// </remarks>
    public static IReadOnlyList<MigrationPoint> SelectBirthplaces(IReadOnlyList<MigrationPoint> points)
    {
        var personsWithBirth = points.Where(p => p.PointOrigin == PointOrigin.Birth).Select(p => p.Person).ToHashSet();

        return points
            .Where(p => p.PointOrigin == PointOrigin.Birth || (p.PointOrigin == PointOrigin.Baptism && !personsWithBirth.Contains(p.Person)))
            .ToList();
    }

    /// <summary>
    /// Adds the birth of <paramref name="person"/> to <paramref name="points"/>, if it has a year.
    /// </summary>
    private void CollectBirth(IList<MigrationPoint> points, Person person)
    {
        var birth = person.GedcomRecord.Birth;

        if (birth == null || !birth.Date.TryGetYear1(out var year1))
            return;

        AddPoint(
            points,
            person,
            PointOrigin.Birth,
            birth.Place,
            year1!.Value);
    }

    /// <summary>
    /// Adds the baptism of <paramref name="person"/> to <paramref name="points"/>, if it has a year.
    /// </summary>
    private void CollectBaptism(IList<MigrationPoint> points, Person person)
    {
        var baptism = person.GedcomRecord.GetBaptism();

        if (baptism == null || !baptism.Date.TryGetYear1(out var year1))
            return;

        AddPoint(
            points,
            person,
            PointOrigin.Baptism,
            baptism.Place,
            year1!.Value);
    }

    /// <summary>
    /// Adds the death of <paramref name="person"/> to <paramref name="points"/>, if it has a year.
    /// </summary>
    private void CollectDeath(IList<MigrationPoint> points, Person person)
    {
        var death = person.GedcomRecord.Death;

        if (death == null || !death.Date.TryGetYear1(out var year1))
            return;

        AddPoint(
            points,
            person,
            PointOrigin.Death,
            death.Place,
            year1!.Value);
    }

    /// <summary>
    /// Adds the residences of <paramref name="person"/> to <paramref name="points"/>: those of the person and those of the families the person is a spouse in.
    /// </summary>
    private void CollectResidence(IList<MigrationPoint> points, Person person)
    {
        // residence from a single person
        foreach (var evt in person.GedcomRecord.Attributes)
        {
            if (evt.GedcomTag != "RESI")
                continue;

            if (!evt.Date.TryGetYear1(out var year1))
                continue;

            // a second date is optional
            _ = evt.Date.TryGetYear2(out var year2);

            AddPoint(
                points,
                person,
                PointOrigin.Residence,
                evt.Place,
                year1!.Value,
                year2);
        }

        // residences from marriages
        foreach (var familyLink in person.GedcomRecord.SpouseIn)
        {
            var family = _Adapter.GetFamily(familyLink.Family);

            if (family == null)
                continue;

            foreach (var evt in family.Events)
            {
                if (evt.GedcomTag != "RESI")
                    continue;

                if (!evt.Date.TryGetYear1(out var year1))
                    continue;

                // a second date is optional
                _ = evt.Date.TryGetYear2(out var year2);

                // will be added for both partners with a different colour
                AddPoint(
                    points,
                    person,
                    PointOrigin.Residence,
                    evt.Place,
                    year1!.Value,
                    year2);
            }
        }
    }

    /// <summary>
    /// Adds the marriages of the families <paramref name="person"/> is a spouse in to <paramref name="points"/>.
    /// </summary>
    private void CollectMarriage(IList<MigrationPoint> points, Person person)
    {
        foreach (var familyLink in person.GedcomRecord.SpouseIn)
        {
            var family = _Adapter.GetFamily(familyLink.Family);

            if (family?.Marriage == null || !family.Marriage.Date.TryGetYear1(out var year1))
                continue;

            // will be added from both marriage sides with a different colour
            AddPoint(
                points,
                person,
                PointOrigin.Marriage,
                family.Marriage.Place,
                year1!.Value);
        }
    }

    /// <summary>
    /// Adds an event at <paramref name="place"/> to <paramref name="points"/>, if the place has a name. The coordinates are taken from the place itself,
    /// else from the location entry it references, else from the one location entry with the same name, see <see cref="GedcomAdapter.Locations"/>.
    /// </summary>
    private void AddPoint(
        IList<MigrationPoint> points,
        Person person,
        PointOrigin pointOrigin,
        GedcomPlace place,
        int yearFrom,
        int? yearTo = null)
    {
        // a place name is the minimum needed to attribute the event to a location
        if (place == null || string.IsNullOrWhiteSpace(place.Name))
            return;

        if (yearTo == yearFrom)
            yearTo = null;

        // points with a georeference can be drawn on the map. the others still count towards the research focus lists.
        var latitudeString = place.Latitude;
        var longitudeString = place.Longitude;

        if (!HasCoordinate(latitudeString, longitudeString))
        {
            // some events do not carry the coordinates themselves but only reference a location entry that does, so fall back to that to include those.
            latitudeString = place.Location?.Latitude;
            longitudeString = place.Location?.Longitude;
        }

        if (!HasCoordinate(latitudeString, longitudeString))
        {
            // some events do not even reference a location entry. we try to match a uniquely matching place name with coordinates as last fallback.
            if (_Adapter.Locations.TryGetValue(place.Name, out var locationRecord))
            {
                latitudeString = locationRecord.Latitude;
                longitudeString = locationRecord.Longitude;
            }
        }

        if (HasCoordinate(latitudeString, longitudeString) &&
            TryParseCoordinate(latitudeString!, maxDegrees: 90.0, out var latitude) &&
            TryParseCoordinate(longitudeString!, maxDegrees: 180.0, out var longitude))
        {
            points.Add(
                new MigrationPointWithCoordinates
                {
                    Person = person,
                    PointOrigin = pointOrigin,
                    PlaceName = place.Name,
                    YearFrom = yearFrom,
                    YearTo = yearTo,
                    Latitude = latitude,
                    Longitude = longitude
                });
        }
        else
        {
            points.Add(
                new MigrationPoint
                {
                    Person = person,
                    PointOrigin = pointOrigin,
                    PlaceName = place.Name,
                    YearFrom = yearFrom,
                    YearTo = yearTo
                });
        }
    }

    /// <summary>
    /// Whether both <paramref name="latitude"/> and <paramref name="longitude"/> are given. Whether they can be parsed is checked later.
    /// </summary>
    public static bool HasCoordinate(string? latitude, string? longitude) => !string.IsNullOrWhiteSpace(latitude) && !string.IsNullOrWhiteSpace(longitude);

    /// <summary>
    /// Parses a GEDCOM <paramref name="coordinate"/> like <c>N50.12</c> or <c>W8,5</c> into decimal degrees, negative for south and west.
    /// Fails if the value lies beyond <paramref name="maxDegrees"/>: 90 for a latitude, 180 for a longitude.
    /// </summary>
    private static bool TryParseCoordinate(string coordinate, double maxDegrees, out double coordinateValue)
    {
        coordinate = coordinate.Trim();

        // GEDCOM puts the hemisphere in front of the number. it is skipped and turned into the sign.
        // invalid coordinates without it, a plain signed number like -8.5, are parsed as they are.
        var hasHemisphere = char.ToUpperInvariant(coordinate[0]) is 'N' or 'S' or 'E' or 'W';
        var sign = char.ToUpperInvariant(coordinate[0]) is 'S' or 'W' ? -1 : 1;

        if (hasHemisphere)
            coordinate = coordinate[1..];

        // handle GEDCOM invalid coordinates that contain a comma as decimal separator. we can heal that.
        coordinate = coordinate.Replace(',', '.');

        if (double.TryParse(coordinate, CultureInfo.InvariantCulture, out coordinateValue))
        {
            // after a hemisphere the number carries no sign of its own. either way it has to stay within the range of its axis.
            if ((!hasHemisphere || coordinateValue >= 0.0) && Math.Abs(coordinateValue) <= maxDegrees)
            {
                coordinateValue *= sign;
                return true;
            }
        }

        Debug.WriteLine($"Could not parse coordinate {coordinate}");

        return false;
    }

    #endregion

    #region Cluster

    /// <summary>
    /// Groups the <paramref name="points"/> with coordinates by place and line into clusters, sorted by place name and then by size.
    /// </summary>
    public static IReadOnlyList<MigrationCluster> BuildMigrationClusters(IEnumerable<MigrationPoint> points)
    {
        var migrationClusters = points
            .OfType<MigrationPointWithCoordinates>()
            .GroupBy(p => new
            {
                p.Latitude,
                p.Longitude,
                p.Person.Colour
            })
            .Select(g =>
            {
                var first = g.First();

                return new MigrationCluster
                {
                    MigrationPoints = g.OrderBy(p => p.Person.Colour).ThenBy(p => p.Person.FormattedName).ThenBy(p => p.YearFrom).ToList(),
                    Latitude = g.Key.Latitude,
                    Longitude = g.Key.Longitude,
                    MaryHillColour = g.Key.Colour,
                    Count = g.Count(),
                    MinYear = g.Min(x => x.YearFrom),
                    MaxYear = Math.Max(g.Max(x => x.YearFrom), g.Max(x => x.YearTo).GetValueOrDefault()),
                    PlaceName = first.PlaceName
                };
            })
            .OrderBy(c => c.PlaceName)
            .ThenByDescending(x => x.Count)
            .ToList();

        Debug.WriteLine($"Found {migrationClusters.Count} {nameof(MigrationCluster)}s.");

        return migrationClusters;
    }

    #endregion
}