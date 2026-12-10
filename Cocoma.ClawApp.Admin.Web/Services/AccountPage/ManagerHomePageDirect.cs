using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Cocoma.ClawApp.Business;

namespace Cocoma.ClawApp.Admin.Web.Services.AccountPage
{
    public class ManagerHomePageDirect : IPageDirect
    {
        public Tuple<string, string> GetDirectHomePage(UserInfo userInfo, Tuple<string, string> homePage)
        {
            if (userInfo.Roles.Any(role => role == "管理者"))
            {
                homePage = new Tuple<string, string>("Index", "Home");
            }

            return homePage;
        }
    }
}