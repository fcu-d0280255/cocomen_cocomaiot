using System.Web.Mvc;

using Binodata.ClawDevice.Management.Web.ViewModel.Account;
using Binodata.MetaTech.Common.Services;
using Binodata.Web.Common.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagerBusiness;
using Binodata.Common.Services;
using Binodata.ClawDevice.Management.Business;

namespace Binodata.ClawDevice.Management.Web.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult LogIn(string ReturnUrl)
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult LogIn(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = AuthenticationService.Login(model.Account, model.Password);
                if (result)
                {
                    UpdateUserInfo(result.Value);
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("Error", "帳號或密碼錯誤");
            }
            return View(model);
        }

        public ActionResult LogOut()
        {
            AccountService.Delete(HttpContext.ApplicationInstance.Context);
            return RedirectToAction("Index", "Home");
        }

        private void UpdateUserInfo(LoginResult loginResult)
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
            AccountService.Update(model, HttpContext.ApplicationInstance.Context);
        }
    }
}







