using Ridesharing.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Device.Location;
using System.Collections.Concurrent;

namespace Ridesharing.API.Utility
{
    public static class CurrentRiderGeoLocationService
    {
        public static ConcurrentBag<CurrentRiderInformation> CurrentRiders = new ConcurrentBag<CurrentRiderInformation>();

        public static void AddRiderInformation(CurrentRiderInformation currentRiderInformation)
        {
            try
            {
                GeoGridGenerator geo = new GeoGridGenerator(currentRiderInformation.IncrementMeters, currentRiderInformation.MaxDistanceMeters);

                var singleCurrentRider = CurrentRiders.Where(x => x.Id == currentRiderInformation.Id).FirstOrDefault();

                var nearstGeoHashes = geo.GenerateGeohashGrid(currentRiderInformation.coordinate.Latitude, currentRiderInformation.coordinate.Longitude, currentRiderInformation.Precision);

                if (singleCurrentRider == null)
                {
                    currentRiderInformation.Geohash = NGeoHash.GeoHash.Encode(Math.Round(currentRiderInformation.coordinate.Latitude, 3), Math.Round(currentRiderInformation.coordinate.Longitude, 3), 6);

                    CurrentRiders.Add(currentRiderInformation);
                }
                else
                {
                    currentRiderInformation.Geohash = NGeoHash.GeoHash.Encode(Math.Round(currentRiderInformation.coordinate.Latitude, 3), Math.Round(currentRiderInformation.coordinate.Longitude, 3), 6);
                    singleCurrentRider.coordinate = currentRiderInformation.coordinate;
                    singleCurrentRider.Geohash = currentRiderInformation.Geohash;

                    singleCurrentRider.NearestRequesthashes = nearstGeoHashes.ToList();

                    singleCurrentRider.VehicleType = currentRiderInformation.VehicleType;

                }
            }
            catch (Exception ex)
            {

            }
        }

        public static void UpdateunavailableRiderInformation(CurrentRiderInformation currentRiderInformation)
        {
            var singleCurrentRider = CurrentRiders.Where(x => x.DeviceTokenId == currentRiderInformation.DeviceTokenId).FirstOrDefault();
            if (singleCurrentRider == null)
                CurrentRiders.Add(currentRiderInformation);
            else
            {
                singleCurrentRider.coordinate = currentRiderInformation.coordinate;
                singleCurrentRider.Available = false;
            }
        }

        public static List<CurrentRiderInformation> NearestRiders(CustomerRideLocationInformation sourceGeoLocation)
        {
            GeoGridGenerator geo = new GeoGridGenerator(sourceGeoLocation.IncrementMeters == 0 ? 200 : sourceGeoLocation.IncrementMeters,
                sourceGeoLocation.MaxDistanceMeters == 0 ? 2000 : sourceGeoLocation.MaxDistanceMeters);

            var hashList = geo.GenerateGeohashGrid(sourceGeoLocation.Location.Latitude, sourceGeoLocation.Location.Longitude, sourceGeoLocation.Precision == 0 ? 6 : sourceGeoLocation.Precision);

            if (!string.IsNullOrWhiteSpace(sourceGeoLocation.VehicleType))
            {
                var nearestRiders = CurrentRiders.Where(x => x.VehicleType == sourceGeoLocation.VehicleType && hashList.Any(a => a == x.Geohash)).ToList();
                return nearestRiders;
            }
            else
            {
                var nearestRiders = CurrentRiders.Where(x => hashList.Any(a => a == x.Geohash)).ToList();
                return nearestRiders;
            }
        }
    }
}