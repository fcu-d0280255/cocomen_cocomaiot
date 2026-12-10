using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb.MascotProductLog
{
    public class MascotProductLogSearchVm : SearchVm
    {
        /// <summary>
        /// 起始 購買時間 (放入比較早的時間)
        /// </summary>
        public DateTime? StartOrderDate { get; set; }

        /// <summary>
        /// End 購買時間 (放入比較晚的時間)
        /// </summary>
        public DateTime? EndOrderDate { get; set; }

        /// <summary>
        /// 幣別
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// 狀態-0:未付款；1:已付款；2:付款失敗；3:已退款
        /// </summary>
        public int? PayStatus { get; set; }

        /// <summary>
        /// GooglePlay, AppStore
        /// </summary>
        public string AppCode { get; set; }
    }
}
