using Binodata.IoT.Library.Utility;
using Cocoma.ClawApp.Business.CoreBusiness.CoinBusiness;
using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;


namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class CoinPrizeList : IPrizeList
    {
        public object GetPrizeList(ListPrizeApiViewModel vm, string UserPhone)
        {
            object apiResult = null;

            if (vm.Type == "Coin")
            {
                CoinServant servant = new CoinServant();

                var result = servant.GetPrizeResult();

                apiResult = ApiResultHandler.ConvertApiResult(result);
            }

            return apiResult;
        }
    }
}