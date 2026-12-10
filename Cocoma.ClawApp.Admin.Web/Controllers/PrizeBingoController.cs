using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Configuration;
using Cocoma.ClawApp.Admin.Web.Services;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.Model;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PrizeBingoController : Controller
    {
        public ActionResult Index()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var vm = servant.Index((int)PrizeRuleTypeCode.Bingo);
                return View(vm.Value);
            }
        }

        public ActionResult Detail(Guid GUID)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (PrizeCommonServant servant = new PrizeCommonServant(userInfo))
            {
                var result = servant.Details(GUID);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                return View(new CreateViewModel
                {
                    PrizeRuleList = servant.GetRuleList((int)PrizeRuleTypeCode.Bingo).Value
                });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(CreateViewModel vm)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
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

        [HttpGet]
        public ActionResult Update(Guid GUID)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                ViewBag.PrizeRuleList = servant.GetRuleList((int)PrizeRuleTypeCode.Bingo).Value;
                var result = servant.Edit(GUID);
                return View(result.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(UpdateViewModel vm, int PrizeRuleId)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                /*bool error = false;
                if (error |= PrizeValidServant.IsTitleRepeat(vm))
                    ModelState.AddModelError("Title", "獎項重複");

                if (error |= PrizeValidServant.IsNameRepeat(vm))
                    ModelState.AddModelError("Name", "獎品名稱重複");

                if (error)
                    return Update(vm.GUID);*/

                servant.BingoUpdate(vm, PrizeRuleId);
                return RedirectToAction("Detail", new { GUID = vm.GUID });
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult TooglePublish(Guid GUID)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                servant.TooglePublish(GUID);
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid GUID)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var result = servant.Delete(GUID);

                return Json(result);
            }
        }
    }
}