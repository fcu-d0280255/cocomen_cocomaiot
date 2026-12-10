using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStore
{
    public class PropStoreDetailVm
    {
        /// <summary>
        /// 道具編號
        /// </summary>
        public Guid PropId { get; set; }

        /// <summary>
        /// 道具名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 圖片 Id
        /// </summary>
        public Guid? PhotoId { get; set; }

        /// <summary>
        /// 描述說明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 次數等值
        /// </summary>
        public int CurrencyValue { get; set; }

        /// <summary>
        /// 初始貢獻值
        /// </summary>
        public int ContributionValue { get; set; }

        /// <summary>
        /// 初始血量值
        /// </summary>
        public int HpValue { get; set; }

        /// <summary>
        /// 初始經驗值
        /// </summary>
        public int ExpValue { get; set; }

        /// <summary>
        /// 建立者
        /// </summary>
        public string CreateBy { get; set; }

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// 更新者
        /// </summary>
        public string UpdateBy { get; set; }

        /// <summary>
        /// 更新時間
        /// </summary>
        public DateTime UpdateDate { get; set; }

        /// <summary>
        /// 是否上架
        /// </summary>
        public bool IsPublish { get; set; }
    }
}
