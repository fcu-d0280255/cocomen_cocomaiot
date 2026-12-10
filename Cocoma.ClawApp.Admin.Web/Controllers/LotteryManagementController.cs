using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeA,TypeD")]
    public class LotteryManagementController : Controller
    {
        // GET: Lottery
        public ActionResult Index()
        {
            using (LotteryServant servant = new LotteryServant())
            {
                var vm = servant.List();

                var value = vm.Value;

                return View(value);
            }
        }

        public ActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LotteryManagementCreateViewModel vm)
        {
            using (LotteryServant servant = new LotteryServant())
            {
                bool BallNumIsDup = servant.LotteryNumDuplicate(vm).Value;

                if (BallNumIsDup)
                {
                    ModelState.AddModelError("LotteryNumDuplicate", "樂透號碼輸入重複");
                }

                if (ModelState.IsValid)
                {
                    Optional<string> result = servant.Create(vm);

                    if (result)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Error500", "Error");
                }

                return View(vm);
            }
        }
    }
}