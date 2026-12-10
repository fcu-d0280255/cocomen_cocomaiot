using Cocoma.ClawApp.Business.CoreBusiness.Constants;
using Cocoma.ClawApp.Business.Models.Mall;
using Cocoma.ClawApp.Business.ViewModels.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mall.ViewModels
{
    public class MallPrizeExchangeRequestViewModel
    {
        public string PrizeId { get; set; }
        public ExchangeTypeName ShippingType { get; set; }
        public string PayType { get; set; }
    }
}
