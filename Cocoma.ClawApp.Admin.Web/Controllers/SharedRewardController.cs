using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.SharedRewardBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者")]
    public class SharedRewardController : Controller
    {
        
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (SharedRewardServant servant = new SharedRewardServant(userInfo))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Update(long id)
        {
            using (SharedRewardServant servant = new SharedRewardServant())
            {
                Optional<SharedRewardUpdateViewModel> result = servant.Update(id);

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(SharedRewardUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (SharedRewardServant servant = new SharedRewardServant(userInfo))
            {
                Optional<string> result = servant.Update(vm);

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

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

    }
}