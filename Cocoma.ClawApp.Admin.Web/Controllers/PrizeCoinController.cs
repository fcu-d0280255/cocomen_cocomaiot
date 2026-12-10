using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Admin.Web.Services;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PrizeCoinController : Controller
    {
        public ActionResult Index()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var vm = servant.Index((int)PrizeRuleTypeCode.Coin);
                return View(vm.Value);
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
        public ActionResult Update(Guid GUID)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var result = servant.Edit(GUID);
                return View(result.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(UpdateViewModel vm)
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

                servant.Update(vm);
                return RedirectToAction("Detail", new { GUID = vm.GUID });
            }
        }
    }
}