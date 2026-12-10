using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.FourStarManagementBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class FourStarPrizeList : IPrizeList
    {
        public object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone)
        {
            object apiResult = null;

            if (vm.Type == "FourStar")
            {
                FourStarManagementServant servant = new FourStarManagementServant();

                var result = servant.GetFourStarResult(UserPhone, vm.Ball);

                apiResult = ApiResultHandler.ConvertApiResult(result);
            }

            return apiResult;
        }
    }
}