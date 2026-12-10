using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    public class PageSwitchController : Controller
    {
        /// <summary>
        /// 帶著ClientGuid導入判斷頁面
        /// 如已安裝APP，將會自動開啟APP中的取得次數的畫面
        /// 如未安裝APP，將會自動開啟商店下載頁
        /// </summary>
        /// <param name="clientGuid"></param>
        /// <returns></returns>
        public ActionResult Index(string guid)
        {
            ViewBag.ClientGuid = guid;
            return View();
        }

        public ActionResult Exchange(string guid)
        {
            ViewBag.PrizeGuid = guid;
            return View();
        }
    }
}