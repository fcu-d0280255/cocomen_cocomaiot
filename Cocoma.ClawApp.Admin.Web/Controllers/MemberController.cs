using System;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "管理者,TypeA,TypeD")]
    public class MemberController : Controller
    {
        public ActionResult Index()
        {
            SearchViewModel vm = new SearchViewModel();
            return View(vm);
        }
        
        [HttpPost]
        public ActionResult Search(SearchViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (ProfileServant servant = new ProfileServant(userInfo))
            {
                return Json(servant.Search(vm).Value);
            }
        }

        public ActionResult Details(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProfileServant servant = new ProfileServant(userInfo))
            {
                var vm = servant.Details(guid);

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProfileServant servant = new ProfileServant(userInfo))
            {
                var vm = servant.Edit(guid);

                var value = vm;

                return View(value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(Guid MemberGuid, UpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProfileServant servant = new ProfileServant(userInfo))
            {
                servant.Update(MemberGuid, vm);

                return RedirectToAction("Details", new { guid = MemberGuid });
            }
        }

        public ActionResult ActiveList(int Days)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProfileServant servant = new ProfileServant(userInfo))
            {
                var vm = servant.ActiveList(Days);

                return View(vm);
            }

        }

        public ActionResult MemberLog(string Account)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using(ProfileServant servant = new ProfileServant())
            {
                var vm = servant.MemberLog(Account);

                return View(vm);
            }
        }
    }
}