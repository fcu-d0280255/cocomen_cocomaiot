using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.Prize
{
    public class PrizeShippingRequest
    {
        public string RecordId { get; set; }
        public bool IsVoucher { get; set; }
        public ShippingRequest ShippingInfo { get; set; }
    }
}
