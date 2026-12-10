using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.ManagersManagement
{
    public class ManagersManagementAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "ManagersManagement";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "ManagersManagement_default",
                "ManagersManagement/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}