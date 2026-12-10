using System.Web.Mvc;
using Cocoma.ClawApp.Admin.Web.Models;
using Binodata.IoT.Library.Utility;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Models;
using Binodata.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness;
using Cocoma.ClawApp.Business;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;
using System.Linq;
using Binodata.Libary.Utility;
using System;
using Cocoma.ClawApp.Admin.Web.Services.AccountPage;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels;
using System.Collections.Generic;
using System.Web.Configuration;
using Cocoma.ClawApp.Business.CoreBusiness.Service;
using GoogleRecaptcha;
using NLog;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login(string ReturnUrl)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var result = AuthenticationService.Login(vm.Account, vm.Password);

                if (result)
                {
                    IRecaptcha<RecaptchaV2Result> recaptcha = new RecaptchaV2(new RecaptchaV2Data() { Secret = "6LdXTC0UAAAAAENbrbfsTU1oYYIfJCB0oFELuaPm" });

                    var RobotResult = recaptcha.Verify();

                    if (RobotResult.Success)
                    {
                        return VerfiyLoginRoleGivePage(result);
                    }
                }
                ModelState.AddModelError("Error", "登入發生錯誤");
            }
            return View(vm);
        }


        private ActionResult VerfiyLoginRoleGivePage(VOptional<LoginResult> result)
        {
            var userInfo = UpdateUserInfo(result.Value);

            Tuple<string, string> homePage = PageDirectService.GetDirectPageByRole(userInfo);

            return RedirectToAction(homePage.Item1, homePage.Item2);
        }

        public ActionResult LogOut()
        {
            AccountService.Delete(HttpContext.ApplicationInstance.Context);
            return RedirectToAction("Index", "Home");
        }

        private UserInfo UpdateUserInfo(LoginResult loginResult)
        {
            AccountModel model = ManagerServant.GenerateAccount(loginResult);
            UserInfo info = new UserInfo
            {
                Account = model.Account,
                NickName = model.NickName,
                Roles = model.Roles,
                UserId = model.UserId,
                Layer = model.Layer,
                ClientId = model.ClientId
            };
            AccountService.Update(info, HttpContext.ApplicationInstance.Context);
            return info;
        }

        [HttpGet]
        public ActionResult Register(string id)
        {
            var vm = ClientStaticServant.CheckClientByAccount(id);

            ViewBag.Address = MvcHtmlString.Create(Binodata.Common.WebApi.Services.AddressServant.Get());
            ViewBag.Categories = GetCategoryTypeList().Select(x => new CategoryViewModel
            {
                Id = x.Id,
                Name = x.Name
            });

            return View(vm);
        }
        public List<CategoryViewModel> GetCategoryTypeList()
        {
            using (ClientServant servant = new ClientServant())
            {
                Optional<List<CategoryViewModel>> result = servant.GetAllCategoryType();

                return result.Value;
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel vm)
        {
            using (var servant = new ClientManagerServant())
            {
                Optional<ModelStateDictionary> dic = servant.CheckViewModel(vm.AccountViewModel.Mail, vm.AccountViewModel.CellPhoneNumber);
                if (dic)
                    ModelState.Merge(dic.Value);

                if (ModelState.IsValid)
                {
                    var result = servant.RegisterAuthorizedStore(vm);
                    if (result)
                        return RedirectToAction("Success", "Account");
                }
                else
                {
                    ViewBag.Address = MvcHtmlString.Create(Binodata.Common.WebApi.Services.AddressServant.Get());
                    ViewBag.CategoryList = ClientStaticServant.GetClientCategoryData();
                    return View(vm);

                }
                return RedirectToAction("Error500", "Error", new { area = "" });
            }
        }

        public JsonResult HasAccount()
        {
            string message = string.Empty;
            string account = Request.Form.GetValues("AccountViewModel.Account")[0];
            if (account != null || !account.Equals(""))
            {
                var result = ManagerServant.HasAccount(account);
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

        public ActionResult Success()
        {
            return View();
        }
        public ActionResult Fail()
        {
            return View();
        }

        public ActionResult RegisterFromCocomen()
        {
            using (ClientServant servant = new ClientServant())
            {
                var cocomenClientId = 1;
                var result = servant.GetClientAccountByClientId(cocomenClientId);
                return RedirectToAction("DeterTerms", "Account", new { id = result.Value });
            }

        }

        public JsonResult GetLatLng(string address) //Longitude  Latitude
        {
            string host = "https://maps.googleapis.com/maps/api/geocode/json";
            string key = WebConfigurationManager.AppSettings["GoogleMapApiKey"];

            GeoInformationService servant = new GeoInformationService(host, key);
            var result = servant.GetLocationInfoByAddress(address);

            return Json(result, JsonRequestBehavior.AllowGet);

        }

        public ActionResult DeterTerms(string id)
        {
            ClientAccountViewModel vm = new ClientAccountViewModel();
            vm.Account = id;
            return View(vm);
        }

    }
}