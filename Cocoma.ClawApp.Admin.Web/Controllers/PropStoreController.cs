using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    /// <summary>
    /// 商城道具項目管理
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PropStoreController : Controller
    {
        /// <summary>
        /// 列表頁
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            return View();
        }

        /// <summary>
        /// 內容頁
        /// </summary>
        /// <returns></returns>
        public ActionResult Detail()
        {
            var userInfo = UserInfoService.Get(HttpContext);
            return View();
        }
    }
}