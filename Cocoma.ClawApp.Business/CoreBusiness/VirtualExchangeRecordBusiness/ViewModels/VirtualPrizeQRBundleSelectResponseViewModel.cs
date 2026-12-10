using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.VirtualExchangeRecordBusiness.ViewModels
{
    public class VirtualPrizeQRBundleSelectResponseViewModel
    {
        public Guid AwardRecordGuid { get; set; }
        public int isVirtual { get; set; }
        public int ShippingType { get; set; }
        public string Text { get; set; }
        public bool CanReservate { get; set; } = false;
    }
}
