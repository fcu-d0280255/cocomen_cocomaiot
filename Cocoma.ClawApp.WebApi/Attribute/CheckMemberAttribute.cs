using Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness;
using Cocoma.ClawApp.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Cocoma.ClawApp.WebApi.Attribute
{
    public class CheckMemberAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);

            var user = new UserInfoModel(actionContext.Request);
            try
            {
                ProfileServant servant = new ProfileServant();
                var vm = servant.Get(user.Phone,"iOS");
                actionContext.Request.Properties.Add(new KeyValuePair<string, object>("count", vm.TotalDeposit));
            }
            catch (InvalidOperationException)
            {
                throw new MemberAccessException();
            }
        }
    }
}