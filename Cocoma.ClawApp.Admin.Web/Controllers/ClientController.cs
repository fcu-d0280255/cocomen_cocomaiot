using System;
using System.Web.Mvc;
using Binodata.Common.WebApi.Services;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;
using Binodata.MetaTech.Common.Services;
using System.Web.Configuration;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.AppointedStoreBusiness;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,經銷商,TypeC,TypeB")]
    public class ClientController : Controller
    {
        #region ==== Client =====

        [HttpGet]
        public ActionResult Index()
        {
            var user = UserInfoService.Get(HttpContext);
            using (ClientServant servant = new ClientServant(user))
            {
                var result = servant.Index();

                if (result)
                {
                    ViewBag.UserLayer = user.Layer;
                    ViewBag.Account = user.Account;
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        [HttpGet]
        public ActionResult Details(Guid guid)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Details(guid);

                if (result)
                {
                    ViewBag.ClientGuid = guid;
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            CreateViewModel vm = new CreateViewModel();
            ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
            return View(vm);
        }
      
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(CreateViewModel vm)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                //Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm);
                //if (dic)
                //    ModelState.Merge(dic.Value);

                //if (ModelState.IsValid)
                //{
                var result = servant.Create(vm);

                if (result || UserInfoService.Get(HttpContext).Layer > 1)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
                //}
                //return View(vm);
            }

        }

        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Edit(guid);

                if (result)
                {
                    ViewBag.ClientGuid = guid;
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(UpdateViewModel vm)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Update(vm);

                if (result)
                {
                    return RedirectToAction("Details", new { guid = vm.ClientGUID });
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(Guid guid)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Delete(guid);

                if (result)
                {
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeStatus(IndexViewModel vm, int status)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                Optional<string> result = servant.ChangeStatus(vm, status);

                return Json(result);
            }
        }

        public ActionResult HasIDN([Bind(Include = "IDN")]CreateViewModel vm)
        {
            using (var servant = new ClientServant())
            {
                string message = null;

                if (vm.IDN != null || !vm.IDN.Equals(""))
                {
                    var result = servant.HasIDN(vm.IDN);
                    if (!result.Value)
                    {
                        message = "此身分證/統編已經存在，請輸入其他身分證/統編。";
                        return Json(message, JsonRequestBehavior.AllowGet);

                    }
                    return Json(result.Value, JsonRequestBehavior.AllowGet);
                }
                return Json(true, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region ==== ClientManager ====
        public ActionResult HasAccount([Bind(Include = "Account")]CreateClientManagerViewModel vm)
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


        [HttpGet]
        public ActionResult ClientManagerCreate(Guid clientGuid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<CreateClientManagerViewModel> result = servant.Create(clientGuid);
                if (result)
                {
                    ViewBag.ClientGuid = clientGuid;
                    return View(result.Value);
                }
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClientManagerCreate(CreateClientManagerViewModel vm)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.Mail, vm.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.Create(vm);
                    if (result)
                        return RedirectToAction("Details", new { guid = vm.ClientGuid });
                }
                else
                {
                    return View(vm);

                }
                return RedirectToAction("Error500", "Error", new { area = "" });

            }
        }

        [HttpGet]
        public ActionResult ClientManagerDetail(Guid guid, Guid clientGuid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Detail(guid);
                if (result)
                {
                    ViewBag.ClientGuid = clientGuid;
                    return View(result.Value);
                }
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpGet]
        public ActionResult ClientManagerUpdate(Guid guid)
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
        public ActionResult ClientManagerUpdate(UpdateClientManagerViewModel vm)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.Mail, vm.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.Update(vm);
                    if (result)
                        return RedirectToAction("ClientManagerDetail", new { guid = vm.GUID });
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
                return RedirectToAction("Details", new { guid = vm.GUID });
            else
                return Content(result.ErrorMessage);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClientManagerDelete(Guid guid, Guid ClientGUID)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Delete(guid);

                if (result)
                {
                    return RedirectToAction("Details", new { guid = ClientGUID });
                }

                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        [HttpGet]
        public ActionResult ClientBankInfoUpdate(Guid clientGUID)
        {
            using (var servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.ClientBankInfoUpdate(clientGUID);

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClientBankInfoUpdate(ClientBankViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(userInfo))
            {
                Optional<string> result = servant.ClientBankInfoUpdate(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Details", new { guid = vm.ClientGUID });
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }

        #endregion
    }
}