using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Utility
{
    public class GeoCalculator
    {
        // Earth's radius in kilometers
        private const double EarthRadiusKm = 6371.0;

        public static (double latitude, double longitude) CalculateNewCoordinate(double lat, double lon, double distanceKm, string direction)
        {
            // Convert distance to radians
            double distanceRad = distanceKm / EarthRadiusKm;

            // Convert latitude to radians
            double latRad = DegreesToRadians(lat);

            double newLat = lat;
            double newLon = lon;

            switch (direction.ToLower())
            {
                case "north":
                    newLat = lat + RadiansToDegrees(distanceRad);
                    break;
                case "south":
                    newLat = lat - RadiansToDegrees(distanceRad);
                    break;
                case "east":
                    newLon = lon + RadiansToDegrees(distanceRad / Math.Cos(latRad));
                    break;
                case "west":
                    newLon = lon - RadiansToDegrees(distanceRad / Math.Cos(latRad));
                    break;
                default:
                    throw new ArgumentException("Invalid direction. Use 'north', 'south', 'east', or 'west'.");
            }

            return (newLat, newLon);
        }

        private static double DegreesToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }

        private static double RadiansToDegrees(double radians)
        {
            return radians * (180 / Math.PI);
        }
    }
}