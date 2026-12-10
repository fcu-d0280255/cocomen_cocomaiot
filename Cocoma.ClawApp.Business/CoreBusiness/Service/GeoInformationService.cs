using Binodata.IoT.Library.CommonModel;
using Binodata.IoT.Library.NetWork.Http;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Service
{
    /// <summary>
    /// 地理資訊 相關服務
    /// </summary>
    public class GeoInformationService
    {
        private string locationInfoUrl;
        private string serviceApiKey;

        public GeoInformationService(string thirdPartyApiUrl, string apiKey)
        {
            locationInfoUrl = thirdPartyApiUrl;
            serviceApiKey = apiKey;
        }

        /// <summary>
        /// Get locaiotn including long, lat information
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public LocationInformation GetLocationInfoByAddress(string address)
        {
            var info = new LocationInformation();

            string serviceUrl = GetGoogleMapApiUrl(address);

            var rawGetHandler = HttpGetHandler.Excute(serviceUrl);

            LatLngViewModel vm = JsonConvert.DeserializeObject<LatLngViewModel>(rawGetHandler);

            if (vm.Results.Count() > 0)
            {
                GoogleMapApiResult googleApiResult = vm.Results.First();
                info.Latitude = googleApiResult.Geometry.Location.LocationLat;
                info.Longitude = googleApiResult.Geometry.Location.LocationLng;
            }

            return info;
        }

        public string GetGoogleMapApiUrl(string address)
        {
            return string.Format("{0}?address={1}&key={2}", locationInfoUrl, address, serviceApiKey);
        }
    }
}
