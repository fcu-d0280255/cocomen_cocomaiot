using Cocoma.ClawApp.Business.CoreBusiness.PrizeBusiness.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cocoma.ClawApp.WebApi.Services.PrizeServices
{
    public class PrizeListFactory
    {
        private static List<IPrizeList> PrizeItems = new List<IPrizeList>();
        private static void InitPrizeResult()
        {
            if (PrizeItems.Count == 0)
            {
                lock (PrizeItems)
                {
                    PrizeItems.Add(new BingoPrizeList());
                    PrizeItems.Add(new SingleBallPrizeList());
                    PrizeItems.Add(new CoinPrizeList());
                    PrizeItems.Add(new FourStarPrizeList());
                    PrizeItems.Add(new LotteryPrizeList());
                }
            }
        }

        public static object GetPrizeListByType(ListPrizeApiViewModel vm, string UserPhone)
        {
            InitPrizeResult();
            object result = null;

            foreach (IPrizeList item in PrizeItems)
            {
                result = item.GetPrizeList(vm, UserPhone);

                if (result != null)
                {
                    return result;
                }
            }

            return result;
        }
    }
}