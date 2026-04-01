using Geohash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Utility
{
    public class GeoGridGenerator
    {
        private const double EarthRadius = 6371000;
        double _incrementMeters = 200;
        double _maxDistanceMeters = 2000;

        public GeoGridGenerator(double incrementMeters, double maxDistanceMeters)
        {
            _incrementMeters = incrementMeters;
            _maxDistanceMeters = maxDistanceMeters;
        }

        private double MetersToLatitudeDegrees(double meters)
        {
            return (meters / EarthRadius) * (180 / Math.PI);
        }

        private double MetersToLongitudeDegrees(double meters, double latitude)
        {
            return (meters / (EarthRadius * Math.Cos(latitude * Math.PI / 180))) * (180 / Math.PI);
        }

        public HashSet<string> GenerateGeohashGrid(double centerLat, double centerLon, int precision = 7)
        {
            var geohashes = new HashSet<string>();
            double latIncrement = MetersToLatitudeDegrees(_incrementMeters);
            double lonIncrement = MetersToLongitudeDegrees(_incrementMeters, centerLat);

            int maxSteps = (int)(_maxDistanceMeters / _incrementMeters);

            for (int i = -maxSteps; i <= maxSteps; i++)
            {
                for (int j = -maxSteps; j <= maxSteps; j++)
                {
                    // Calculate new latitude and longitude
                    double newLat = centerLat + (i * latIncrement);
                    double newLon = centerLon + (j * lonIncrement);

                    Geohasher geohasher = new Geohasher();
                    // Convert to geohash
                    string geohash = geohasher.Encode(newLat, newLon, precision);
                    geohashes.Add(geohash);
                }
            }

            return geohashes;
        }
    }
}