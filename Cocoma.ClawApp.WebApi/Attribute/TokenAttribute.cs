using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Binodata.Web.Common.Services;



namespace Cocoma.ClawApp.WebApi.Attribute
{
    public class TokenAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);

            string phone = actionContext.Request.Headers.Contains("phone") ? actionContext.Request.Headers.GetValues("phone").FirstOrDefault() : string.Empty;
            string token = actionContext.Request.Headers.Contains("token") ? actionContext.Request.Headers.GetValues("token").FirstOrDefault() : string.Empty;

            Validate(phone,token);
            actionContext.Request.Properties.Add(new KeyValuePair<string, object>("phone", phone) );
        }

        private static void Validate(string phone, string token)
        {
            if (string.IsNullOrEmpty(phone))
                throw new FormatException("phone header empty");
            else if (string.IsNullOrEmpty(token))
                throw new FormatException("token header empty");
#if !DEBUG
            var result = JwtWebService.VerifyToken(phone, token);
            if (!result)
                throw new MethodAccessException();
#endif
        }
    }
}