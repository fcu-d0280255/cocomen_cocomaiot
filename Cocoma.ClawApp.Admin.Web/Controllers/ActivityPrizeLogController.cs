using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class ActivityPrizeLogController : Controller
    {
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ActivityPrizeServant servant = new ActivityPrizeServant(userInfo))
            {
                var vm = servant.LogList();

                var value = vm.Value;

                return View(value);
            }
        }
    }
}