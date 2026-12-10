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
    /// 使用者購買紀錄
    /// </summary>
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class MascotProductLogByUserController : Controller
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
    }
}