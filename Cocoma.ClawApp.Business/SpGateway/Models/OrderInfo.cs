using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.SpGateway.Models
{
    public class OrderInfo
    {
        public string MerchantOrderNo { get; set; }
        public DateTime OrderDatetime { get; set; }
        public int Amt { get; set; }

        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public SpGatewayRequest SpGatewayRequest { get; set; }

        public TradeInfo TradeInfo { get; set; }
    }
}
