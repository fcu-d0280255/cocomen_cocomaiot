using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class SerialNumberIndexViewModel
    {
        public Guid PrizeGuid { get; set; }
        public bool IsVirtual { get; set; }
        public string ClientName { get; set; }
        public string PrizeTitle { get; set; }
        public string PrizeName { get; set; }
        public string PrizeRule { get; set; }
        public int TotalAmount { get; set; }
        public int UsedAmount { get; set; }
    }
}
