using Binodata.IoT.Library.DataResult;
using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class BingoPrizeList : IPrizeList
    {
        public object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone)
        {
            object apiResult = null;

            if (vm.Type == "Bingo")
            {
                PrizeBingoServant servant = new PrizeBingoServant(UserPhone);

                var result = servant.GetBingoResult(vm.Ball);

                apiResult = ApiResultHandler.ConvertApiResult(result);

            }

            return apiResult;
        }
    }
}