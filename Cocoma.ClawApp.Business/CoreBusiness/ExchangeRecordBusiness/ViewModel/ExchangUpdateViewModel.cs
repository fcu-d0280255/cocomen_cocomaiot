using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeUpdateViewModel
    {
        public Guid Guid { get; set; }
        public string ShippingNo { get; set; }
        public DateTime? ShippingTime { get; set; }
        public string ShippingName { get; set; }
        public string ShippingContactPhone { get; set; }
        public string ShippingWebSite { get; set; }
    }
}
