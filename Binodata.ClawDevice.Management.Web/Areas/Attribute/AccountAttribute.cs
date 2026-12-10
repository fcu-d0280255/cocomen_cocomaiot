using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Security.Principal;

using Binodata.Common.Services;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.ClawDevice.Management.Business;

namespace Binodata.ClawDevice.Management.Web.Areas.Attribute
{
    public class AccountAttribute : ActionFilterAttribute, IAuthenticationFilter
    {
        public void OnAuthentication(AuthenticationContext filterContext)
        {
            UserInfo accountModel = AccountService.Get<UserInfo>(filterContext.HttpContext.ApplicationInstance.Context);
            if (accountModel != null)
                filterContext.Principal = NewPrincipal(accountModel);
            else
                filterContext.Result = new HttpUnauthorizedResult();
        }

        public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        { }

        private IPrincipal NewPrincipal(UserInfo accountModel)
        {
            var newIdentity = new GenericIdentity(accountModel.Account);
            var newRoles = accountModel.Roles;

            return new GenericPrincipal(newIdentity, newRoles);
        }
    }
}