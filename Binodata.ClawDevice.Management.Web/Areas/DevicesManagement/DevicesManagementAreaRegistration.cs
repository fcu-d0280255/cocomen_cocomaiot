using System.Web.Http;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.DevicesManagement
{
    public class DevicesManagementAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "DevicesManagement";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            //context.Routes.MapHttpRoute(
            //        name: "DevicesManagementApi",
            //        routeTemplate: "DevicesManagement/api/{controller}/{id}",
            //        defaults: new { id = RouteParameter.Optional }
            //        );

            context.MapRoute(
                "DevicesManagement_default",
                "DevicesManagement/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}