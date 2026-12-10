using Binodata.Common.Services;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Filters;

namespace Cocoma.ClawApp.ShoppingMall.Web.Attribute
{
    public class MemberAttribute : ActionFilterAttribute, IAuthenticationFilter
    {
        public void OnAuthentication(AuthenticationContext filterContext)
        {
            if (filterContext.Principal != null && filterContext.Principal.Identity.IsAuthenticated)
                return;

#if DEBUG
            LoginView debug_user = AccountService.Get<LoginView>(filterContext.HttpContext.ApplicationInstance.Context);
            if (debug_user == null)
                AccountService.Update(new LoginView()
                {
                    UserId = "0900000000",
                    Token = "1234567890",
                    Name = "worm",
                    CoinDeposit = 99999
                }, filterContext.HttpContext.ApplicationInstance.Context);
#endif

            LoginView user = AccountService.Get<LoginView>(filterContext.HttpContext.ApplicationInstance.Context);
            if (user != null)
                filterContext.Principal = NewPrincipal(user);
            else
                filterContext.Result = new HttpUnauthorizedResult();
        }

        public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        { }

        private IPrincipal NewPrincipal(LoginView user)
        {
            var newIdentity = new GenericIdentity(user.UserId);
            var newRoles = new string[0];

            return new GenericPrincipal(newIdentity, newRoles);
        }
    }
}