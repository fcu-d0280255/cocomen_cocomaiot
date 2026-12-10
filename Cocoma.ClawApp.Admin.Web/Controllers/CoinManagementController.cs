using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CoinManagementBusiness.ViewModels;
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
    public class CoinManagementController : Controller
    {
        public ActionResult Index()
        {
            using (CoinManagementServant servant = new CoinManagementServant(UserInfoService.Get(HttpContext)))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProbValue(UpdateCoinProbValueViewModel vm)
        {
            CoinManagementServant servant = new CoinManagementServant();

            var result = servant.UpdateProbValue(vm);

            return Json(result);
        }

        [HttpGet]
        public ActionResult Update(int id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (CoinManagementServant servant = new CoinManagementServant(userInfo))
            {
                Optional<UpdateViewModel> result = servant.InitCoinPrize(id);
                if (result)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error", new { Area = "" });
                }
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (CoinManagementServant servant = new CoinManagementServant(userInfo))
            {
                Optional<UpdateViewModel> result = servant.Update(vm);

                if (ModelState.IsValid)
                {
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