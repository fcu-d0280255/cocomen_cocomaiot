using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.MascotProduct.ViewModels
{
    /// <summary>
    /// 吉祥物內購項目
    /// </summary>
    public class MascotProductListVm
    {
        /// <summary>
        /// 內購項目編號
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// 項目名稱
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 圖片
        /// </summary>
        public CodeNameVm Photo { get; set; }

        /// <summary>
        /// 次數
        /// </summary>
        public int PocketAmount { get; set; }

        /// <summary>
        /// Google Play Store 商品編號
        /// </summary>
        public string GooglePlayProductId { get; set; }

        /// <summary>
        /// App Store 商品編號
        /// </summary>
        public string AppStoreProductId { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public string CreatedDate { get; set; }
    }
}
