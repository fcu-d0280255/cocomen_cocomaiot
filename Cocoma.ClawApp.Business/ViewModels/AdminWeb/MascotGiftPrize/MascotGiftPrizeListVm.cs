using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotGiftPrize
{
    /// <summary>
    /// 隨機贈品管理 - 列表
    /// </summary>
    public class MascotGiftPrizeListVm
    {
        /// <summary>
        /// 設定編號
        /// </summary>
        public Guid GiftPrizeId { get; set; }

        /// <summary>
        /// 取得贈品機率
        /// </summary>
        public int GiftRate { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 可兌換數量
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 圖片編號
        /// </summary>
        public Guid? PhotoId { get; set; }

        /// <summary>
        /// 是否發布(真正意義為 UI 上的是否啟動)
        /// </summary>
        public bool IsPublish { get; set; }
        
        /// <summary>
        /// 是否為虛擬獎項
        /// </summary>
        public bool IsVirtual { get; set; }

        /// <summary>
        /// 供應商名稱
        /// </summary>
        public string ClientName { get; set; }
    }
}
