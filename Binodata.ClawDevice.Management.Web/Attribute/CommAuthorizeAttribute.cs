using System;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Binodata.Common.Services;
using Binodata.Web.Common.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using Binodata.ClawDevice.Management.Business.CoreBusiness.HelperBusiness;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace Binodata.ClawDevice.Management.Web.Attribute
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