using System;
using System.Collections.Generic;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 吉祥物資訊
    /// </summary>
    public class MascotDetailVm
    {
        /// <summary>
        /// 吉祥物編號
        /// </summary>
        public Guid MascotId { get; set; } = Guid.Empty;

        /// <summary>
        /// 吉祥物名稱
        /// </summary>
        public string MascotName { get; set; } = string.Empty;

        /// <summary>
        /// 營業地點-編號
        /// </summary>
        public Guid? LocationId { get; set; } = Guid.Empty;

        /// <summary>
        /// 營業地點-店名
        /// </summary>
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>
        /// 等級
        /// </summary>
        public int? Lvl { get; set; } = 0;

        /// <summary>
        /// 目前吉祥物最高血量
        /// </summary>
        public int HpTotal { get; set; } = 0;

        /// <summary>
        /// 目前血量
        /// </summary>
        public int NowHp { get; set; } = 0;

        /// <summary>
        /// 目前吉祥物總貢獻度
        /// </summary>
        public int GPTotal { get; set; } = 0;

        /// <summary>
        /// 目前經驗值
        /// </summary>
        public int NowExp { get; set; } = 0;

        /// <summary>
        /// 下一級升級所需經驗值
        /// </summary>
        public int? ExpTotal { get; set; } = 0;

        /// <summary>
        /// 吉祥物-正常狀態所需顯示的圖片
        /// </summary>
        public CodeNameVm PhotoStandbys { get; set; } = new CodeNameVm();

        /// <summary>
        /// 吉祥物-互動後所需顯示的圖片
        /// </summary>
        public CodeNameVm PhotoActions { get; set; } = new CodeNameVm();

        /// <summary>
        /// 背景圖
        /// </summary>
        public CodeNameVm PhotoBackground { get; set; } = new CodeNameVm();

        /// <summary>
        /// User記錄
        /// </summary>
        public MascotUserVm MascotUser { get; set; } = new MascotUserVm();

        /// <summary>
        /// User的商城道具
        /// </summary>
        public List<MemberPropStoreVm> PropStoreUser { get; set; } = new List<MemberPropStoreVm>();

        /// <summary>
        /// 是否為今日最後一次觸發遊戲
        /// </summary>
        public bool IsLast { get; set; } = false;
    }
}
