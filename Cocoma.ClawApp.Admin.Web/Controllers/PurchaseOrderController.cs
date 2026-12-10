using Binodata.ClawApp.Attribute;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Admin.Web.Attribute;
using Cocoma.ClawApp.Admin.Web.Services;
using Cocoma.ClawApp.Business.CoreBusiness.APPVersionBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.NewsBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels;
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
    [CocomaAuthorize(Roles = "特約商,管理者,TypeC")]
    public class PurchaseOrderController : Controller
    {
        /// <summary>
        /// 購買訂單查詢
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var userInfo = UserInfoService.Get(HttpContext);

            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;

                var result = servant.List(userInfo.ClientId);
                var value = result.Value;

                return View(value);
            }
        }

        /// <summary>
        /// 即時交易結果
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public ActionResult CreditResult(SpGatewayResponse response)
        {
            SpGatewayService service = new SpGatewayService();
            bool success = service.Validate(response);
            if (success)
            {
                TradeInfoResponse tradInfoModel = service.GetResponseModel<TradeInfoResponse>(response.TradeInfo);
                using (OrderServant OrderService = new OrderServant())
                {
                    var result = OrderService.UpdateOrderByResult(tradInfoModel);
                    return View(result.Value);
                }
            }
            return View(); //TODO: MICHELLE 01/17 fail validate
            //  return RedirectToAction("Error500", "Error");
        }

        /// <summary>
        /// 非即時交易結果
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult OrderResult(SpGatewayResponse response)
        {
            SpGatewayService service = new SpGatewayService();
            bool success = service.Validate(response);
            if (success)
            {
                TradeInfoResponse tradInfoModel = service.GetResponseModel<TradeInfoResponse>(response.TradeInfo);
                using (OrderServant OrderService = new OrderServant())
                {
                    var result = OrderService.UpdateOrderByVACC(tradInfoModel);
                    return View(result.Value);
                }
            }
            return View(); //TODO: MICHELLE 01/17 fail validate
            //  return RedirectToAction("Error500", "Error");
        }

        [HttpGet]
        public ActionResult Detail(string id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;
                var result = servant.Detail(id);
                return View(result.Value);
            }
        }

        [HttpGet]
        public ActionResult CreateInvoice(string id)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                ViewBag.UserLayer = userInfo.Layer;
                var result = servant.CreateInvoice(id);
                return View(result.Value);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateInvoice(PurchaseOrderInvoiceViewModel vm)
        {
            var userInfo = UserInfoService.Get(HttpContext);
            using (OrderServant servant = new OrderServant(userInfo))
            {
                var result = servant.CreateInvoice(vm);
                return RedirectToAction("Index");
            }
        }
    }
}