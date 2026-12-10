using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeA,TypeD")]
    public class NewsController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (NewsServant servant = new NewsServant(userInfo))
            {
                var vm = servant.List(false);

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
        public ActionResult Create(NewsCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (NewsServant servant = new NewsServant(userInfo))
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
        public ActionResult Detail(long id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (NewsServant servant = new NewsServant(userInfo))
            {
                var result = servant.Detail(id);

                return View(result.Value);
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(long id)
        {
            using (NewsServant servant = new NewsServant())
            {
                var result = servant.Delete(id);

                return Json(result);
            }
        }


        [HttpGet]
        public ActionResult Update(long id)
        {

            using (NewsServant servant = new NewsServant())
            {
                Optional<NewsUpdateViewModel> result = servant.Update(id);

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(NewsUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (NewsServant servant = new NewsServant(userInfo))
            {
                Optional<string> result = servant.Update(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Detail", new { id = vm.id });
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }
    }
}