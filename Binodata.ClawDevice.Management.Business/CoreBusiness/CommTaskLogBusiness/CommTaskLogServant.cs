using Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness.ViewModels;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.NetWork.Http;
using Binodata.IoT.Library.NetWork.Http.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.CommTaskLogBusiness
{
    public class CommTaskLogServant
    {

        private string apiPath = "api/deviceplaylog/";

        private string requestPath = "";

        public CommTaskLogServant()
        {
            string path = WebConfigurationManager.AppSettings["ClawAppWebApi"];
            requestPath = path + apiPath;
        }

        public CommTaskLogServant(string hostName)
        {
            requestPath = hostName + apiPath;
        }

        public List<CommTaskViewModel> GetDeviceCommLog(RequestCommLogModel model, Dictionary<string, string> timeZoneHeaders)
        {
            HttpClientValue clientValue = new HttpClientValue(requestPath);
            HttpRawPostHandler rawPostHandler = new HttpRawPostHandler(clientValue, timeZoneHeaders);

            string requestData = JsonConvert.SerializeObject(model);

            var result = rawPostHandler.SendRequest(requestData);

            ApiResult<List<CommTaskViewModel>> apiResult = JsonConvert.DeserializeObject<ApiResult<List<CommTaskViewModel>>>(result);

            if (apiResult.Valid)
            {
                return apiResult.Value;
            }
            else
            {
                return new List<CommTaskViewModel>();
            }
        }
    }
}
