using Cocoma.ClawApp.Business.CoreBusiness.Exceptions;
using Cocoma.ClawApp.WebApi.Models;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Cocoma.ClawApp.WebApi.Attribute
{
    public class CheckCountAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);

            var user = new UserInfoModel(actionContext.Request);
            if (user.Count <= 0)
                throw new CountNotEnoughtException();
        }
    }
}