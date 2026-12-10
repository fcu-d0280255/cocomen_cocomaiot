using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    public class MascotFeedbackVm
    {
        /// <summary>
        /// 獎品種類
        /// </summary>
        public ItemTypes GiftType { get; set; }
        /// <summary>
        /// 隨機贈品Guid
        /// </summary>
        public Guid PrizeGuid { get; set; }
        /// <summary>
        /// 隨機贈品名稱
        /// </summary>
        public string PrizeName { get; set; } = string.Empty;
        /// <summary>
        /// 隨機贈品描述
        /// </summary>
        public string PrizeDesc { get; set; } = string.Empty;
        /// <summary>
        /// 隨機贈品圖檔位置
        /// </summary>
        public string PrizePicture { get; set; } = string.Empty;
        /// <summary>
        /// 獎品數量
        /// </summary>
        public int RewardAmount { get; set; }
        /// <summary>
        /// 贈品是否為虛擬贈品
        /// </summary>
        public bool IsPrizeVirtual { get; set; }
        /// <summary>
        /// 吉祥物資訊
        /// </summary>
        public MascotDetailVm Mascot { get; set; }
        /// <summary>
        /// 是否為今日最後一次觸發遊戲
        /// </summary>
        public bool IsLast { get; set; }
        /// <summary>
        /// 隨機贈品取得方式
        /// </summary>
        public int ShippingType { get; set; }
        /// <summary>
        /// 隨機贈品是否預約功能
        /// </summary>
        public bool IsPrizeReservation { get; set; } = false;
        
    }
}
