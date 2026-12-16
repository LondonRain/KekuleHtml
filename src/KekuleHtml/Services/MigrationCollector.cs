// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using GeneGenie.Gedcom.Enums;
using System.Diagnostics;
using System.Globalization;

namespace KekuleHtml;

/// <summary>
/// Collects the events of the persons in a <see cref="FamilyTree"/>, makes <see cref="MigrationPoint"/>s of those with a place and a year and groups those with coordinates into <see cref="MigrationCluster"/>s for the map.
/// </summary>
public class MigrationCollector(GedcomAdapter adapter)
{
    /// <summary>
    /// Finds the families of the persons and the location entries for places without coordinates.
    /// </summary>
    private readonly GedcomAdapter _Adapter = adapter;

    #region Points

    /// <summary>
    /// Gets the events of all kinds of <see cref="EventVocabulary.All"/> of every person in <paramref name="familyTree"/>, each individual only once,
    /// in the order of the persons and of the kinds.
    /// </summary>
    public IReadOnlyList<PersonEvent> GetPersonEvents(FamilyTree familyTree)
    {
        var personEvents = new List<PersonEvent>();

        foreach (var person in familyTree.AllPersons.Where(p => !p.IsDuplicate))
        {
            var events = GetEvents(person);

            foreach (var kind in EventVocabulary.All)
            {
                personEvents.AddRange(kind.Select(events).Select(evt =>
                {
                    var detail = kind.Describe(evt);

                    return new PersonEvent
                    {
                        Person = person,
                        PointOrigin = kind.Origin,
                        Date = evt.Date,
                        Place = evt.Place,
                        Detail = string.IsNullOrWhiteSpace(detail) ? null : detail
                    };
                }));
            }
        }

        return personEvents;
    }

    /// <summary>
    /// Gets the <see cref="MigrationPoint"/>s of the persons in <paramref name="familyTree"/>, see <see cref="GetPersonEvents"/>.
    /// </summary>
    public IReadOnlyList<MigrationPoint> GetMigrationPoints(FamilyTree familyTree) => GetMigrationPoints(GetPersonEvents(familyTree));

    /// <summary>
    /// Makes points of those of <paramref name="personEvents"/> which have a year and a place name, sorted by line, year and place.
    /// Those with coordinates are <see cref="MigrationPointWithCoordinates"/>.
    /// </summary>
    public IReadOnlyList<MigrationPoint> GetMigrationPoints(IEnumerable<PersonEvent> personEvents)
    {
        var points = new List<MigrationPoint>();

        foreach (var personEvent in personEvents)
            AddPoint(points, personEvent);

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
    /// The events of <paramref name="person"/>: those of the person and those of the families the person is a spouse in.
    /// </summary>
    private List<GedcomEvent> GetEvents(Person person)
    {
        var events = new List<GedcomEvent>(person.GedcomRecord.Events);
        events.AddRange(person.GedcomRecord.Attributes);

        foreach (var familyLink in person.GedcomRecord.SpouseIn)
        {
            var family = _Adapter.GetFamily(familyLink.Family);

            // an event of a family will be added for both partners with a different colour
            if (family != null)
                events.AddRange(WithoutRepeatedMarriage(family.Events));
        }

        return events;
    }

    /// <summary>
    /// The <paramref name="familyEvents"/> without a marriage which only repeats the civil one: a file may note it both as MRCI and as a
    /// MARR.
    /// </summary>
    private static IEnumerable<GedcomEvent> WithoutRepeatedMarriage(IEnumerable<GedcomFamilyEvent> familyEvents)
    {
        var civilMarriages = familyEvents.Where(e => e.EventType == GedcomEventType.MRCI).ToList();

        return familyEvents.Where(evt => !civilMarriages.Any(civilMarriage => Repeats(evt, civilMarriage)));
    }

    /// <summary>
    /// Whether <paramref name="evt"/> is the <paramref name="civilMarriage"/> noted a second time.
    /// </summary>
    private static bool Repeats(GedcomEvent evt, GedcomEvent civilMarriage)
    {
        // only a MARR can repeat it, and only one which does not say that it is of another kind, like a religious one
        if (evt.EventType != GedcomEventType.MARR || !EventVocabulary.MayBeCivilMarriage(evt))
            return false;

        // the same day at the same place
        return evt.Date?.DateString == civilMarriage.Date?.DateString && evt.Place?.Name == civilMarriage.Place?.Name;
    }

    /// <summary>
    /// Adds <paramref name="personEvent"/> to <paramref name="points"/>, if it has a year and its place has a name. The coordinates are taken from the place itself,
    /// else from the location entry it references, else from the one location entry with the same name, see <see cref="GedcomAdapter.Locations"/>.
    /// </summary>
    private void AddPoint(IList<MigrationPoint> points, PersonEvent personEvent)
    {
        if (personEvent.Date?.TryGetYear1(out var year1) != true)
            return;

        // a place name is the minimum needed to attribute the event to a location
        var place = personEvent.Place;

        if (place == null || string.IsNullOrWhiteSpace(place.Name))
            return;

        // a second date is optional, and one in the same year adds nothing
        int? year2 = null;

        if (EventVocabulary.Of(personEvent.PointOrigin).HasPeriod)
            _ = personEvent.Date.TryGetYear2(out year2);

        if (year2 == year1)
            year2 = null;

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
                    Person = personEvent.Person,
                    PointOrigin = personEvent.PointOrigin,
                    Date = personEvent.Date,
                    Place = place,
                    Detail = personEvent.Detail,
                    PlaceName = place.Name,
                    YearFrom = year1!.Value,
                    YearTo = year2,
                    Latitude = latitude,
                    Longitude = longitude
                });
        }
        else
        {
            points.Add(
                new MigrationPoint
                {
                    Person = personEvent.Person,
                    PointOrigin = personEvent.PointOrigin,
                    Date = personEvent.Date,
                    Place = place,
                    Detail = personEvent.Detail,
                    PlaceName = place.Name,
                    YearFrom = year1!.Value,
                    YearTo = year2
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
                    PlaceShortName = first.PlaceShortName
                };
            })
            .OrderBy(c => c.PlaceShortName)
            .ThenByDescending(x => x.Count)
            .ToList();

        Debug.WriteLine($"Found {migrationClusters.Count} {nameof(MigrationCluster)}s.");

        return migrationClusters;
    }

    #endregion
}