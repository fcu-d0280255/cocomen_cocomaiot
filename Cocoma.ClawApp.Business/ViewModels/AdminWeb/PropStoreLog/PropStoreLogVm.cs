using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.PropStoreLog
{
    public class PropStoreLogVm
    {
        /// <summary>
        /// 使用者編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 使用者帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 使用者姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 道具名稱
        /// </summary>
        public string PropName { get; set; }

        /// <summary>
        /// 交換道具的次數
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 交換次數(currency)累計
        /// </summary>
        public int CurrencyValueTotal { get; set; }

        /// <summary>
        /// 交換時間
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}
