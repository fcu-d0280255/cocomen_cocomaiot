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
    public class GiftRateDetailListVm
    {
        /// <summary>
        /// 餵食種類編號
        /// </summary>
        public Guid InteractItemId { get; set; }

        /// <summary>
        /// 餵食種類名稱
        /// </summary>
        public string ItemName { get; set; }

        /// <summary>
        /// 隨機贈品獲得率-編號
        /// </summary>
        public Guid? InteractDefineRandomPrizeId { get; set; }

        /// <summary>
        /// 隨機贈品獲得率
        /// </summary>
        public int GetRandomPrizeRate { get; set; }

        /// <summary>
        /// 晶幣獲得率-編號
        /// </summary>
        public Guid? InteractDefineCoinId { get; set; }

        /// <summary>
        /// 晶幣獲得率
        /// </summary>
        public int GetCoinRate { get; set; }

        /// <summary>
        /// 晶幣獲得數量
        /// </summary>
        public int GetCoinAmount { get; set; }

        /// <summary>
        /// 遊戲次數獲得率-編號
        /// </summary>
        public Guid? InteractDefineTimesId { get; set; }

        /// <summary>
        /// 遊戲次數獲得率
        /// </summary>
        public int GetTimesRate { get; set; }

        /// <summary>
        /// 遊戲次數數量
        /// </summary>
        public int GetTimesAmount { get; set; }

        /// <summary>
        /// 沒取得獎品機率-編號
        /// </summary>
        public Guid? InteractDefineNoneId { get; set; }

        /// <summary>
        /// 沒取得獎品機率
        /// </summary>
        public int GetNoneRate { get; set; }
    }
}
