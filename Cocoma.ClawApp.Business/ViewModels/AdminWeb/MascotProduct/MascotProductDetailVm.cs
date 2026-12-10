using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物內購項目-內容
    /// </summary>
    public class MascotProductDetailVm
    {
        /// <summary>
        /// 內購項目編號
        /// </summary>
        public System.Guid ProductId { get; set; }

        /// <summary>
        /// 項目名稱
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 圖片
        /// </summary>
        public Guid? PhotoId { get; set; }

        /// <summary>
        /// 次數
        /// </summary>
        public int PocketAmount { get; set; }

        /// <summary>
        /// 建立者
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public string UpdatedBy { get; set; }

        /// <summary>
        /// 修改時間
        /// </summary>
        public DateTime UpdatedDate { get; set; }

        /// <summary>
        /// 是否上架
        /// </summary>
        public bool IsPublish { get; set; }

        /// <summary>
        /// Google Play Store 商品編號
        /// </summary>
        public string GooglePlayProductId { get; set; }

        /// <summary>
        /// App Store 商品編號
        /// </summary>
        public string AppStoreProductId { get; set; }
    }
}
