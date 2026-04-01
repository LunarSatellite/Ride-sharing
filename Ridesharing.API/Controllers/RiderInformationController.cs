using Ridesharing.API.Models;
using Ridesharing.API.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;


namespace Ridesharing.API.Controllers
{
    [RoutePrefix("api/riderinformation")]
    public class RiderInformationController : ApiController
    {
        [HttpPost]
        [Route("UpdateCurrentRiderInformation")]
        public async Task<dynamic> UpdateCurrentRiderInformation(CurrentRiderInformation model)
        {
            try
            {
                CurrentRiderGeoLocationService.AddRiderInformation(model);
                return new
                {
                    success = true,
                    message = "Successfully updated the driver location"
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    success = false,
                    message = ex.Message
                };
            }
        }

        [HttpPost]
        [Route("GetCurrentRiderInformation")]
        public async Task<dynamic> GetCurrentRiderInformation(CustomerRideLocationInformation model)
        {
            try
            {
                var driversList = CurrentRiderGeoLocationService.NearestRiders(model);
                return new
                {
                    success = true,
                    driversList
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    success = false,
                    message = ex.Message
                };
            }
        }
    }
}