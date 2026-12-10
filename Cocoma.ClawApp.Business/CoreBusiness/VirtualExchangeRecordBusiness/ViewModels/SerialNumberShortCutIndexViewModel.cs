using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class SerialNumberShortCutIndexViewModel
    {
        public long Id { get; set; }
        public string PrizeName { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeRule { get; set; }
        public string IosShortCut { get; set; }
        public string AndroidShortCut { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
