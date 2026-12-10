using System;
using System.Web.Mvc;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagerBusiness;
using Binodata.MetaTech.Common.Services;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Error;
using Binodata.ClawDevice.Management.Web.Areas.Services;

namespace Binodata.ClawDevice.Management.Web.Areas.ManagersManagement.Controllers
{
    [Account]
    [Authorize(Roles = "sa,管理者")]
    public class ManagersController : Controller
    {
        public ActionResult ManagersList()
        {
            var handleRoles = ManagerServant.HandleRoles(User.IsInRole("sa") ? "sa" : "管理者");
            return View( ManagerServant.IndexBy( handleRoles ) );
        }

        [HttpGet]
        public ActionResult Add()
        {
            ViewBag.Roles = ManagerServant.HandleRoles(User.IsInRole("sa") ? "sa" : "管理者");
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Add(CreateViewModel vm)
        {
            try
            {
                var dic = ManagerServant.CheckViewModel(vm.Mail, vm.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    ManagerServant.Add(User.Identity.Name, vm);
                }
                else
                {
                    ViewBag.Roles = ManagerServant.HandleRoles(User.IsInRole("sa") ? "sa" : "管理者");
                    return View(vm);

                }
            }
            catch(AuthenticationException ex)
            {
                ViewBag.Roles = ManagerServant.HandleRoles(User.IsInRole("sa") ? "sa" : "管理者");
                ModelState.AddModelError("AuthenticationException", ex.Message);
                return View(vm);
            }

            return RedirectToAction("ManagersList");
        }

        public ActionResult HasAccount([Bind(Include = "Account")]CreateViewModel vm)
        {
            string message = null;
            if (vm.Account != null || !vm.Account.Equals(""))
            {
                var result = ManagerServant.HasAccount(vm.Account);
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
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(Guid? guid)
        {
            if (!guid.HasValue)
                return Content("Guid 不可能為空值,可能混到舊版資料");

            ManagerServant.Delete( guid.Value );
            return RedirectToAction("ManagersList");
        }

        [HttpGet]
        public ActionResult Detail(Guid? guid)
        {
            using (var servant = new ManagerServant(UserInfoService.Get(HttpContext)))
            {
                if (!guid.HasValue)
                    return Content("Guid 不可能為空值,可能混到舊版資料");

               return View(ManagerServant.Find(guid.Value));
            }
        }

        [HttpGet]
        public ActionResult Update(Guid? guid)
        {
            if (!guid.HasValue)
                return Content("Guid 不可能為空值,可能混到舊版資料");

            return View( ManagerServant.Edit(guid.Value) );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateViewModel vm)
        {
            ManagerServant.Update(vm);
            return RedirectToAction("ManagersList");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            var result = AuthenticationService.ResetPassword( vm.Account, vm.Password);
            if (result)
                return RedirectToAction("ManagersList");
            else
                return Content( result.ErrorMessage );
        }

        
        protected override void OnException(ExceptionContext filterContext)
        {
            filterContext.Result = new ViewResult()
            {
                ViewName = "~/Views/Error/Error500.cshtml"
            };
            filterContext.ExceptionHandled = true;
        }
    }
}