using System;
using System.Web.Mvc;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System.IO;
using Cocoma.ClawApp.Business.Common;
using Binodata.Common.WebApi.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;
using System.Collections.Generic;
using System.Linq;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{

    public class SettingController : Controller
    {
        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商,TypeA,TypeB,TypeC,TypeD")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.Update(vm);

                if (result)
                {
                    return RedirectToAction("Detail", "Setting");
                }

                return RedirectToAction("Error500", "Error");
            }
        }


        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商,TypeA,TypeB,TypeC,TypeD")]
        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            ViewBag.Address = MvcHtmlString.Create(AddressServant.GetDefault());

            using (ClientServant servant = new ClientServant())
            {
                Optional<UpdateViewModel> result = servant.Edit(guid);

                return View(result.Value);
            }
        }


        [Account]
        [CocomaAuthorize(Roles = "特約商")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StoreUpdate(UpdateSettingStoreViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.StoreUpdate(vm);

                if (result)
                {
                    return RedirectToAction("Detail", "Setting");
                }

                return RedirectToAction("Error500", "Error");
            }
        }

        [Account]
        [CocomaAuthorize(Roles = "特約商")]
        [HttpGet]
        public ActionResult StoreUpdate(Guid guid)
        {
            ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
            ViewBag.Categories = GetCategoryTypeList().Select(x => new CategoryViewModel
            {
                Id = x.Id,
                Name = x.Name
            });

            using (ClientServant servant = new ClientServant())
            {
                Optional<UpdateSettingStoreViewModel> result = servant.StoreEdit(guid);

                return View(result.Value);
            }
        }
        public List<CategoryViewModel> GetCategoryTypeList()
        {
            using (ClientServant servant = new ClientServant())
            {
                Optional<List<CategoryViewModel>> result = servant.GetAllCategoryType();

                return result.Value;
            }
        }

        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商,特約商,TypeA,TypeB,TypeC,TypeD")]
        [HttpGet]
        public ActionResult AccountUpdate(Guid guid)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<UpdateSettingClientManagerViewModel> result = servant.SettingUpdate(guid);
                if (result)
                    return View(result.Value);
                else
                    return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }


        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商,特約商,TypeA,TypeB,TypeC,TypeD")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AccountUpdate(UpdateSettingClientManagerViewModel vm)
        {
            using (var servant = new ClientManagerServant(UserInfoService.Get(HttpContext)))
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.Mail, vm.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.SettingUpdate(vm);
                    if (result)
                        return RedirectToAction("Detail", "Setting");
                }
                else
                {
                    return View(vm);
                }

                return RedirectToAction("Error500", "Error");
            }
        }


        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商,特約商,TypeA,TypeB,TypeC,TypeD")]
        public ActionResult Detail()
        {
            UserInfo info = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(info))
            {
                Optional<ClientSettingViewModel> result = servant.GetClientDetail(info.ClientId);

                if (result)
                {
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }


        [Account]
        [CocomaAuthorize(Roles = "管理者,經銷商")]
        [HttpGet]
        public ActionResult GetQRCode(string text = "security")
        {
            string url = CombineUrl(text);
            return CreateQRCodeImage(url);
        }

        private string CombineUrl(string text)
        {
            string hostName = Request.Url.Authority;
            bool isSecureConnection = String.Equals(Request.ServerVariables["HTTP_X_FORWARDED_PROTO"], "https", StringComparison.OrdinalIgnoreCase);
            string httpSchema = (isSecureConnection == true ? "https" : "http");
            string url = string.Format("{0}://{1}{2}", httpSchema, hostName, text);
            return url;
        }

        [Account]
        [CocomaAuthorize(Roles = "管理者,特約商")]
        [HttpGet]
        public ActionResult GetOperatorQRCode(string text)
        {
            using (ClientServant servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.GetQRCode(text);

                return File(result.Value.ToArray(), "image/png");
            }
        }

        private ActionResult CreateQRCodeImage(string encrytText)
        {
            Optional<MemoryStream> result = QRCodeGenerator.GetQRCodeImage(encrytText);

            return File(result.Value.ToArray(), "image/png");
        }


        [HttpPost]
        public ActionResult ResetPassword(ResetPasswordViewModel vm)
        {
            ManagerServant.ResetPassword(vm.Account, vm.Password);
            return RedirectToAction("Detail");
        }

        [HttpGet]
        public ActionResult SharedRewardInfoUpdate()
        {
            using (var servant = new ClientServant(UserInfoService.Get(HttpContext)))
            {
                var result = servant.SharedRewardInfoUpdate();

                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SharedRewardInfoUpdate(ClientSharedRewardInfoViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ClientServant servant = new ClientServant(userInfo))
            {
                Optional<string> result = servant.SharedRewardInfoUpdate(vm);

                if (ModelState.IsValid)
                {
                    if (result)
                    {
                        return RedirectToAction("Detail");
                    }

                    return RedirectToAction("Error500", "Error");
                }
                return View(vm);
            }
        }
    }
}