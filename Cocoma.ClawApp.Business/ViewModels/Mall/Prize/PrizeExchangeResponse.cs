using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.Prize
{
    public class PrizeExchangeResponse
    {
        public MallPrize Prize { get; set; }
        public Models.Member Member { get; set; }
        public MallPrizeOrderRecord Record { get; set; }
    }
}
