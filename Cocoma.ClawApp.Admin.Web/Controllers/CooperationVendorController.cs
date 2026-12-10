using System;
using System.Web.Mvc;
using Binodata.Common.WebApi.Services;
using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Business.CoreBusiness.CooperationSiteBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CooperationVendorBusiness.ViewModels;
using Cocoma.ClawApp.Admin.Web.Attribute;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [ExceptionHandle]
    [CocomaAuthorize(Roles = "管理者")]
    public class CooperationVendorController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View( CooperationVendorServant.Index() );
        }

        [HttpGet]
        public ActionResult Details(Guid guid)
        {
            return View( CooperationVendorServant.Details(guid) );
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(CreateViewModel vm)
        {
            CooperationVendorServant.Create(vm);
            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public ActionResult Update(Guid guid)
        {
            ViewBag.Address = MvcHtmlString.Create(AddressServant.Get());
            return View( CooperationVendorServant.Edit(guid) );
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Update(Guid LocationGUID, UpdateViewModel vm)
        {
            CooperationVendorServant.Update(LocationGUID, vm);
            return RedirectToAction("Index");
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Delete(Guid guid)
        {
            CooperationVendorServant.Delete(guid);
            return RedirectToAction("Index");
        }
    }
}