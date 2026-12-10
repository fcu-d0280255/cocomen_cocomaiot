using Binodata.IoT.Library.Utility;
using Binodata.IoT.Library.DataResult;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.ActivityPrizeBusiness.ViewModels;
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
    public class ActivityPrizeController : ApiController
    {
        [ActionName("ExchangeActivityPrize")]
        [Token]
        [ApiException]
        [HttpPost]
        public IHttpActionResult ExchangeActivityPrize([FromBody]ActivityPrizeApiViewModel value)
        {
            var user = new UserInfoModel(Request);

            ActivityPrizeServant servant = new ActivityPrizeServant(user.Phone);

            Optional<BasicPrizeViewModel> result = servant.ExchangeActivityPrize(value.GUID);

            ApiResult<BasicPrizeViewModel> apiResult = ApiResultHandler.ConvertApiResult(result);

            return Ok(apiResult);
        }
    }
}
