//#define FakeUser

using Binodata.Common.Services;
using Cocoma.ClawApp.Business;
using Cocoma.ClawApp.Business.Cache.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.Services
{
    public class UserInfoService
    {
        public static UserInfo Get(HttpContextBase httpContext)
        {

            //暫時正式用
            UserInfo model = AccountService.Get<UserInfo>(httpContext.ApplicationInstance.Context);
            return new UserCookieAccessor(model).Get();
        }
    }
}