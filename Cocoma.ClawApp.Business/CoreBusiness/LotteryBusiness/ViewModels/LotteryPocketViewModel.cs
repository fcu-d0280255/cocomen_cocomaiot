using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.LotteryBusiness.ViewModels
{
    public class LotteryPocketViewModel
    {
        public long MemberId { get; set; }
        public int StatusId { get; set; }
        public string PrizeTitle { get; set; }
        public string Value { get; set; }
        public System.DateTime CreateDateTime { get; set; }
        public Nullable<System.DateTime> PrizeDateTime { get; set; }

    }
}
