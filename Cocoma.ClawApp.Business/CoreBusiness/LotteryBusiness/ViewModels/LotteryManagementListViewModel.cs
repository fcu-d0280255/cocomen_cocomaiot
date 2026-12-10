using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels
{
    public class LotteryManagementListViewModel
    {
        public DateTime LotteryDate { get; set; }
        public int FirstLotteryNumber { get; set; }
        public int SecondLotteryNumber { get; set; }
        public int ThirdLotteryNumber { get; set; }
        public int FourthLotteryNumber { get; set; }
        public int FifthLotteryNumber { get; set; }
        public int SixthLotteryNumber { get; set; }

        public bool LotteryRecord { get; set; }
    }
}
