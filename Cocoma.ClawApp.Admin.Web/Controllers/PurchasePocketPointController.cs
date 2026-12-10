using Binodata.ClawApp.Attribute;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ProductBusiness;
using Cocoma.ClawApp.Business.SpGateway;
using Cocoma.ClawApp.Business.SpGateway.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.Admin.Web.Controllers
{
    [Account]
    [CocomaAuthorize(Roles = "特約商")]
    public class PurchasePocketPointController : Controller
    {

        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (ProductServant servant = new ProductServant(userInfo))
            {
                var vm = servant.ProductList();

                var value = vm.Value;

                return View(value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Purchase(string id)
        {
            using (OrderServant service = new OrderServant(UserInfoService.Get(HttpContext)))
            {
                var result = service.CreateOrder(id);
                if (result)
                {
                    ViewBag.UserLayer = UserInfoService.Get(HttpContext).Layer;
                    return View(result.Value);
                }
                else
                {
                    return RedirectToAction("Error500", "Error");
                }
            }
        }

    }
}