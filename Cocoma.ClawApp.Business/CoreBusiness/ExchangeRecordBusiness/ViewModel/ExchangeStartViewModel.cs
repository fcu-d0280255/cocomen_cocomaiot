using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeStartViewModel
    {
        public Guid PrizeId { get; set; }
        public int[] Ball { get; set; }
        public int ShippingType { get; set; }
    }
}
