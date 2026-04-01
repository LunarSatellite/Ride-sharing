using Geohash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharing.Test.Utility
{
    public class GeohashHelper
    {
        // Earth radius in kilometers
        private const double EarthRadiusKm = 6371.0;
        Geohasher geohasher = new Geohasher();

        // Get all geohashes within a specified radius around a central point
        public List<string> GetGeohashesInRadius(double latitude, double longitude, double radiusKm, int precision = 6)
        {
            var geohashes = new HashSet<string>(); // Use a HashSet to avoid duplicates
            string centerGeohash = geohasher.Encode(latitude, longitude, precision);

            // Start by adding the center geohash
            geohashes.Add(centerGeohash);

            // Calculate the maximum distance in latitude/longitude degrees for bounding box
            double maxLatDiff = RadiusToLatDiff(radiusKm);
            double maxLonDiff = RadiusToLonDiff(radiusKm, latitude);

            // Calculate geohash neighbors and filter by distance
            var neighboringGeohashes = GetNeighboringGeohashes(centerGeohash, maxLatDiff, maxLonDiff, precision);

            foreach (var geohash in neighboringGeohashes)
            {
                var (lat, lon) = geohasher.Decode(geohash);
                double distance = HaversineDistance(latitude, longitude, lat, lon);

                if (distance <= radiusKm)
                    geohashes.Add(geohash);
            }

            return new List<string>(geohashes);
        }

        // Convert radius in km to latitude difference in degrees
        private double RadiusToLatDiff(double radiusKm)
        {
            return radiusKm / EarthRadiusKm * (180.0 / Math.PI);
        }

        // Convert radius in km to longitude difference in degrees
        private double RadiusToLonDiff(double radiusKm, double latitude)
        {
            double latInRadians = latitude * (Math.PI / 180.0);
            return radiusKm / (EarthRadiusKm * Math.Cos(latInRadians)) * (180.0 / Math.PI);
        }

        // Get neighboring geohashes within a bounding box of lat/lon differences
        private List<string> GetNeighboringGeohashes(string centerGeohash, double maxLatDiff, double maxLonDiff, int precision)
        {
            var neighbors = new List<string>();

            // Get geohash neighbors (up, down, left, right, and diagonals)
            Direction[] directions = {
                     Direction.North
                    ,Direction.NorthEast
                    ,Direction.East
                    ,Direction.SouthEast
                    ,Direction.South
                    ,Direction.SouthWest
                    ,Direction.West
                    ,Direction.NorthWest
            };

            foreach (var direction in directions)
            {
                string neighbor = geohasher.GetNeighbor(centerGeohash, direction);
                neighbors.Add(neighbor);
            }

            return neighbors;
        }

        // Haversine formula to calculate distance between two lat/lon points
        private double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = (lat2 - lat1) * (Math.PI / 180.0);
            double dLon = (lon2 - lon1) * (Math.PI / 180.0);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * (Math.PI / 180.0)) * Math.Cos(lat2 * (Math.PI / 180.0)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusKm * c;
        }
    }
}
