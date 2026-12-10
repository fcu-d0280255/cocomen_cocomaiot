using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class LotteryPrizeList : IPrizeList
    {
        public object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone)
        {
            object apiResult = null;

            if (vm.Type == "Lottery")
            {
                LotteryServant servant = new LotteryServant();

                var result = servant.GetLotteryPrizeList(UserPhone);

                apiResult = ApiResultHandler.ConvertApiResult(result);
            }

            return apiResult;
        }
    }
}