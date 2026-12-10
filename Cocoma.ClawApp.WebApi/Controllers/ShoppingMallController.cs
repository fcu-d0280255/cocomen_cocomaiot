using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Page;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall.Prize;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels;
using Cocoma.ClawApp.ShoppingMall.Web.ViewModels.Prize;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Prize;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.Catalog;
using Cocoma.ClawApp.Business.CoreBusiness.PhotoBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Cocoma.ClawApp.Business.CoreBusiness.Mall.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.HelperBusiness;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class ShoppingMallController : ApiController
    {
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult PrizeList(MallPrizeListRequestViewModel request)
        {
            MallPrizeListViewModel vm;
            bool is_valid = true;
            using (CatalogServant catalog_servant = new CatalogServant())
            {
                vm = new MallPrizeListViewModel();
                var catalog_result = catalog_servant.ListTopLayer();
                if (catalog_result)
                {
                    vm.CatalogList = catalog_result.Value;
                }
                using (PrizeServant prize_servant = new PrizeServant())
                {
                    is_valid = true;

                    Optional<List<Business.Models.Mall.MallPrize>> prize_result = new Optional<List<Business.Models.Mall.MallPrize>>();

                    if (request.CatalogId != "0" && request.CatalogId != null)
                    {
                        prize_result = prize_servant.ListBy(is_valid, request.CatalogId);
                        vm.CatalogId = request.CatalogId;
                        vm.CatalogName = catalog_result.Value.FirstOrDefault(x => x.Id == request.CatalogId).Name;
                    }
                    else if(request.SearchSign != "" && request.SearchSign != null) 
                    {
                        prize_result = prize_servant.ListBySearch(is_valid, request.SearchSign);
                    }
                    else
                    {
                        prize_result = prize_servant.ListByAllCatalog(is_valid);
                    }
                    
                    vm.PrizeList = AutoMapperInstance.ConvertListModel<Business.Models.Mall.MallPrize, Business.CoreBusiness.Mall.ViewModels.MallPrize>(prize_result.Value);

                    foreach (var prize in vm.PrizeList)
                    {
                        prize.Photos = PhotoServant.ListBy(prize.Id, false);
                    }
                    
                    return Json(Api.OK(prize_servant.ListPrizeSetPage(vm,request.PageSize,request.CurrentPage)));
                }
            }
        }

        [Token]
        [ApiException]
        [HttpGet]
        public IHttpActionResult PrizeDetail(string PrizeId)
        {
            using (PrizeServant servant = new PrizeServant())
            {
                MallPrizeDetailViewModel vm;
                bool is_valid;
                Optional<Business.Models.Mall.MallPrize> result;

                is_valid = true;
                result = servant.DetailBy(PrizeId, is_valid);
                vm = new MallPrizeDetailViewModel();
                vm = AutoMapperInstance.ConvertModel<Business.Models.Mall.MallPrize, MallPrizeDetailViewModel>(result.Value);
                return Json(Api.OK(vm));
            }
        }

        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult PrizeExchange(MallPrizeExchangeRequestViewModel request)
        {
            var user = new UserInfoModel(Request);
            using (PrizeServant servant = new PrizeServant())
            {
                var result = servant.Exchange(request, user.Phone);
                return Json(Api.OK(result));
            }
        }
        
    }
}