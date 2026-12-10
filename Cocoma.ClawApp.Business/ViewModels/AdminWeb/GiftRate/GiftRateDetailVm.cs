using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// 餵食寵物取得獎品相關設定清單 View Model
    /// </summary>
    public class GiftRateDetailVm
    {
        /// <summary>
        /// 模組編號
        /// </summary>
        public Guid? InteractId { get; set; }

        /// <summary>
        /// 模組名稱
        /// </summary>
        public string Name { get; set; }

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
        /// 獎品獲得率
        /// </summary>
        public List<GiftRateDetailListVm> DetailList { get; set; }
    }
}
