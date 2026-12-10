using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Security.Principal;
using Binodata.Common.Services;
using Cocoma.ClawApp.Admin.Web.Models;
using Cocoma.ClawApp.Business.CoreBusiness.ManagerBusiness.Models;

namespace Binodata.ClawApp.Attribute
{
    public class AccountAttribute : ActionFilterAttribute, IAuthenticationFilter
    {
        public void OnAuthentication(AuthenticationContext filterContext)
        {
            AccountModel accountModel = AccountService.Get<AccountModel>(filterContext.HttpContext.ApplicationInstance.Context);
            if (accountModel != null)
                filterContext.Principal = NewPrincipal(accountModel);
        }

        public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        { }

        private IPrincipal NewPrincipal(AccountModel accountModel)
        {
            var newIdentity = new GenericIdentity(accountModel.Account);
            var newRoles = accountModel.Roles;

            return new GenericPrincipal(newIdentity, newRoles);
        }
    }
}