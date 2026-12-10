using Cocoma.ClawApp.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.Admin.Web.Services.AccountPage
{
    public class PageDirectService
    {

        private static List<IPageDirect> directItems = new List<IPageDirect>();

        private static void InitHomePageDirect()
        {
            if (directItems.Count == 0) {
                lock (directItems) {
                    directItems.Add(new ManagerHomePageDirect());
                    directItems.Add(new SAHomePageDirect());
                    directItems.Add(new StoreHomePageDirect());
                    directItems.Add(new TypeAHomePageDirect());
                    directItems.Add(new TypeBHomePageDirect());
                    directItems.Add(new TypeCHomePageDirect());
                    directItems.Add(new TypeDHomePageDirect());
                    directItems.Add(new ClientHomePageDirect());
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public static Tuple<string, string> GetDirectPageByRole(UserInfo userInfo)
        {
            InitHomePageDirect();
            Tuple<string, string> homePage = new Tuple<string, string>("Index", "Home");

            foreach (IPageDirect item in directItems)
            {
                homePage = item.GetDirectHomePage(userInfo, homePage);
            }

            return homePage;
        }
    }
}