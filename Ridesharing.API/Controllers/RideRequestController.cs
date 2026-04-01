using Newtonsoft.Json;
using Ridesharing.API.Models;
using Ridesharing.API.Models.Enum;
using Ridesharing.API.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Http;

namespace Ridesharing.API.Controllers
{
    [RoutePrefix("api/riderequest")]
    public class RideRequestController : ApiController
    {

        [HttpGet]
        [Route("getrideInformation")]
        public async Task<APIResposne<List<RideRequestViewModel>>> Get(Guid Id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    List<RideRequestViewModel> rides = new List<RideRequestViewModel>();

                    var riderInformation = CurrentRiderGeoLocationService.CurrentRiders.Where(x => x.Id == Id).Select(x => x.NearestRequesthashes).FirstOrDefault();
                    if (riderInformation != null && riderInformation.Count > 0)
                        rides = RideRequestInformationHelper.rides.Where(x => x.Status == Models.Enum.RecordStatus.Requested && riderInformation.Contains(x.Geohash)).ToList();
                    return new APIResposne<List<RideRequestViewModel>>()
                    {
                        success = true,
                        response = rides
                    };
                }
                else
                {
                    var validationErrros = ModelState
               .Where(ms => ms.Value.Errors.Any())
               .ToDictionary(
                   kvp => kvp.Key,
                   kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToList()
               );

                    return new APIResposne<List<RideRequestViewModel>>()
                    {
                        success = false,
                        message = "validation failed",
                        errors = validationErrros,
                        validationfailed = true
                    };
                }
            }
            catch (Exception ex)
            {
                return new APIResposne<List<RideRequestViewModel>>()
                {
                    success = false,
                    message = ex.Message
                };
            }
        }

        [HttpPost]
        [Route("new")]
        public async Task<RideRequestAPIResposne> Post(RideRequestViewModel request)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    var service = new RideRequestService();
                    service.OnNewRideRequestEventHandler += async (sender, e) => await service.OnNewRideRequestAdded(sender, request);
                    await service.AddNewRequest(request);

                    return new RideRequestAPIResposne()
                    {
                        Success = true
                    };
                }
                else
                {
                    var validationErrros = ModelState
               .Where(ms => ms.Value.Errors.Any())
               .ToDictionary(
                   kvp => kvp.Key,
                   kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToList()
               );

                    return new RideRequestAPIResposne()
                    {
                        ValidationError = true,
                        Success = false,
                        ValidationErrors = validationErrros
                    };
                }
            }
            catch (Exception ex)
            {
                return new RideRequestAPIResposne()
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        [HttpPost]
        [Route("rideinterested")]
        public async Task<APIResposne<RideRequestViewModel>> rideinterested(Guid RideId, Guid RiderId, decimal price)
        {
            try
            {
                var rideInfromation = RideRequestInformationHelper.InterestedRider(RideId, RiderId, price);
                return new APIResposne<RideRequestViewModel>()
                {
                    success = true,
                    response = rideInfromation
                };
            }
            catch (Exception ex)
            {
                return new APIResposne<RideRequestViewModel>()
                {
                    success = false,
                    message = ex.Message
                };
            }
        }

        [HttpPost]
        [Route("customepurposeresponse")]
        public async Task<APIResposne<RideRequestViewModel>> customepurposeresponse(Guid RideId, Guid RiderId, decimal price, RecordStatus status, string Remarks)
        {
            try
            {
                var rideInfromation = RideRequestInformationHelper.CustomePurposeResponse(RideId, RiderId, price, status, Remarks);
                return new APIResposne<RideRequestViewModel>()
                {
                    success = true,
                    response = rideInfromation
                };
            }
            catch (Exception ex)
            {
                return new APIResposne<RideRequestViewModel>()
                {
                    success = false,
                    message = ex.Message
                };
            }
        }
    }
}
