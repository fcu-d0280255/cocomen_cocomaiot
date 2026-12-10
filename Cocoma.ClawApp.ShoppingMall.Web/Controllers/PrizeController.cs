using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.Mall;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.Mvc;
using System.Linq;
using System;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page.Management;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Cocoma.ClawApp.ShoppingMall.Web.Controllers
{
    public class PrizeController : AuthenticatedController
    {
        private static readonly string DIC_VIEW_DATA = "MALL_VIEW_DATA";

        // GET: /<controller>/
        public ActionResult Index()
        {
            return View();
        }

        //[HttpGet]
        //public ActionResult Exchange(string prizeId)
        //{
        //    using (PrizeServant servant = new PrizeServant())
        //    {
        //        bool is_valid = true;
        //        Optional<MallPrize> result;
        //        PrizeExchangeView vm;

        //        if (TempData[DIC_VIEW_DATA] != null)
        //        {
        //            ViewData = (ViewDataDictionary)TempData[DIC_VIEW_DATA];
        //        }

        //        result = servant.DetailBy(prizeId, is_valid);
        //        if (result)
        //        {
        //            vm = new PrizeExchangeView();
        //            vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value);

        //            return View(vm);
        //        }
        //        return RedirectToAction("Error500", "Error");
        //    }
        //}

        [HttpPost]
        public ActionResult Exchange(PrizeExchangeRequest request)
        {
            Optional<PrizeExchangeResponse> result;
            Business.Models.Member member;
            MallPrizeOrderRecord record;

            using (PrizeServant servant = new PrizeServant())
            {
                result = servant.Exchange(request, this.MemberInfo);
                if (result)
                {
                    member = result.Value.Member;
                    record = result.Value.Record;

                    this.UpdateUserInfo(member);
                    if (record.ReceivingWay == ReceivingWayEnum.SelfPickUp)
                        return RedirectToAction("SelfPickUp", "PrizeExchange", new { recordId = record.Id });
                    else if (record.ReceivingWay == ReceivingWayEnum.Shipping)
                        return RedirectToAction("ShippingRead", "PrizeExchange", new { recordId = record.Id });
                    else
                        return RedirectToAction("ReceivingWay", "PrizeExchange", new { recordId = record.Id });
                }
                else
                {
                    if (result.IsExceptionError)
                        return RedirectToAction("Error500", "Error");
                    else
                    {
                        TempData[DIC_VIEW_DATA] = ViewData;

                        return RedirectToAction("List");
                    }
                }
            }
        }

        [HttpGet]
        public ActionResult Detail(string id)
        {
            using (PrizeServant servant = new PrizeServant())
            {
                ViewModels.Page.PrizeDetailView vm;
                bool is_valid;
                Optional<MallPrize> result;

                is_valid = true;
                result = servant.DetailBy(id, is_valid);
                if (result)
                {
                    vm = new ViewModels.Page.PrizeDetailView();
                    vm.Prize = AutoMapperInstance.ConvertModel<MallPrize, PrizeDetail>(result.Value);

                    return View(vm);
                }
                return RedirectToAction("Error500", "Error");
            }
        }

        [HttpGet]
        public ActionResult List()
        {
            PrizeListView vm;
            bool is_valid = true;
            using (CatalogServant catalog_servant = new CatalogServant())
            {
                vm = new PrizeListView();
                var catalog_result = catalog_servant.ListTopLayer();
                if (catalog_result)
                {
                    vm.Catalogs = catalog_result.Value;
                }
                using (PrizeServant prize_servant = new PrizeServant())
                {
                    is_valid = true;

                    var prize_result = prize_servant.ListByNoCatalog(is_valid);

                    vm.Prizes = AutoMapperInstance.ConvertListModel<MallPrize, PrizeList>(prize_result.Value);

                    foreach (var prize in vm.Prizes)
                    {
                        prize.Photos = PhotoServant.ListBy(prize.Id, false);
                    }

                    return View(vm);
                }
            }
        }

        [HttpGet]
        public ActionResult Catalog(string CatalogId)
        {
            PrizeListView vm;
            bool is_valid;

            vm = new PrizeListView();
            using (CatalogServant catalog_servant = new CatalogServant())
            using (PrizeServant prize_servant = new PrizeServant())
            {
                var catalog_result = catalog_servant.GetBy(CatalogId);
                if (catalog_result)
                {
                    vm.QueryingCatalog = catalog_result.Value;
                }
                var subcatalog_result = catalog_servant.ListBy(CatalogId);
                if (subcatalog_result)
                {
                    vm.Catalogs = subcatalog_result.Value;
                }
                is_valid = true;
                var prize_result = prize_servant.ListBy(is_valid, CatalogId);
                if (prize_result)
                {
                    vm.Prizes = AutoMapperInstance.ConvertListModel<MallPrize, PrizeList>(prize_result.Value);
                    foreach (var prize in vm.Prizes)
                    {
                        prize.Photos = PhotoServant.ListBy(prize.Id, false);
                    }
                }
                    

                return View("List", vm);
            }
        }
    }
}
