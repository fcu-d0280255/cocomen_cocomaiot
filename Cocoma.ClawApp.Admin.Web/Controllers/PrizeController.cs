using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者,TypeD")]
    public class PrizeController : Controller
    {
        public ActionResult Index()
        {
            using (PrizeCommonServant servant = new PrizeCommonServant())
            {
                var vm = servant.ManageIndex();
                return View(vm.Value);
            }
        }
        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            using(PrizeCommonServant servant = new PrizeCommonServant())
            {
                var vm = servant.ManageEdit(guid);
                return View(vm.Value);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(ManageUpdateRequestViewModel vm)
        {
            using(PrizeCommonServant servant = new PrizeCommonServant())
            {
                servant.ManageUpdate(vm);
                return RedirectToAction("Index");
            }
        }
    }
}