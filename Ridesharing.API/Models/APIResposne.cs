using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models
{
    public class APIResposne<T>
    {
        public bool success { get; set; }
        public string message { get; set; }
        public bool validationfailed { get; set; }
        public Dictionary<string, List<string>> errors { get; set; }
        public T response { get; set; }

    }
}