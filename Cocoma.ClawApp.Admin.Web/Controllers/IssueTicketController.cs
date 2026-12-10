using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.IssueTicketBusiness.ViewModels;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD,TypeA")]
    public class IssueTicketController : Controller
    {
        public ActionResult Index(int Status)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var vm = servant.Index(Status);

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpGet]
        public ActionResult Detail(long id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.Detail(id);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult ChattingHall()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using(IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.ChattingHall();
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult ChattingDetail(string Account)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.ChattingDetail(Account);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult ChattingDetailForAppend(string Account, int CurrentPage)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant())
            {
                var result = servant.ChattingDetailForAppend(Account, CurrentPage);
                return Json(result.Value, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult UpdateStatus(string Account)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.UpdateStatus(Account);
                return RedirectToAction("ChattingHall");
            }
        }

        [HttpGet]
        public ActionResult FinishStatus(string Account)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.FinishStatus(Account);
                return RedirectToAction("ChattingHall");
            }
        }

        [HttpGet]
        public ActionResult Update(long id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.Update(id);
                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(IssueTicketUpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (IssueTicketServant servant = new IssueTicketServant(userInfo))
            {
                var result = servant.Update(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Detail", new { id = vm.Id });
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

    }
}