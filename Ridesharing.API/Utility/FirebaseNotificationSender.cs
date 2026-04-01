using FirebaseAdmin.Messaging;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Ridesharing.API.Models;
using Microsoft.Ajax.Utilities;
using System.Configuration;
using static Google.Apis.Requests.BatchRequest;
using Newtonsoft.Json;

namespace Ridesharing.API.Utility
{
    public static class NotificationSender
    {
        static string serviceAccountKey = ConfigurationManager.AppSettings["serviceAccountKey"].ToString();

        public static void initialize()
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(serviceAccountKey)
                });
            }
        }
        public static async Task<FirebaseMessagingResponseModel> SendNotificationAsync(FirebaseMessagingRequestModel model)
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(serviceAccountKey)
                });
            }

            Message message = new Message();
            message.Token = model.DeviceToken;
            message.Notification = new Notification()
            {
                Title = model.Title,
                Body = model.Body,
                ImageUrl = model.ImageUrl
            };

            message.Data = model.Data;

            try
            {
                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
                return new FirebaseMessagingResponseModel() { Success = true, Message = response };

            }
            catch (Exception ex)
            {
                return new FirebaseMessagingResponseModel() { Success = false, Message = ex.Message };
            }
        }
        public static async Task<FirebaseMessagingResponseModel> SendMultipleNotificationAsync(List<string> deviceTokens, FirebaseMessagingRequestModel model)
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(serviceAccountKey)
                });
            }

            MulticastMessage message = new MulticastMessage();
            message.Tokens = deviceTokens;
            message.Notification = new Notification()
            {
                //Title = model.Title,
                //Body = model.Body,
                ImageUrl = model.ImageUrl
            };

            message.Data = model.Data;

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

                model.Data = new Dictionary<string, string>()
                {
                    {"Id", model.Id.ToString()},
                    {"Response", JsonConvert.SerializeObject(response) }
                };

                return await SendNotificationAsync(model);

            }
            catch (Exception ex)
            {
                return new FirebaseMessagingResponseModel() { Success = false, Message = ex.Message };
            }
        }
    }
}
