using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Binodata.Web.Common.Interface;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class IssueTicketController : ApiController
    {
        private HttpServerUtilityBase server;

        public HttpServerUtilityBase Server
        {
            get
            {
                var context = Request.Properties["MS_HttpContext"] as HttpContextWrapper;
                return context.Server;
            }
            private set
            {
                server = value;
            }
        }

        /// <summary>
        /// 消費者APP 問題回報提交
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Token]
        [HttpPost]
        public IHttpActionResult CreateIssue([FromBody] IssueTicketCreateViewModel value)
        {
            using (IssueTicketServant servant = new IssueTicketServant())
            {
                var user = new UserInfoModel(Request);
                IStorageService stroage = StorageService.Create(Server, "Issue");
                var photos = value.Photos.ToArray();
                for (int i = 0; i < photos.Length; i++)
                {
                    string PhotoGuid = Guid.NewGuid().ToString();
                    stroage.Save(photos[i], PhotoGuid);
                    photos[i] = PhotoGuid;
                }
                value.Photos = photos;
                Optional<string> result = servant.CreateIssue(user.Phone, value);
                ApiResult<string> apiresult = ApiResultHandler.ConvertApiResult(result);
                return Ok(apiresult);
            }
        }
    }
}
