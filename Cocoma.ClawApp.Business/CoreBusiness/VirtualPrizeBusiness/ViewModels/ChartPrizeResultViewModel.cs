using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualPrizeBusiness.ViewModels
{
    public class ChartPrizeResultViewModel
    {
        public List<PrizeAmountDetail> List { get; set; }
        public string Name { get; set; }
        public int TotalAmount { get; set; }
    }

    public class PrizeAmountDetail
    {
        public string Time { get; set; }
        public int Amount { get; set; }
    }
}
