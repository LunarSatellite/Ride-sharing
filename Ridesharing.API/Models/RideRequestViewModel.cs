using Ridesharing.API.Models.Enum;
using System;
using System.Collections.Generic;
using System.Device.Location;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Ridesharing.API.Models
{
    public class RideRequestViewModel : EventArgs
    {
        public RideRequestViewModel()
        {
            NearstRidershashes = new List<string>();
            InterestedRiders = new List<InterestedRiders>();
        }
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl { get; set; }
        public string DeviceTokenId { get; set; }
        public string VehicleType { get; set; }
        public string SourceName {  get; set; } 
        public GeoCoordinate Source { get; set; }
        public GeoCoordinate Destination { get; set; }
        public List<Stops> Stops { get; set; }
        public decimal PriceRecommended { get; set; }
        public decimal PriceConfirmed { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime RequestedDateTime { get; set; }
        public RecordStatus Status { get; set; }
        public string Remarks {  get; set; }    
        public Dictionary<string, string> Data { get; set; }
        public double IncrementMeters { get; set; }
        public double MaxDistanceMeters { get; set; }
        public int Precision { get; set; }
        public string Geohash { get; set; }
        public RequestCustmerDetails CustmerDetails { get; set; }
        public List<string> NearstRidershashes { get; set; }
        public List<InterestedRiders> InterestedRiders { get; set; }

    }

    public class Stops
    {
        public string Stop { get; set; }
    }
    public class RequestCustmerDetails
    {
        public string Name { get; set; }
        public string MobileNumber { get; set; }
    }

    public class InterestedRiders
    {
        public Guid RiderId { get; set; }
        public decimal InterestedPrice { get; set; }
        public RecordStatus Status { get; set; }
        public DateTime PurposedTime { get; set; }
    }
}