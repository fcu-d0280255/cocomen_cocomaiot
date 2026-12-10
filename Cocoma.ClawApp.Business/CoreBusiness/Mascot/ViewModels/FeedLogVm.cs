using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 餵食手札
    /// </summary>
    public class FeedLogVm
    {
        /// <summary>
        /// 最近月份
        /// </summary>
        public string RecentMonth { get; set; }

        /// <summary>
        /// 餵食手札-記錄
        /// </summary>
        public List<FeedLogMonthVm> LogMonth { get; set; }

    }

    /// <summary>
    /// 餵食手札-記錄
    /// </summary>
    public class FeedLogMonthVm
    {
        /// <summary>
        /// 記錄時間
        /// </summary>
        public string LogDateTime { get; set; }

        /// <summary>
        /// 營業地點-編號
        /// </summary>
        public Guid LocationId { get; set; }

        /// <summary>
        /// 營業地點-店名
        /// </summary>
        public string LocationName { get; set; }

        /// <summary>
        /// 互動方式
        /// </summary>
        public String ActionName { get; set; }

        /// <summary>
        /// 使用項目(道具)
        /// </summary>
        public string UseItem { get; set; }

        /// <summary>
        /// 使用項目(道具)-圖片
        /// </summary>
        public CodeNameVm UseItemPhoto { get; set; }

        /// <summary>
        /// 獎勵編號
        /// </summary>
        public Guid PrizeGuid { get; set; } = Guid.Empty;

        /// <summary>
        /// 獎勵名稱
        /// </summary>
        public string PrizeName { get; set; }

        /// <summary>
        /// 獎勵數量
        /// </summary>
        public int PrizeAmount { get; set; }
    }
}
