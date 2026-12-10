using System.Web.Mvc;
using System.Web.Routing;

namespace Cocoma.ClawApp.Admin.Web.Attribute
{
    public class CocomaAuthorize : AuthorizeAttribute
    {
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(new
              RouteValueDictionary(new { controller = "Account", action="Login" }));
        }
    }
}