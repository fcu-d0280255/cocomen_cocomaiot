using System;
using Cocoma.ClawApp.Business.CoreBusiness.CommBusiness.Models;
using Cocoma.ClawApp.Business.CoreBusiness.Exceptions;
using Binodata.MetaTech.Common.Services;
using System.Web.Configuration;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.CommServerBusiness.ViewModels;
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using System.IO;
using Binodata.IoT.Library.NetWork.Http.Common;
using Binodata.IoT.Library.NetWork.Http;
using Binodata.IoT.Library.DataResult;
using NLog;
using Binodata.IoT.Library.Extension;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.CommBusiness
{
    public class CommServerServant
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        private static string commServerHost = WebConfigurationManager.AppSettings["CocomenCommServerHost"];
        private static string CommServerAuth = WebConfigurationManager.AppSettings["CommServerAuthValue"];

        public static CommResultModel StartGame(Guid deviceGuid, string taskId)
        {
            string url = string.Format("{0}/commserver/play/{1}/{2}", commServerHost, deviceGuid.ToString(), taskId);

            var result = ProtocolService.JsonGet<CommResultModel>(url);
            if (result == null)
                throw new Exception("Json Format Modify?");
            else if (result.ResultCode != 0)
                throw new CommException { ResultCode = result.ResultCode, ResultMessage = result.ResultMessage };

            return result;
        }

        public Optional<string> SetZero(ZeroViewModel vm)
        {
            return logger.TryCatch(() =>
            {
                string url = string.Format("{0}/commserver/zero", commServerHost);

                HttpClientValue clientValue = new HttpClientValue(url);

                Dictionary<string, string> Headers = new Dictionary<string, string>();
                Headers.Add("Authorization", CommServerAuth);

                HttpRawPostHandler rawPostHandler = new HttpRawPostHandler(clientValue, Headers);

                var model = new { BallNumber = vm.BallNumber };

                var serializer = new JavaScriptSerializer();
                var json = serializer.Serialize(model);
                                
                var result = rawPostHandler.SendRequest(json);

                return Optional<string>.Ok("OK");
            });
        }
    }
}
