using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Controllers
{
    [Account]
    public class HomeController : Controller
    {
        [Authorize(Roles = "sa,管理者,主機管理者,下層單位")]
        public ActionResult Index()
        {
            return View();
            //return RedirectToAction("Index", "Devices", new { Area = "DevicesManagement" });
        }
    }
}