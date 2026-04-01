using Geohash;
using Newtonsoft.Json;
using RideSharing.Test.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RideSharing.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var hashes = GeoGridGenerator.GenerateGeohashGrid(27.63887797826381, 85.30606947671642, 6);
            var json = JsonConvert.SerializeObject(hashes);

            Console.WriteLine(json);
            Console.ReadLine();
        }
    }

    public class GeoGridGenerator
    {
        private const double EarthRadius = 6371000; // meters
        private const double IncrementMeters = 200; // 200-meter gap
        private const double MaxDistanceMeters = 2000; // 4 km

        // Convert meters to degrees latitude
        private static double MetersToLatitudeDegrees(double meters)
        {
            return (meters / EarthRadius) * (180 / Math.PI);
        }

        // Convert meters to degrees longitude based on latitude
        private static double MetersToLongitudeDegrees(double meters, double latitude)
        {
            return (meters / (EarthRadius * Math.Cos(latitude * Math.PI / 180))) * (180 / Math.PI);
        }

        public static HashSet<string> GenerateGeohashGrid(double centerLat, double centerLon, int precision = 7)
        {
            var geohashes = new HashSet<string>();
            double latIncrement = MetersToLatitudeDegrees(IncrementMeters);
            double lonIncrement = MetersToLongitudeDegrees(IncrementMeters, centerLat);

            int maxSteps = (int)(MaxDistanceMeters / IncrementMeters);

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
