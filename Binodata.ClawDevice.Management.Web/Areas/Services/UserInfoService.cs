//#define FakeUser

using Binodata.ClawDevice.Management.Business;
using Binodata.ClawDevice.Management.Business.Cache.Identity;
using Binodata.ClawDevice.Management.Business.CoreBusiness.ManagersBusiness.Models;
using Binodata.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Binodata.ClawDevice.Management.Web.Areas.Services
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