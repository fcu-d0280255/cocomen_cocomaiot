using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// Beacon管理-列表
    /// </summary>
    public class BeaconListVm
    {
        /// <summary>
        /// beacon編號
        /// </summary>
        public Guid BeaconId { get; set; }

        /// <summary>
        /// 名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Beacon的Major資訊，Major+Minor需檢查為唯一值
        /// </summary>
        public string Major { get; set; }

        /// <summary>
        /// Beacon的Minor資訊，Major+Minor需檢查為唯一值
        /// </summary>
        public string Minor { get; set; }

        /// <summary>
        /// 是否啟用
        /// </summary>
        public bool IsPublish { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// 店家編號
        /// </summary>
        public Guid? LocationGuid { get; set; }

        /// <summary>
        /// 店家名稱
        /// </summary>
        public string LocationName { get; set; }
    }
}
