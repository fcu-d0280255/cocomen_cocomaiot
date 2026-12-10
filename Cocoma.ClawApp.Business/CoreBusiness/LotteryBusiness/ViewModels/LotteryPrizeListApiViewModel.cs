using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels
{
    public class LotteryPrizeListApiViewModel
   {
        public int LotteryPeriod { get; set; }
        public string LotteryDate { get; set; }
        public string LotteryNumber { get; set; }

        public List<LotteryPrizePocketListApiViewModel> LotteryPocket { get; set; }

        public LotteryPrizeListApiViewModel()
        {
            LotteryPocket = new List<LotteryPrizePocketListApiViewModel>();
        }
    }
}
