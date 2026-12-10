using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels
{
   public class LotteryPrizePocketListApiViewModel
    {
        public long LotteryId { get; set; }
        public string Number { get; set; }
        public bool IsExchange { get; set; }
        public string ShowStatus { get; set; }
        public string PrizeTitle { get; set; }
        public Guid PrizeId { get; set; }
        public int AttributeId { get; set; }
        public string PrizeName { get; set; }
        public string CreateTime { get; set; }
    }
}
