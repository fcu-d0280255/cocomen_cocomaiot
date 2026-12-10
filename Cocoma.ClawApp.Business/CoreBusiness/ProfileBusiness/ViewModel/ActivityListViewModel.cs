using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ProfileBusiness.ViewModel
{
    public class ActivityListViewModel
    {
        public string Account { get; set; }
        public string Name { get; set; }
        public int BallPocketLogCount { get; set; }
        public int CoinGameLogCount { get; set; }
        public int DailyFreeDepositCount { get; set; }
        public int DepositTaskCount { get; set; }
        public int MascotInteractLogCount { get; set; }
        public int MascotProductLogCount { get; set; }
        public int RecycleRecordLogCount { get; set; }
        public int VIPDepositTaskCount { get; set; }
        public int View_PrizeRecordCount { get; set; }
        public int ActiveCount { get; set; }
    }
}
