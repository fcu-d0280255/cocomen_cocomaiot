using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.OrderBusiness.ViewModels
{
    public class OrderResultViewModel
    {
        public long Id { get; set; }
        public int Amount { get; set; }
        public string ProductName { get; set; }
        public string OrderNo { get; set; }
        public DateTime CreateDatetime { get; set; }
        public string PaymentType { get; set; }
        public string OrderStatusType { get; set; }
        public string TradeNo { get; set; }
        public DateTime? ExpireDatetime { get; set; }
        public DateTime? ReceiptDatetime { get; set; }
        public string BankCode { get; set; }
        public string CodeNo { get; set; }
        public string Status { get; set; }
    }
}
