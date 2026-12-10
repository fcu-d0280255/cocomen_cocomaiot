using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels;
using Cocoma.ClawApp.WebApi.Attribute;
using Cocoma.ClawApp.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Cocoma.ClawApp.WebApi.Controllers
{
    public class ExchangeLotteryRecordController : ApiController
    {
        [ActionName("Create")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult Create([FromBody]LotteryExchangeRecordViewModel vm)
        {
            var user = new UserInfoModel(Request);

            LotteryServant servant = new LotteryServant();
            Optional<ExchangeLotteryRespViewModel> result = servant.CreateExchangeRecord(vm, user.Phone);
            ApiResult<ExchangeLotteryRespViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

            return Json(apiResult);
        }
    }
}
