using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者, TypeD")]
    public class ActivityPrizeController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                var vm = servant.PrizeList();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult TitleList()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                var vm = servant.TitleList();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult RuleList()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                var vm = servant.RuleList();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult CreateTitle()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                Optional<ActivityPrizeCreateTitleViewModel> result = servant.InitAttributeAdd();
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
        public ActionResult CreateTitle(ActivityPrizeCreateTitleViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.CreateTitle(vm);

                    if (result)
                    {
                        return RedirectToAction("TitleList");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        [HttpGet]
        public ActionResult CreateRule()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                Optional<ActivityPrizeCreateRuleViewModel> result = servant.InitRuleAdd();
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
        public ActionResult CreateRule(ActivityPrizeCreateRuleViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.CreateRule(vm);

                    if (result)
                    {
                        return RedirectToAction("RuleList");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        [HttpGet]
        public ActionResult CreatePrize()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                Optional<ActivityPrizeCreatePrizeViewModel> result = servant.InitPrizeAdd();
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
        public ActionResult CreatePrize(ActivityPrizeCreatePrizeViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.CreatePrize(vm);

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
        public ActionResult CreatePoint()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                Optional<ActivityPrizeCreatePrizeViewModel> result = servant.InitPointAdd();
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
        public ActionResult CreatePoint(ActivityPrizeCreatePrizeViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.CreatePoint(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        public ActionResult HasPrizeTitle([Bind(Include = "Title")]ActivityPrizeCreateTitleViewModel vm)
        {
            using (var servant = new ActivityPrizeServant())
            {
                string message = null;

                if (vm.Title != null || !vm.Title.Equals(""))
                {
                    var result = servant.HasPrizeTitle(vm.Title);
                    if (!result.Value)
                    {
                        message = "此活動名稱已經存在，請輸入其他名稱。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteTitle(Guid guid)
        {
            using (ActivityPrizeServant servant = new ActivityPrizeServant())
            {
                var result = servant.DeleteTitle(guid);

                return Json(result);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePrize(Guid guid)
        {
            using (ActivityPrizeServant servant = new ActivityPrizeServant())
            {
                var result = servant.DeletePrize(guid);

                return Json(result);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteRule(int id)
        {
            using (ActivityPrizeServant servant = new ActivityPrizeServant())
            {
                var result = servant.DeleteRule(id);

                return Json(result);
            }
        }
    }
}