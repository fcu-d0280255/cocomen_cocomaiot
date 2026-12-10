using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ClientBusiness.ViewModels
{
    public class SharedRewardClient
    {
        public long ClientId { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public string Name { get; set; }
        public string Memo { get; set; } //銀行戶名
        public string FinancialCode { get; set; }
        public string BankAccount { get; set; }
        public string CompanyNo { get; set; }
        public string IDN { get; set; }
        public string Email { get; set; }
        public List<OrderInfos> OrderInfoList { get; set; }
        public decimal Amount { get; set; }
        public string SharedRewardStatus { get; set; }
    }

    public class OrderInfos
    {
        public long OrderId { get; set; }
        public string OrderNo { get; set; }
        public int Amount { get; set; } //訂單金額
        public string OrderStatus { get; set; } //訂單狀態
        public int OrderAmount { get; set; }  //訂單可分潤
        public long? DealerClientId { get; set; }  //服務特約商的經銷商 (下層經銷商)
        public string DealerClientName { get; set; }  //服務特約商的經銷商 (下層經銷商)
        public string SharedStatus { get; set; } //分潤狀態
        public int SharedStatusId { get; set; } //分潤狀態
        public string AppropriationDateTime { get; set; }

        public DateTime OrderCreateDateTime { get; set; }
    }
}
