using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ASAppAccountBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using System.Web.Mvc;
using Cocoma.ClawApp.Business.ViewModels;
using System;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;
using Binodata.MetaTech.Common.Services;
using NLog;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "特約商")]
    public class ASAppAccountController : Controller
    {
        private Logger logger = LogManager.GetCurrentClassLogger();

        // GET: ASAppAccount
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ASAppAccountServant servant = new ASAppAccountServant(userInfo))
            {
                var result = servant.List(userInfo.ClientId);
                var value = result.Value;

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
        public ActionResult Create(ASAppAccountCreateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (var servant = new ASAppAccountServant(userInfo))
            {
                if (ModelState.IsValid)
                {
                    var result = servant.RegisterAuthorizedStore(vm, userInfo.ClientId);
                    if (result)
                        return RedirectToAction("Index");
                }
     
                return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

    
        public ActionResult HasAccount([Bind(Include = "Account")]ASAppAccountCreateViewModel vm)
        {
            string message = null;
            if (vm.Account != null || !vm.Account.Equals(""))
            {
                using (ASAppAccountServant servant = new ASAppAccountServant())
                {
                    var result = servant.HasAccount(vm.Account);
                    if (result.Value)
                    {
                        return Json(result.Value, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        message = "這個帳號已有人使用，請試試其他帳號。";
                        return Json(message, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid guid)
        {
            using (ASAppAccountServant servant = new ASAppAccountServant())
            {
                var result = servant.Delete(guid);

                return Json(result);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            var result = AuthenticationService.ResetPassword(vm.Account, vm.Password);
            if (result)
                return RedirectToAction("Index");
            else
                return Content(result.ErrorMessage);
        }
    }
}