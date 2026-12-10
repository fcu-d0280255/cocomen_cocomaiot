using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    public class PoliciesController : Controller
    {
        /// <summary>
        /// 使用者條款
        /// </summary>
        /// <returns></returns>
        public ActionResult UserTerms()
        {
            return View();
        }

        /// <summary>
        /// 遊戲說明
        /// </summary>
        /// <returns></returns>
        public ActionResult GameInstructions()
        {
            return View();
        }


        /// <summary>
        /// 經銷商合約
        /// </summary>
        /// <returns></returns>
        public ActionResult DealerContract()
        {
            return View();
        }


        /// <summary>
        /// 特約商合約
        /// </summary>
        /// <returns></returns>
        public ActionResult AppointedStoreContract()
        {
            return View();
        }
    }
}