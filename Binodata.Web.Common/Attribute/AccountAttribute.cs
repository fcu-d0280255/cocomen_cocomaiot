using System.Web.Mvc;
using System.Web.Mvc.Filters;
using System.Security.Principal;



namespace Binodata.MetaTech.Common.Attribute
{
    public class SimulateAccountAttribute : ActionFilterAttribute, IAuthenticationFilter
    {
        public string Account { get; set; }
        public string[] Roles { get; set; }

        public void OnAuthentication(AuthenticationContext filterContext)
        {
            var newIdentity = new GenericIdentity(Account == null ? "nobody" : Account);
            var newRoles = (Roles == null ? new string[] {"nobody" } : Roles);

            filterContext.Principal = new GenericPrincipal(newIdentity, newRoles);
        }

        public void OnAuthenticationChallenge(AuthenticationChallengeContext filterContext)
        { }
    }

    public class ChildActionAuthorize : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (IsRoleError(filterContext))
                filterContext.Result = new ContentResult { Content = "" };
            else
                base.HandleUnauthorizedRequest(filterContext);
        }

        private static bool IsRoleError(AuthorizationContext filterContext)
        {
            return filterContext.HttpContext.User.Identity.IsAuthenticated;
        }

        private static bool IsAnonymous(AuthorizationContext filterContext)
        {
            return !filterContext.HttpContext.User.Identity.IsAuthenticated;
        }
    }
}