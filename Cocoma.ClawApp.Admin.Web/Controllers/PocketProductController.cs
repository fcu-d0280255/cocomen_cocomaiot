using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "管理者,TypeC")]
    public class PocketProductController : Controller
    {
        
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProductServant servant = new ProductServant(userInfo))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Update(int id)
        {
            using (ProductServant servant = new ProductServant())
            {
                Optional<PocketProductUpdateViewModel> result = servant.Update(id);
                if (result)
                {
                    return View(result.Value);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(PocketProductUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ProductServant servant = new ProductServant(userInfo))
            {
                Optional<string> result = servant.Update(vm);
                if (result)
                {
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Error500", "Error");
            }
        }
        
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PocketProductCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProductServant servant = new ProductServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }

    }
}