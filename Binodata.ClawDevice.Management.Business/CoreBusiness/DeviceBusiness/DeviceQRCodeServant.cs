using Binodata.ClawDevice.Management.Business.CoreBusiness.Services;
using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Helper;
using Binodata.IoT.Library.NetWork.Http;
using Binodata.IoT.Library.NetWork.Http.Common;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace Binodata.ClawDevice.Management.Business.CoreBusiness.DeviceBusiness
{
    public class DeviceQRCodeServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private string apiPath = "api/encode/";

        private string requestPath = "";

        public DeviceQRCodeServant()
        {
            string path = WebConfigurationManager.AppSettings["ClawAppWebApi"];
            requestPath = path + apiPath;
        }

        public DeviceQRCodeServant(string hostName)
        {
            requestPath = hostName + apiPath;
        }

        public ApiResult<string> GetDeviceQRCodeImage(string secureDeviceMacAddress)
        {
            return logger.TryCatch(()=> {
                QRCodeImageGenerator qrCodeGenerator = new QRCodeImageGenerator(500,500);
                string result = qrCodeGenerator.Generate(secureDeviceMacAddress);
                ApiResult<string> apiResult = new ApiResult<string>();
                apiResult.Valid = true;
                apiResult.Value = result;
                apiResult.ResultCode = 0;
                return apiResult;
            });
        }

        public string GetDeviceQRCodeText(string deviceGuid)
        {
            HttpClientValue clientValue = new HttpClientValue(requestPath);
            HttpRawPostHandler rawPostHandler = new HttpRawPostHandler(clientValue);

            var model = new { Guid = deviceGuid };

            string requestData = JsonConvert.SerializeObject(model);

            var result = rawPostHandler.SendRequest(requestData);

            ApiResult<string> apiResult = JsonConvert.DeserializeObject<ApiResult<string>>(result);

            if (apiResult.Valid)
            {
                return apiResult.Value;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
