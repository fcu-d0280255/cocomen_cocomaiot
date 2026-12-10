using System;
using System.Linq;
using System.Collections.Generic;
using Binodata.Web.Common.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cocoma.ClawApp.ShoppingMall.Web.Attribute
{
    public class TokenAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            base.OnActionExecuting(actionContext);

            string phone = actionContext.HttpContext.Request.Headers["phone"];
            string token = actionContext.HttpContext.Request.Headers["token"];
            
            Validate(phone,token);
            //actionContext.HttpContext.Request.Properties.Add(new KeyValuePair<string, object>("phone", phone) );
        }

        private static void Validate(string phone, string token)
        {
            if (string.IsNullOrEmpty(phone))
                throw new FormatException("phone header empty");
            else if (string.IsNullOrEmpty(token))
                throw new FormatException("token header empty");

            var result = JwtWebService.VerifyToken(phone, token);
            if (!result)
                throw new MethodAccessException();
        }
    }
}