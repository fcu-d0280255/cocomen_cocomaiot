using System.Web.Mvc;

namespace Binodata.Web.Auth.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
    }
}