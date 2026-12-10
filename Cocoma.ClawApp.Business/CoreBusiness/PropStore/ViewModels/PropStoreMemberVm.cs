using System;

namespace Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels
{
    /// <summary>
    /// 商城道具列表用
    /// </summary>
    public class PropStoreMemberVm
    {
        /// <summary>
        /// 編號
        /// </summary>
        public Guid PropId { get; set; }

        /// <summary>
        /// 商品名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 圖片
        /// </summary>
        public CodeNameVm Photo { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 次數等值
        /// </summary>
        public int CurrencyValue { get; set; }

        /// <summary>
        /// 貢獻值
        /// </summary>
        public int ContributionValue { get; set; }

        /// <summary>
        /// 血量值
        /// </summary>
        public int HpValue { get; set; }

        /// <summary>
        /// 經驗值
        /// </summary>
        public int ExpValue { get; set; }

        /// <summary>
        /// 數量
        /// </summary>
        public int Amount { get; set; }
    }
}
