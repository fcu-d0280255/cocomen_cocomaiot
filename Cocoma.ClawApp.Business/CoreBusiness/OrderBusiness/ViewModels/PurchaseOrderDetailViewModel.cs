using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels
{
    public class PurchaseOrderDetailViewModel
    {
        public long Id { get; set; }
        public int Amount { get; set; }
        public DateTime CreateDatetime { get; set; }
        public DateTime? ExpireDatetime { get; set; }
        public DateTime? ReceiptDatetime { get; set; }
        public long AppointedClientId { get; set; }
        public string ClientAccount { get; set; }
        public string ClientName { get; set; }
        public long DealerClientId { get; set; }
        public string DealerClientAccount { get; set; }
        public string DealerClientName { get; set; }
        public string UpperLayerDealerClientAccount { get; set; }
        public string UpperLayerDealerClientName { get; set; }
        public string PaymentType { get; set; }
        public string ProductName { get; set; }
        public string OrderNo { get; set; }
        public string OrderStatusType { get; set; }
        public string TradeNo { get; set; }
        public string BankCode { get; set; }
        public string CodeNo { get; set; }
        public string SharedRewardStatus { get; set; }
        public string InvoiceMemo { get; set; }
    }
}
