using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    [RoutePrefix("Prize")]
    [Route("Exchange/{action}")]
    public class PrizeExchangeController : AuthenticatedController
    {
        // GET: PrizeExchange
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult SelfPickUp(string recordId)
        {
            Optional<MallPrizeOrderRecord> result;
            PrizeSelfPickUpView vm;

            using (PrizeExchangeServant servant = new PrizeExchangeServant())
            {
                result = servant.DetailBy(recordId, this.MemberInfo);
                if (result)
                {
                    vm = new PrizeSelfPickUpView();
                    vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>((MallPrize)result.Value.Prize);
                    vm.Record = AutoMapperInstance.ConvertModel<MallPrizeOrderRecord, PrizeOrderRecordList>(result.Value);

                    return View("~/Views/Prize/Exchange/SelfPickUp.cshtml", vm);
                }

                return RedirectToAction("Error500", "Error");
            }
        }

        //[HttpPost]
        //public ActionResult SelfPickUp(PrizeSelfPickUpRequest request)
        //{
        //    Optional<MallPrizeOrderRecord> result;
        //    PrizeSelfPickUpView vm;

        //    using (PrizeExchangeServant servant = new PrizeExchangeServant())
        //    {
        //        result = servant.SelfPickUp(request, this.MemberInfo);
        //        if (result)
        //        {
        //            vm = new PrizeSelfPickUpView();
        //            vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>((MallPrize)result.Value.Prize);
        //            vm.Record = AutoMapperInstance.ConvertModel<MallPrizeOrderRecord, PrizeOrderRecordList>(result.Value);
                    
        //            return View("~/Views/Prize/Exchange/SelfPickUp.cshtml", vm);
        //        }

        //        return RedirectToAction("Error500", "Error");
        //    }
        //}

        
        [HttpGet]
        public ActionResult ShippingRead(string recordId)
        {
            return this.Shipping(recordId, EditorMode.ReadOnly);
        }

        //[Route("Exchange/Shipping/Edit")]
        //[HttpGet]
        //public ActionResult ShippingEdit(string recordId)
        //{
        //    return this.Shipping(recordId, EditorMode.Edit);
        //}

        private ActionResult Shipping(string recordId, EditorMode mode)
        {
            Optional<MallPrizeOrderRecord> result;
            PrizeShippingView vm;

            using (PrizeExchangeServant servant = new PrizeExchangeServant())
            {
                result = servant.DetailBy(recordId, this.MemberInfo);
                if (result)
                {
                    vm = new PrizeShippingView();
                    vm.Mode = mode;
                    vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>((MallPrize)result.Value.Prize);
                    vm.Record = AutoMapperInstance.ConvertModel<MallPrizeOrderRecord, PrizeOrderRecordDetail>(result.Value);

                    return View("~/Views/Prize/Exchange/Shipping.cshtml", vm);
                }

                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpPost]
        public ActionResult Shipping(PrizeShippingRequest request)
        {
            Optional<MallPrizeOrderRecord> result;

            using (PrizeExchangeServant servant = new PrizeExchangeServant())
            {
                result = servant.Shipping(request, this.MemberInfo);
                if (result)
                {
                    return RedirectToAction("ShippingRead", "PrizeExchange", new { recordId = result.Value.Id });
                }

                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpGet]
        public ActionResult List()
        {
            using (PrizeExchangeServant servant = new PrizeExchangeServant())
            {
                PrizeOrderRecordListView vm;
                Optional<List<MallPrizeOrderRecord>> result;

                result = servant.ListActiveBy(this.MemberInfo);
                if (result)
                {
                    vm = new PrizeOrderRecordListView();
                    vm.Records = AutoMapperInstance.ConvertListModel<MallPrizeOrderRecord, PrizeOrderRecordList>(result.Value);

                    return View("~/Views/Prize/Exchange/List.cshtml", vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        public ActionResult History()
        {
            using (PrizeExchangeServant servant = new PrizeExchangeServant())
            {
                PrizeOrderRecordHistoryView vm;
                Optional<List<MallPrizeOrderRecord>> result;

                result = servant.ListHistoryBy(this.MemberInfo);
                if (result)
                {
                    vm = new PrizeOrderRecordHistoryView();
                    vm.Records = AutoMapperInstance.ConvertListModel<MallPrizeOrderRecord, PrizeOrderRecordList>(result.Value);

                    return View("~/Views/Prize/Exchange/History.cshtml", vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }
    }
}