using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ClientsBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ViewModels;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Web.Areas.Attribute;
using Binodata.ClawDevice.Management.Web.Areas.Services;
using Binodata.IoT.Library.Utility;
using Binodata.MetaTech.Common.Services;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.ClientsManagement.Controllers
{
    [Account]
    [Authorize(Roles = "管理者,主機管理者,下層單位")]
    public class ClientManagerController : Controller
    {
        private const int PAGE_SIZE = 10;

        public ActionResult ClientManagerList()
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<List<ClientManagerViewModel>> result = servant.GetManagersList();
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        //public ActionResult ClientManagerListPartial(int page = 1)
        //{
        //    using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
        //    {
        //        page = page < 1 ? 1 : page;
        //        Optional<IPagedList<ClientManagerViewModel>> result = servant.PageList(page, PAGE_SIZE);
        //        if (result)
        //            return PartialView("_PagedClientManagerList", result.Value);
        //        else
        //            return RedirectToAction("Error500", "Error", new { Area = "" });
        //    }
        //}
        
        [HttpGet]
        public ActionResult Add()
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<CreateClientManagerViewModel> result = servant.Add();
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(CreateClientManagerViewModel vm)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.Mail,vm.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.Add(vm);
                    if (result)
                        return RedirectToAction("ClientManagerList");
                }
                else
                {
                    Optional<CreateClientManagerViewModel> result = servant.AddInvalid(vm);
                    if (result)
                        return View(result.Value);

                }
                return RedirectToAction("Error500", "Error", new { area = "" });

            }
        }

        public ActionResult HasAccount([Bind(Include = "Account")]CreateClientManagerViewModel vm)
        {
            string message = null;
            if (vm.Account != null || !vm.Account.Equals(""))
            {
                var result = Business.CoreBusiness.ManagerBusiness.ManagerServant.HasAccount(vm.Account);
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

        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<UpdateClientManagerViewModel> result = servant.Update(guid);
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(Guid guid, UpdateClientManagerViewModel vm)
        {
            vm.ManagerGUID = guid;
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                if (ModelState.IsValid)
                {
                    var result = servant.Update(vm);
                    if (result)
                        return RedirectToAction("ClientManagerList");
                }
                else
                {
                    var result = servant.UpdateInvalid(vm);
                    return View(result.Value);
                }
                return RedirectToAction("Error500", "Error", new { area = "" });
            }

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            var result = AuthenticationService.ResetPassword(vm.Account, vm.Password);
            if (result)
                return RedirectToAction("ClientManagerList");
            else
                return Content(result.ErrorMessage);
        }

        [HttpGet]
        public ActionResult Detail(Guid guid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Detail(guid);
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Guid guid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Delete(guid);
                if (result)
                    return RedirectToAction("ClientManagerList");
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }
    }

}