using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Admin.Web.ViewModels.ShoppingMall.Prize
{
    public class PrizeList
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Thumbnail { get; set; }
        public string Specification { get; set; }
        public int Price { get; set; }
        public int ExtraFee { get; set; }
        public int ShippingDepositFee { get; set; }
        public int CoinServiceCharge { get; set; }
        public int DepositServiceCharge { get; set; }
        public int Inventory { get; set; }
        public bool IsVoucher { get; set; }
    }
}
