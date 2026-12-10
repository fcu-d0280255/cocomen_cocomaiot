using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Cocoma.ClawApp.Business;
using Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness;

namespace Cocoma.ClawApp.Admin.Web.Services.AccountPage
{
    public class ClientHomePageDirect : IPageDirect
    {
        public Tuple<string, string> GetDirectHomePage(UserInfo userInfo, Tuple<string, string> homePage)
        {
            if (userInfo.Roles.Any(role => role == "經銷商"))
            {
                ClientServant servant = new ClientServant();

                if (!(servant.CheckStoreLogin(userInfo.Account).Value))
                {
                    homePage = new Tuple<string, string>("Fail", "Account");
                }
            }
            return homePage;
        }
    }
}