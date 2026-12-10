using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.Attribute;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    public class PrizeController : Controller
    {
        // GET: /<controller>/
        public IActionResult Index()
        {
            return View();
        }

        //[Token]
        //[ApiException]
        //[ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(PrizeCreateRequest request)
        {
            using (PrizeServant servant = new PrizeServant())
            {
                if (ModelState.IsValid)
                {
                    Optional<PrizeCreateResponse> result = servant.Create(request, null);
                    if (result)
                    {
                        return RedirectToAction("Index", result.Value);
                    }
                    return RedirectToAction("Error500", "Error");
                }
                return View(request);
            }
        }
    }
}
