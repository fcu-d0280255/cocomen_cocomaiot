using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class FourStarManagementController : Controller
    {
        // GET: FourStar
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (FourStarManagementServant servant = new FourStarManagementServant(userInfo))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FourStarManagementCreateViewModel vm)
        {
            using (FourStarManagementServant servant = new FourStarManagementServant())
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid GUID)
        {
            using (FourStarManagementServant servant = new FourStarManagementServant())
            {
                var result = servant.Delete(GUID);

                return Json(result);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FourStarActive(Guid GUID, Guid notActive)
        {
            using (FourStarManagementServant servant = new FourStarManagementServant())
            {
                var result = servant.FourStarActive(GUID, notActive);

                return Json(result);
            }
        }  
    }
}