using Binodata.Common.Services;
using Binodata.MetaTech.Common.Services;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.User;
using Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.Business.ViewModels;
using Cocoma.ClawApp.Business.ViewModels.Mall.User;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            return View();
        }

#if DEBUG || ALPHA_TEST
        [HttpGet]
        public ActionResult Login()
        {
            return this.Login(null);
        }
#else
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
#endif

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Login(TokenLoginRequest request)
        {
#if DEBUG
            if (request == null)
            {
                request = new TokenLoginRequest();
            }
            if (string.IsNullOrEmpty(request.Phone) || string.IsNullOrEmpty(request.Token))
            {
                request.Phone = "0912088971";
                request.Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJiaW5vZGF0YS5jb20iLCJhdWQiOiJjb2NvbWEiLCJzdWIiOiJjb2NvbWFfdXNlciIsImlhdCI6MTUxNDQ0MDA4Ni4xNjQ1ODU4LCJleHAiOjE1MTQ1MjY0ODYuMTY0NTg1OCwiZHRvIjoiTGxwWU50ZmNoVklJZVNvcm9ZM3Rnb2lTd3ZMZlR5QkdnMTJiTGlOUEUxYVd0bXNxRjZ3ci9MR0lYQVJGNjBHdmZpcUoxV1NJZnh3NVVNc3grKzg4aStUZFZQQkxKVFluUHk5NUpYSG9TR29URnZhMWQ4WC9rMkFuNmg4UXZMWVZMZmM3SDJxQjhMc0JKNU0rbDZIczZvYkJJRnNaeHlBMU80OFhZcHFPL0xLTlBTUW0xWlgxN2VhaEJrVmlGS1pHIn0.m9vTr1EqijG8SoN083i68TnA8CmxBgmguug2VtD6GaU";
            }
#endif

            using (Business.CoreBusiness.Mall.User.MemberServant servant = new Business.CoreBusiness.Mall.User.MemberServant())
            {
                var result = servant.TokenLogin(request);
                if (result)
                {
                    LoginView user_info;
                    Business.Models.Member member;

                    member = result.Value;
                    user_info = AutoMapperInstance.ConvertModel<Business.Models.Member, LoginView>(member);
                    user_info.Token = request.Token;
                    user_info.Os = request.Os;
                    AccountService.Update(user_info, HttpContext.ApplicationInstance.Context);

                    return RedirectToAction("Index");
                }

                return RedirectToAction("Error500", "Error");
            }
        }

        public ActionResult LogOut()
        {
            AccountService.Delete(HttpContext.ApplicationInstance.Context);
            return RedirectToAction("Index", "Home");
        }
    }
}