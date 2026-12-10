using System.Web.Mvc;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagerBusiness;
using Binodata.ClawDevice.Management.Web.Areas.Services;

namespace Binodata.ClawDevice.Management.Web.Controllers
{
    public class LoginController : Controller
    {
        [Account]
        [Authorize(Roles = "管理者,主機管理者,下層單位")]
        public ActionResult Details()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ManagerServant servant = new ManagerServant(userInfo))
            {
                var vm = ManagerServant.FindByAccount(User.Identity.Name);

                return View(vm);
            }
        }
    }
}