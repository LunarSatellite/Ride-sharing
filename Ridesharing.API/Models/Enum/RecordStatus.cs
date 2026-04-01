using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Ridesharing.API.Models.Enum
{
    public enum RecordStatus
    {
        Requested = 1,
        Expired,
        Canceled,
        Accepted,
        Declined

    }
}