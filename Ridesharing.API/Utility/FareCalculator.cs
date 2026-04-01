using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Utility
{
    public class FareCalculator
    {
        private const decimal FlagDropCharge = 60m;           // Flag drop charge
        private const decimal FarePer200Meters = 9.80m;       // Fare per 200 meters
        private const decimal FirstKilometer = 1.0m;           // First kilometer included

        public static decimal CalculateFare(decimal totalDistanceKm)
        {
            if (totalDistanceKm <= FirstKilometer)
            {
                return FlagDropCharge;
            }

            decimal additionalDistanceKm = totalDistanceKm - FirstKilometer;
            decimal additionalDistanceMeters = additionalDistanceKm * 1000;

            decimal numberOfUnits = additionalDistanceMeters / 200;

            decimal additionalFare = numberOfUnits * FarePer200Meters;

            decimal totalFare = FlagDropCharge + additionalFare;

            return totalFare;
        }
    }
}