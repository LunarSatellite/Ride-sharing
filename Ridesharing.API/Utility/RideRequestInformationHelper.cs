using Ridesharing.API.Models;
using Ridesharing.API.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Ridesharing.API.Utility
{
    public static class RideRequestInformationHelper
    {
        public static List<RideRequestViewModel> rides = new List<RideRequestViewModel>();
        public static void AddNewRideRequest(RideRequestViewModel model)
        {
            var exisitngRide = rides.Where(x => x.Id == model.Id).FirstOrDefault();
            if (exisitngRide != null)
                exisitngRide = model;
            else
                rides.Add(model);

        }

        public static async Task<RideRequestViewModel> InterestedRider(Guid RideId, Guid RiderId, decimal price)
        {
            var ride = rides.Where(x => x.Id == RideId).FirstOrDefault();
            if (ride.Status == Models.Enum.RecordStatus.Requested)
            {
                var riderInformation = ride.InterestedRiders.Where(x => x.RiderId == RiderId).FirstOrDefault();

                if (riderInformation != null)
                {
                    riderInformation.InterestedPrice = price;
                    riderInformation.PurposedTime = DateTime.Now;
                }
                else
                {
                    ride.InterestedRiders.Add(new InterestedRiders()
                    {
                        RiderId = RiderId,
                        InterestedPrice = price,
                        PurposedTime = DateTime.Now,
                        Status = Models.Enum.RecordStatus.Requested

                    });
                }
            }

            await NotificationSender.SendNotificationAsync(new FirebaseMessagingRequestModel()
            {
                Id = RideId,
                Title = "",
                Body = "",
                Data =
                {
                    {"Rider",RideId.ToString()},
                    {"RiderId",RiderId.ToString()},
                    {"price",price.ToString()}
                }

            });

            return ride;

        }

        internal static RideRequestViewModel CustomePurposeResponse(Guid rideId, Guid riderId, decimal price, RecordStatus status, string remarks)
        {
            var ride = rides.Where(x => x.Id == rideId).FirstOrDefault();
            if (ride != null && ride.Status == Models.Enum.RecordStatus.Requested)
            {
                if (status == RecordStatus.Accepted)
                {
                    ride.Status = status;
                }
                if (status == RecordStatus.Canceled)
                {
                    ride.Remarks = remarks;
                }
                var riderInformation = ride.InterestedRiders.Where(x => x.RiderId == riderId).FirstOrDefault();

                if (riderInformation != null)
                {
                    riderInformation.InterestedPrice = price;
                    riderInformation.PurposedTime = DateTime.Now;
                    riderInformation.Status = status;
                }
            }
            return ride;
        }
    }
}