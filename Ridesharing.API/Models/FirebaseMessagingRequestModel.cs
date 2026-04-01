using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models
{
    public class FirebaseMessagingRequestModel
    {
        public Guid Id { get; set; }
        public string DeviceToken { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl { get; set; }
        public Dictionary<string, string> Data { get; set; }
    }
}