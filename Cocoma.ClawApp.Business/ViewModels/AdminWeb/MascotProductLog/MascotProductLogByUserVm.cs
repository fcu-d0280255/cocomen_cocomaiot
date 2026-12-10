using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog
{
    public class MascotProductLogByUserVm
    {
        /// <summary>
        /// 購買者編號
        /// </summary>
        public long MemberId { get; set; }

        /// <summary>
        /// 購買者帳號
        /// </summary>
        public string MemberAccount { get; set; }

        /// <summary>
        /// 購買者姓名
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// 購買次數
        /// </summary>
        public int PurchaseCount { get; set; }
        
        /// <summary>
        /// 總花費金額，若為 null 代表幣別有非台幣
        /// </summary>
        public decimal? MoneyAmount { get; set; }

        /// <summary>
        /// 付款成功次數
        /// </summary>
        public int SuccessCount { get; set; }
        
        /// <summary>
        /// 退款次數
        /// </summary>
        public int CancelCount { get; set; }

        /// <summary>
        /// 付款失敗次數
        /// </summary>
        public int FailCount { get; set; }
    }
}
