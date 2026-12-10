using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProductLog.ViewModels
{
    public class MascotProductLogCreateVm
    {
        /// <summary>
        /// 商品項目編號
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 訂單編號
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Google Play || AppStore
        /// </summary>
        public string AppCode { get; set; }

        /// <summary>
        /// Store商品編號
        /// </summary>
        public string AppProductId { get; set; }

        /// <summary>
        /// 購買紀錄的識別碼
        /// </summary>
        public string PurchaseToken { get; set; }

        /// <summary>
        /// 是否完成此交易
        /// </summary>
        public bool IsPurchaseFinish { get; set; }
    }
}
