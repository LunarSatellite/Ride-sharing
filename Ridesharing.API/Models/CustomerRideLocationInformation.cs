using System;
using System.Collections.Generic;
using System.Device.Location;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models
{
    public class CustomerRideLocationInformation
    {
        public string DeviceTokenId { get; set; }
        public string VehicleType { get; set; }
        public double IncrementMeters { get; set; }
        public double MaxDistanceMeters { get; set; }
        public int Precision {  get; set; } 
        public GeoCoordinate Location { get; set; }
    }

    public class SeachingLocation
    {
        public int Meter { get; set; }
        public double Longititude { get; set; }
        public double Latitude { get; set; }
    }
}