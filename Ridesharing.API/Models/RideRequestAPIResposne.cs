using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models
{
    public class RideRequestAPIResposne
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }
        public bool ValidationError { get; set; }
        public Dictionary<string, List<string>> ValidationErrors { get; set; }
    }
}