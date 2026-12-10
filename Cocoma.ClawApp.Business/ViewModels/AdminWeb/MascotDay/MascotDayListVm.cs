using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotDay
{
    /// <summary>
    /// MascotDay 管理 - 列表
    /// </summary>
    public class MascotDayListVm
    {
        /// <summary>
        /// 主key
        /// </summary>
        public Guid DayId { get; set; }

        /// <summary>
        /// 標題
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 每日次數
        /// </summary>
        public int DayNumber { get; set; }

        /// <summary>
        /// 入店觸發機率
        /// </summary>
        public int DayRate { get; set; }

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
    }
}
