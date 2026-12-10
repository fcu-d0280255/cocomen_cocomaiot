using System.Linq;
using System.Web.Mvc;


namespace Binodata.ClawDevice.Management.Web.Areas.ManagersManagement.Controllers
{
    public class RolesController : Controller
    {
        [AllowAnonymous]
        [ChildActionOnly]
        public ActionResult Enable(string roles)
        {
            string[] permitRoles = roles.Split( new char[] {','} );

            if (permitRoles.Any(role => User.IsInRole(role)))
                return Content("");
            else
                return Content("display:none;");
        }
    }
}