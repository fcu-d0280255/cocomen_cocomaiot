using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 吉祥物內購項目-列表
    /// </summary>
    public class MascotProductListVm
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
        /// Google Play商品編號
        /// </summary>
        public string GooglePlayProductId { get; set; }

        /// <summary>
        /// AppStore商品編號
        /// </summary>
        public string AppStoreProductId { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 是否上架
        /// </summary>
        public bool IsPublish { get; set; }
    }
}
