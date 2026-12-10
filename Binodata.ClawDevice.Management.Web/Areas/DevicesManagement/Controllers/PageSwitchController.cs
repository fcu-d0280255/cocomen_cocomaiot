using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Binodata.ClawDevice.Management.Web.Areas.DevicesManagement.Controllers
{
    public class PageSwitchController : Controller
    {
        /// <summary>
        /// 帶著DeviceGuid導入判斷頁面
        /// 如已安裝APP，將會自動開啟APP中的啟動遊戲畫面
        /// 如未安裝APP，將會自動開啟商店下載頁
        /// </summary>
        /// <param name="deviceAddress"></param>
        /// <returns></returns>
        public ActionResult Index(string deviceAddress)
        {
            ViewBag.DeviceAddress = deviceAddress;
            return View();
        }
        
    }
}