using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MemberBusiness.ViewModels
{
    public class TouchRemindViewModel
    {
        public bool DailyDrawRemind { get; set; }
        public bool BallBagRemind { get; set; }
        public bool PrizeBagRemind { get; set; }
        public bool MonsterRemind { get; set; }
        public bool FourStarRemind { get; set; }
        public bool BingoRemind { get; set; }
        public bool CoinRemind { get; set; }
        public bool DepositRecordRemind { get; set; }
    }
}
