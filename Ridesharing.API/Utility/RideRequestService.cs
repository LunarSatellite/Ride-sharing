using Newtonsoft.Json;
using Ridesharing.API.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Ridesharing.API.Utility
{
    public class RideRequestService
    {
        public event EventHandler<RideRequestViewModel> OnNewRideRequestEventHandler;
        public async Task AddNewRequest(RideRequestViewModel model)
        {
            await Task.Run(() =>
            {
                RideRequestInformationHelper.AddNewRideRequest(model);
                OnNewRideRequestEventHandler?.Invoke(this, model);
            });

        }
        public async Task OnNewRideRequestAdded(object sender, RideRequestViewModel e)
        {
            var requestJson = JsonConvert.SerializeObject(e);

            await Task.Run(async () =>
            {
                var nearestDriverList = CurrentRiderGeoLocationService.NearestRiders(new CustomerRideLocationInformation()
                {
                    DeviceTokenId = e.DeviceTokenId,
                    VehicleType = e.VehicleType,
                    Location = e.Source,
                    IncrementMeters = e.IncrementMeters,
                    MaxDistanceMeters = e.MaxDistanceMeters,
                    Precision = e.Precision
                });

                if (nearestDriverList.Count > 0)
                {
                    var resposne = await NotificationSender.SendMultipleNotificationAsync(nearestDriverList.Select(s => s.DeviceTokenId).ToList(), new Models.FirebaseMessagingRequestModel()
                    {
                        Title = e.Title,
                        Body = e.Body,
                        DeviceToken = e.DeviceTokenId,
                        ImageUrl = e.ImageUrl,
                        Data = e.Data
                    });
                }

            });
        }
    }
}