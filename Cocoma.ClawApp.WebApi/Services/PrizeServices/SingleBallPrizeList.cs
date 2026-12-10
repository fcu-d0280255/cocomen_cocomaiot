using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class SingleBallPrizeList : IPrizeList
    {
        public object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone)
        {
            object apiResult = null;

            if (vm.Type == "SingleBall")
            {
                PrizeSingleBallServant servant = new PrizeSingleBallServant(UserPhone);

                var result = servant.GetPrizeResult();

                apiResult = ApiResultHandler.ConvertApiResult(result);

            }
            return apiResult;
        }
    }
}