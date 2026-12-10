using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.PropStore.ViewModels
{
    /// <summary>
    /// 商城道具記錄清單-列表
    /// </summary>
    public class PropStoreLogListVm
    {
        /// <summary>
        /// 記錄編號
        /// </summary>
        public Guid LogId { get; set; }

        /// <summary>
        /// 會員編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 會員帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 會員姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 商城道具編號
        /// </summary>
        public Guid PropId { get; set; }

        /// <summary>
        /// 商城道具名稱
        /// </summary>
        public string PropName { get; set; }

        /// <summary>
        /// 商城道具圖片
        /// </summary>
        public CodeNameVm PropPhoto { get; set; }

        /// <summary>
        /// 購買數量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 次數等值
        /// </summary>
        public int CurrencyValue { get; set; }

        /// <summary>
        /// 總次數等值
        /// </summary>
        public int TotalCurrency { get; set; }

        /// <summary>
        /// 購買時間
        /// </summary>
        public string CreatedDate { get; set; }
    }
}
