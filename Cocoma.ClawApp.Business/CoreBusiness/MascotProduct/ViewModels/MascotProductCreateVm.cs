using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProduct.ViewModels
{
    /// <summary>
    /// 吉祥物內購項目-建立訂單
    /// </summary>
    public class MascotProductCreateVm
    {
        /// <summary>
        /// 商品編號
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public int Pice { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// GooglePlay、AppStore
        /// </summary>
        public string AppCode { get; set; }

        /// <summary>
        /// GooglePlay、AppStore商品編號
        /// </summary>
        public string AppProductId { get; set; }
    }
}
