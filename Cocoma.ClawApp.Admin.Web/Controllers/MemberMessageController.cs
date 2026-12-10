using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.MemberMessageBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD,TypeA")]
    public class MemberMessageController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult MemberSearch()
        {
            return View(new MemberMessageSearchViewModel());
        }

        [HttpPost]
        public ActionResult MemberSearch(MemberMessageSearchViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                var result = servant.MemberSearch(vm);

                var value = result.Value;

                return View("~/Views/MemberMessage/Index.cshtml", value);
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                Optional<MemberMessageCreateViewModel> result = servant.InitActivityPrizeAdd();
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
        public ActionResult Create(MemberMessageCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(vm);

                    if (result)
                    {
                        return RedirectToAction("ChattingDetail", "IssueTicket", new { Account = vm.Account, Amount = 30});
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }

        [HttpGet]
        public ActionResult CreateByIssue(MemberMessageCreateByIssueViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                Optional<MemberMessageCreateViewModel> result = servant.InitActivityPrizeAdd(vm);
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

        [HttpGet]
        public ActionResult Detail(long id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (MemberMessageServant servant = new MemberMessageServant(userInfo))
            {
                var result = servant.Detail(id);

                return View(result.Value);
            }

        }
    }
}