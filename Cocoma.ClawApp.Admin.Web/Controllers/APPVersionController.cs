using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "管理者")]
    public class APPVersionController : Controller
    {
        
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (APPVersionServant servant = new APPVersionServant(userInfo))
            {
                var vm = servant.Index();

                return View(vm.Value);
            }
        }

        [HttpGet]
        public ActionResult Update(long id)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (APPVersionServant servant = new APPVersionServant(userInfo))
            {
                var vm = servant.Update(id);

                return View(vm.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(APPVersionUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (APPVersionServant servant = new APPVersionServant(userInfo))
            {
                servant.Update(vm);

                return RedirectToAction("Index");
            }
        }

    }
}