using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.NetWork.Http;
using Binodata.IoT.Library.NetWork.Http.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace Cocoma.ClawApp.Business.CoreBusiness.Service
{
    public class PushService
    {
        public Optional<string> SendPushNotification<T>(string pushtoken, string Title, string text, T vm)
        {

            string url = "https://fcm.googleapis.com/fcm/send";
            //string applicationID = WebConfigurationManager.AppSettings["PushAuthorization"];
            string applicationID = "AAAAZmCKG0g:APA91bH2WRy3fLmzXavYpiqS-23DvawjTXwX0o7Fvr7DqHxzYvncWUA7esB19qUzXJoYZJad41K-fhcaSJiKyJuryVNvqdRjm3xWfchlHNcbcIOs3hIt8T09WBUMAI6XTzti2d-d57d3";
            string keyValue = string.Format("key={0}", applicationID);

            HttpClientValue clientValue = new HttpClientValue(url);

            Dictionary<string, string> Headers = new Dictionary<string, string>();
            Headers.Add("Authorization", keyValue);

            HttpRawPostHandler rawPostHandler = new HttpRawPostHandler(clientValue, Headers);

            var model = new
            {
                to = pushtoken,
                notification = new
                {
                    title = Title,
                    body = text,
                    sound = "Enabled"
                },

                data = vm
            };

            var serializer = new JavaScriptSerializer();
            var json = serializer.Serialize(model);

            var result = rawPostHandler.SendRequest(json);

            return Optional<string>.Ok("Success");
        }
    }
}
