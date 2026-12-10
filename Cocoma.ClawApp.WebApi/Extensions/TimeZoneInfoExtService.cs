using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace Cocoma.ClawApp.WebApi.Extensions
{
    public static class ApiTimeZoneInfoExtService
    {
        public static string GetClientTimeZone(this ApiController apiController)
        {
            var headers = apiController.Request.Headers;
            
            string timeZone = null;

            if (headers.Contains("ClientTimeZoneInfo"))
            {
                timeZone = headers.GetValues("ClientTimeZoneInfo").First();
            }

            return timeZone;
        }
    }

}