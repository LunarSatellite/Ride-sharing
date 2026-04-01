using System;
using System.Collections.Generic;
using System.Device.Location;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models
{
    public class CurrentRiderInformation
    {
        public CurrentRiderInformation()
        {
            NearestRequesthashes = new List<string>();
        }
        public Guid Id { get; set; }
        public string DeviceTokenId { get; set; }
        public GeoCoordinate coordinate { get; set; }
        public string Geohash { get; set; }
        public bool Available { get; set; }
        public string VehicleType { get; set; }
        public double IncrementMeters { get; set; }
        public double MaxDistanceMeters { get; set; }
        public int Precision { get; set; }
        public List<string> NearestRequesthashes { get; set; }
    }

    public class NearestRider
    {
        public string DeviceTokenId { get; set; }
        public double Distance { get; set; }
    }
}