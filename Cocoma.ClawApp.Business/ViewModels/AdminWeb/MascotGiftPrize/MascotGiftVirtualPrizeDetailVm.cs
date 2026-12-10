using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotGiftPrize
{
    public class MascotGiftVirtualPrizeDetailVm
    {
        /// <summary>
        /// 設定編號
        /// </summary>
        public Guid GiftPrizeId { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 可兌換數量
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 保留天數
        /// </summary>
        public int KeepDays { get; set; }

        /// <summary>
        /// 取得方式
        /// </summary>
        public int ShippingType { get; set; }

        /// <summary>
        /// 取得贈品機率
        /// </summary>
        public int GiftRate { get; set; }

        /// <summary>
        /// 圖片編號
        /// </summary>
        public Guid? PhotoId { get; set; }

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
        /// 是否發布(真正意義為 UI 上的是否啟動)
        /// </summary>
        public bool IsPublish { get; set; }

        /// <summary>
        /// 供應商編號 GUID
        /// </summary>
        public Guid ClientGUID { get; set; }

        /// <summary>
        /// 有效期限
        /// </summary>
        public DateTime? DueDateTime { get; set; }
    }
}
