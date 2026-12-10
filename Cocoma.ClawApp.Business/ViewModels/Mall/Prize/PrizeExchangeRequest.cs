using Cocoma.ClawApp.Business.Models;
using Cocoma.ClawApp.Business.Models.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.Mall.Prize
{
    public class PrizeExchangeRequest
    {
        public PrizeExchangeRequest()
        {
            this.ShippingInfo = new ShippingRequest();
        }

        public string PrizeId { get; set; }
        public bool IsVoucher { get; set; }
        public ReceivingWayEnum ReceivingWay { get; set; }
        public ShippingRequest ShippingInfo { get; set; } = null;
    }
}
