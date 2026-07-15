using SCC_SNAP_Track.Models;

namespace SCC_SNAP_Track.Services;

// Resolves which geofence a student's attendance punch should be checked
// against — their assigned OjtLocation branch if one is set and active,
// otherwise the parent Company's own geofence fields — and checks a given
// GPS point against it using the Haversine formula.
public static class GeofenceHelper
{
    private const double EarthRadiusMeters = 6371000;

    public static double DistanceMeters(double lat1, double lng1, double lat2, double lng2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLng = ToRadians(lng2 - lng1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return EarthRadiusMeters * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;

    /// <summary>
    /// Resolves the lat/lng/radius/name a student's location should be
    /// checked against. Requires Student.Company and Student.OjtLocation to
    /// already be loaded (Include them in the query).
    /// </summary>
    public static (double Lat, double Lng, double RadiusMeters, string SourceName, bool HasTarget) ResolveTarget(StudentProfile student)
    {
        if (student.OjtLocationId.HasValue && student.OjtLocation is not null && student.OjtLocation.IsActive)
        {
            return (student.OjtLocation.Latitude, student.OjtLocation.Longitude,
                    student.OjtLocation.AllowedRadiusMeters, student.OjtLocation.LocationName, true);
        }

        if (student.Company is not null)
        {
            return (student.Company.Latitude, student.Company.Longitude,
                    student.Company.AllowedRadiusMeters, student.Company.CompanyName, true);
        }

        return (0, 0, 0, "your assigned company", false);
    }

    public static bool IsWithinGeofence(StudentProfile student, double lat, double lng,
        out double distanceMeters, out string sourceName, out double radiusMeters)
    {
        var (targetLat, targetLng, radius, name, hasTarget) = ResolveTarget(student);
        sourceName = name;
        radiusMeters = radius;

        if (!hasTarget)
        {
            distanceMeters = 0;
            return false;
        }

        distanceMeters = DistanceMeters(lat, lng, targetLat, targetLng);
        return distanceMeters <= radius;
    }
}