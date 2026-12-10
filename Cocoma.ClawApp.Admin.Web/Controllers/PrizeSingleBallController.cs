using System;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.Business.CoreBusiness.BallBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using System.Web.Configuration;
using Cocoma.ClawApp.Admin.Web.Services;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PrizeSingleBallController : Controller
    {
        public ActionResult Index()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var vm = servant.Index((int)PrizeRuleTypeCode.SingleBall);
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
                    PrizeRuleList = servant.GetRuleList((int)PrizeRuleTypeCode.SingleBall).Value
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
                    servant.Create(vm);
                    return RedirectToAction("Index");
                }

                return View(vm);
            }
        }

        public ActionResult HasPrizeTitle([Bind(Include = "Title")]CreateViewModel vm)
        {
            using (var servant = new PrizeCommonServant())
            {
                string message = null;

                if (vm.Title != null || !vm.Title.Equals(""))
                {
                    var result = servant.HasPrizeTitle(vm.Title);
                    if (!result.Value)
                    {
                        message = "此獎項已經存在，請輸入其他獎項。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult HasPrizeName([Bind(Include = "Name")]CreateViewModel vm)
        {
            using (var servant = new PrizeCommonServant())
            {
                string message = null;

                if (vm.Name != null || !vm.Name.Equals(""))
                {
                    var result = servant.HasPrizeName(vm.Name);
                    if (!result.Value)
                    {
                        message = "此獎品名稱已經存在，請輸入其他獎品名稱。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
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
        public ActionResult Delete(Guid GUID)
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                servant.Delete(GUID);

                return RedirectToAction("Index");
            }
        }

        
    }
}