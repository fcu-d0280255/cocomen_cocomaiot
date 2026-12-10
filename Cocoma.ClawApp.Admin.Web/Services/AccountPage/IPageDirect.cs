using Cocoma.ClawApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Admin.Web.Services.AccountPage
{
    public interface IPageDirect
    {
        Tuple<string, string> GetDirectHomePage(UserInfo userInfo, Tuple<string, string> homePage);
    }
}
