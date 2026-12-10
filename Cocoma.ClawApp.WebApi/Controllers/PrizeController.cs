using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using Cocoma.ClawApp.WebApi.Services.PrizeServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class PrizeController : ApiController
    {
        [ActionName("ListPrize")]
        [Token]
        [HttpPost]
        [APPVersion]
        public IHttpActionResult ListPrize([FromBody]ListPrizeApiViewModel value)
        {
            var user = new UserInfoModel(Request);

            var reuslt = VerfiyPrizeListType(value, user.Phone);

            return Ok(reuslt);
        }


        private object VerfiyPrizeListType(ListPrizeApiViewModel vm, string userPhone)
        {
            var apiResult = PrizeListFactory.GetPrizeListByType(vm, userPhone);

            return apiResult;
        }


        [ActionName("ListPrizeCoin")]
        [HttpPost]
        public IHttpActionResult ListPrizeCoin()
        {

            CoinServant servant = new CoinServant();

            Optional<List<CoinExchangeListViewModel>> result = servant.GetPrizeResult();

            ApiResult<List<CoinExchangeListViewModel>> apiResult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiResult);

        }
    }
}
