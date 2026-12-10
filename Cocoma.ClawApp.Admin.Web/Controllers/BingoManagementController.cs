using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.BingoManagementBusiness.ViewModels;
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
    public class BingoManagementController : Controller
    {
        // GET: Bingo
        public ActionResult Index()
        {
            using (BingoManagementServant servant = new BingoManagementServant(UserInfoService.Get(HttpContext)))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BingoManagementCreateViewModel vm)
        {
            using (BingoManagementServant servant = new BingoManagementServant(UserInfoService.Get(HttpContext)))
            {
                bool BallNumIsDup = servant.BallNumDuplicate(vm).Value;

                if (BallNumIsDup)
                {
                    ModelState.AddModelError("BallNumDuplicate", "球號輸入重複");
                }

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
            using (BingoManagementServant servant = new BingoManagementServant())
            {
                var result = servant.Delete(GUID);

                return Json(result);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BingoActive(Guid GUID)
        {
            using (BingoManagementServant servant = new BingoManagementServant())
            {
                var result = servant.BingoActive(GUID);

                return Json(result);
            }
        }
    }
}