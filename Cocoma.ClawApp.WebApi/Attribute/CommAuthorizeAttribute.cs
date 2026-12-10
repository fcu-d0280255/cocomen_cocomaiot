using Binodata.Web.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Net.Http;
using System.Net.Http.Headers;
using Binodata.Common.Services;
using Newtonsoft.Json;
using System.Web.Http.Filters;
using Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness;

namespace Cocoma.ClawApp.WebApi.Attribute
{
    public class CommAuthorizeAttribute : ActionFilterAttribute
    {
        public string Roles { get; set; }
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);

            string token = actionContext.Request.Headers.Contains("token") ? actionContext.Request.Headers.GetValues("token").FirstOrDefault() : string.Empty;

            LoginResult login = AccountService.Decrypto(token);
            if (login.Roles.Intersect(PermitRoles()).Any() == false)
                actionContext.Response = ErrorResponse();
        }

        private HttpResponseMessage ErrorResponse()
        {
            HttpResponseMessage result = new HttpResponseMessage()
            {
                Content = new StringContent(JsonConvert.SerializeObject(ApiHelper.Error("Can Not Access")))
            };
            result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return result;
        }

        private string[] PermitRoles()
        {
            return Roles.Split(new char[] { ',' });
        }
    }

}