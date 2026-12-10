using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Cocoma.ClawApp.Business;

namespace Cocoma.ClawApp.Admin.Web.Services.AccountPage
{
    public class TypeCHomePageDirect : IPageDirect
    {
        public Tuple<string, string> GetDirectHomePage(UserInfo userInfo, Tuple<string, string> homePage)
        {
            if (userInfo.Roles.Any(role => role == "TypeC"))
            {
                homePage = new Tuple<string, string>("Index", "SharedRewardReport");
            }
            return homePage;
        }
    }
}